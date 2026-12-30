using Android.App;
using Android.Content;
using Android.Hardware.Usb;
using Android.OS;
using AndroidX.Core.Content;
using Anotherlab.UsbSerialForAndroid.Driver;
using Application = Android.App.Application;

namespace MyG.DriveAssistant.Mobile.Services;

/// <summary>Bağlı USB-seri çevirici portu. <see cref="Id"/> yalnız cihaz takılı kaldığı sürece geçerlidir.</summary>
public sealed record UsbPortInfo(string Id, string Name);

/// <summary>Bağlı USB-seri çeviricileri listeler ve USB erişim iznini alır.</summary>
public static class UsbPortCatalog
{
    private const string PermissionAction = "com.mygtech.driveassistant.USB_PERMISSION";
    private static readonly SemaphoreSlim PermissionGate = new(1, 1);

    internal static UsbManager Manager =>
        (UsbManager?)Application.Context.GetSystemService(Context.UsbService)
        ?? throw new InvalidOperationException("Bu cihazda USB host desteği yok.");

    public static Task<IReadOnlyList<UsbPortInfo>> GetPortsAsync() => Task.Run<IReadOnlyList<UsbPortInfo>>(() =>
        Enumerate().Select(p => new UsbPortInfo(p.Id, p.Name)).ToList());

    internal static (UsbDevice Device, UsbSerialPort Port) Find(string id)
    {
        foreach (var p in Enumerate())
            if (p.Id == id) return (p.Device, p.Port);
        throw new IOException("USB çevirici bulunamadı. Kabloyu kontrol edip port listesini yenileyin.");
    }

    private static IEnumerable<(string Id, string Name, UsbDevice Device, UsbSerialPort Port)> Enumerate()
    {
        foreach (var driver in new UsbSerialProber(UsbSerialProber.DefaultProbeTable).FindAllDrivers(Manager))
        {
            var device = driver.Device;
            var ports = driver.Ports;
            var chip = driver switch
            {
                Ch34xSerialDriver => "CH340",
                FtdiSerialDriver => "FTDI",
                Cp21xxSerialDriver => "CP210x",
                ProlificSerialDriver => "PL2303",
                CdcAcmSerialDriver => "CDC",
                _ => "USB seri",
            };
            var name = $"{chip} ({device.VendorId:X4}:{device.ProductId:X4})";
            for (var i = 0; i < ports.Count; i++)
                yield return ($"{device.DeviceName}:{i}", ports.Count > 1 ? $"{name} #{i + 1}" : name, device, ports[i]);
        }
    }

    /// <summary>Cihaz için izin yoksa kullanıcıya sorar. Reddedilirse <see cref="UnauthorizedAccessException"/>.</summary>
    internal static async Task EnsurePermissionAsync(UsbDevice device)
    {
        await PermissionGate.WaitAsync().ConfigureAwait(false);
        try
        {
            var manager = Manager;
            if (manager.HasPermission(device)) return;

            var context = Application.Context;
            var receiver = new PermissionReceiver();
            ContextCompat.RegisterReceiver(context, receiver, new IntentFilter(PermissionAction), ContextCompat.ReceiverNotExported);
            try
            {
                // Android 14+: mutable PendingIntent yalnız açık (paketi belirli) intent ile kurulabilir.
                // Mutable şart: sistem sonucu intent'e ek alan olarak yazar.
                var intent = new Intent(PermissionAction).SetPackage(context.PackageName);
                var flags = OperatingSystem.IsAndroidVersionAtLeast(31) ? PendingIntentFlags.Mutable : 0;
                var pending = PendingIntent.GetBroadcast(context, 0, intent, flags)!;
                manager.RequestPermission(device, pending);
                await Task.WhenAny(receiver.Completed, Task.Delay(TimeSpan.FromSeconds(60))).ConfigureAwait(false);
            }
            finally
            {
                context.UnregisterReceiver(receiver);
            }

            if (!manager.HasPermission(device))
                throw new UnauthorizedAccessException("USB izni verilmedi. Bağlanmak için açılan pencerede izin verin.");
        }
        finally
        {
            PermissionGate.Release();
        }
    }

    private sealed class PermissionReceiver : BroadcastReceiver
    {
        private readonly TaskCompletionSource _done = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Task Completed => _done.Task;

        public override void OnReceive(Context? context, Intent? intent) => _done.TrySetResult();
    }
}
