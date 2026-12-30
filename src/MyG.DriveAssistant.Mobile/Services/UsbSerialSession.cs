using Android.Content;
using Android.Hardware.Usb;
using AndroidX.Core.Content;
using Anotherlab.UsbSerialForAndroid.Driver;
using MyG.DriveAssistant.Core.Modbus;
using Application = Android.App.Application;

namespace MyG.DriveAssistant.Mobile.Services;

/// <summary>
/// Açık bir USB-seri port (masaüstü SerialSession ile aynı davranış). Okuma ayrı bir döngüde yapılır;
/// çevirici çıkarılınca <see cref="Faulted"/> bir kez tetiklenir.
/// </summary>
public sealed class UsbSerialSession : IAsyncDisposable
{
    private const int ReadTimeoutMs = 100;
    private const int WriteTimeoutMs = 2000;

    private readonly UsbDevice _device;
    private readonly UsbDeviceConnection _connection;
    private readonly UsbSerialPort _port;
    private readonly CancellationTokenSource _cts = new();
    private readonly SemaphoreSlim _writeGate = new(1, 1);
    private readonly DetachReceiver _detach;
    private Task _readLoop = Task.CompletedTask;
    private int _faulted;
    private int _disposed;

    /// <summary>Gelen veri (arka plan iş parçacığından).</summary>
    public event Action<byte[]>? DataReceived;

    /// <summary>Bağlantı kendiliğinden koptu (arka plan iş parçacığından, bir kez).</summary>
    public event Action<string>? Faulted;

    private UsbSerialSession(UsbDevice device, UsbDeviceConnection connection, UsbSerialPort port)
    {
        _device = device;
        _connection = connection;
        _port = port;
        _detach = new DetachReceiver(this);
    }

    /// <summary>
    /// İzni alır, portu açar ve okumayı başlatır. <paramref name="port"/>: <see cref="UsbPortInfo.Id"/>.
    /// Hata: UnauthorizedAccessException (izin yok), IOException, ArgumentException.
    /// </summary>
    public static async Task<UsbSerialSession> OpenAsync(string port, int baud, int databit, SerialParity parite, int stopbit)
    {
        var parity = parite switch
        {
            SerialParity.Even => Parity.Even,
            SerialParity.Odd => Parity.Odd,
            _ => Parity.None,
        };
        var stop = stopbit switch
        {
            1 => StopBits.One,
            2 => StopBits.Two,
            _ => throw new ArgumentException($"Desteklenmeyen stop biti: {stopbit}", nameof(stopbit)),
        };

        var (device, serial) = UsbPortCatalog.Find(port);
        await UsbPortCatalog.EnsurePermissionAsync(device).ConfigureAwait(false);

        return await Task.Run(() =>
        {
            var connection = UsbPortCatalog.Manager.OpenDevice(device)
                ?? throw new IOException("USB cihazı açılamadı. Çeviriciyi çıkarıp yeniden takın.");
            try
            {
                serial.Open(connection);
                serial.SetParameters(baud, databit, stop, parity);
                serial.SetDTR(true);
                serial.SetRTS(true);
                if (serial.Driver is FtdiSerialDriver) SetFtdiLatency(connection, serial.PortNumber, 2);
            }
            catch (Exception ex)
            {
                CloseQuietly(serial, connection);
                if (ex is ArgumentException) throw;
                throw new IOException($"USB port açılamadı: {ex.Message}", ex);
            }

            var session = new UsbSerialSession(device, connection, serial);
            ContextCompat.RegisterReceiver(Application.Context, session._detach,
                new IntentFilter(UsbManager.ActionUsbDeviceDetached), ContextCompat.ReceiverExported);
            session._readLoop = Task.Factory.StartNew(session.ReadLoop, TaskCreationOptions.LongRunning);
            return session;
        }).ConfigureAwait(false);
    }

    // FTDI varsayılanı 16 ms; kısa Modbus yanıtları gecikmesin. SIO_SET_LATENCY_TIMER (0x09), indeks = port + 1.
    // Başarısız olursa varsayılanla çalışılır.
    private static void SetFtdiLatency(UsbDeviceConnection connection, int portNumber, int milliseconds) =>
        connection.ControlTransfer((UsbAddressing)0x40, 0x09, milliseconds, portNumber + 1, null, 0, 500);

    private void ReadLoop()
    {
        var buffer = new byte[4096];
        try
        {
            while (!_cts.IsCancellationRequested)
            {
                var n = _port.Read(buffer, ReadTimeoutMs);
                if (n > 0 && !_cts.IsCancellationRequested) DataReceived?.Invoke(buffer.AsSpan(0, n).ToArray());
            }
        }
        catch (Exception ex)
        {
            if (!_cts.IsCancellationRequested) RaiseFault(ex.Message);
        }
    }

    private void RaiseFault(string reason)
    {
        if (Interlocked.Exchange(ref _faulted, 1) == 0)
        {
            Faulted?.Invoke(reason);
        }
    }

    public async Task WriteAsync(byte[] data)
    {
        await _writeGate.WaitAsync().ConfigureAwait(false);
        try
        {
            ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) == 1, this);
            await Task.Run(() => _port.Write(data, WriteTimeoutMs)).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is not ObjectDisposedException)
        {
            RaiseFault(ex.Message);
            throw new IOException($"USB yazma hatası: {ex.Message}", ex);
        }
        finally
        {
            _writeGate.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (Interlocked.Exchange(ref _disposed, 1) == 1) return;
        await _cts.CancelAsync().ConfigureAwait(false);
        Application.Context.UnregisterReceiver(_detach);

        // Süren okuma/yazma bitsin, sonra kapat; hemen yeniden açılabilsin diye kapanış beklenir (en çok 3 sn)
        var close = Task.Run(async () =>
        {
            await _readLoop.ConfigureAwait(false);
            await _writeGate.WaitAsync(WriteTimeoutMs).ConfigureAwait(false);
            CloseQuietly(_port, _connection);
        });
        await Task.WhenAny(close, Task.Delay(TimeSpan.FromSeconds(3))).ConfigureAwait(false);
    }

    private static void CloseQuietly(UsbSerialPort port, UsbDeviceConnection connection)
    {
        try
        {
            port.Close();
        }
        catch (Exception) { /* cihaz çekilmiş ya da port hiç açılmamış */ }
        connection.Close();
    }

    private sealed class DetachReceiver(UsbSerialSession session) : BroadcastReceiver
    {
        public override void OnReceive(Context? context, Intent? intent)
        {
#pragma warning disable CA1422 // Eski aşırı yükleme: minSdk 26
            var device = (UsbDevice?)intent?.GetParcelableExtra(UsbManager.ExtraDevice);
#pragma warning restore CA1422
            if (device?.DeviceName == session._device.DeviceName && Volatile.Read(ref session._disposed) == 0)
                Task.Run(() => session.RaiseFault("USB çevirici çıkarıldı."));
        }
    }
}
