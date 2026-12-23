using MyG.DriveAssistant.Core.Modbus;

namespace MyG.DriveAssistant.Core.Link;

/// <summary>Sürücü cevap vermedi ya da hat bozuk: işlem durdurulmalı.</summary>
public sealed class DriveLineException(string message) : Exception(message);

/// <summary>Sürücü cevap verdi ama isteği reddetti (Modbus istisnası): yalnız o parametre başarısızdır.</summary>
public sealed class DriveRejectedException(string message) : Exception(message);

/// <summary>Tek register okuma/yazma. Gerçek hat <see cref="ModbusRegisterLink"/>, deneme <see cref="SimulatedDrive"/>.</summary>
public interface IRegisterLink
{
    Task<ushort> ReadAsync(ushort address, CancellationToken ct = default);
    Task WriteAsync(ushort address, ushort value, CancellationToken ct = default);
}

/// <summary>Açık bir hat: port + Modbus master. Kapatınca port da kapanır.</summary>
public sealed class DriveLine(ScanCombo combo, ModbusMaster master, Func<byte[], Task> write, Func<ValueTask> close) : IAsyncDisposable
{
    public ScanCombo Combo { get; } = combo;
    public ModbusMaster Master { get; } = master;

    public Task<ModbusTransaction> TransactAsync(byte[] request, TimeSpan timeout, CancellationToken ct) =>
        Master.TransactAsync(write, Combo.BaudRate, request, timeout, ct);

    public ValueTask DisposeAsync() => close();
}

/// <summary>FC03 / FC06 ile tek tek erişim: bütün serilerde desteklenir (Veichi FC10 desteklemez).</summary>
public sealed class ModbusRegisterLink(DriveLine line, byte slave, int marginMs = 400) : IRegisterLink
{
    private const int Attempts = 3;

    public async Task<ushort> ReadAsync(ushort address, CancellationToken ct = default)
    {
        var request = ModbusRtu.ReadRequest(slave, ModbusFunction.ReadHoldingRegisters, address, 1);
        var last = ModbusOutcome.Timeout;
        for (var i = 0; i < Attempts; i++)
        {
            var t = await line.TransactAsync(request, line.Combo.ProbeTimeout(marginMs), ct).ConfigureAwait(false);
            if (t is { Outcome: ModbusOutcome.Ok, Response.Data.Length: 2 }) return ModbusRtu.Registers(t.Response.Data)[0];
            if (t.Outcome == ModbusOutcome.Exception) throw Rejected(t, address);
            last = t.Outcome;
        }
        throw Lost(last, address);
    }

    /// <summary>Yazma tekrarlanmaz: cevap kaybolduysa sonucu geri okuma gösterir.</summary>
    public async Task WriteAsync(ushort address, ushort value, CancellationToken ct = default)
    {
        var t = await line.TransactAsync(ModbusRtu.WriteSingleRegister(slave, address, value), line.Combo.ProbeTimeout(marginMs), ct).ConfigureAwait(false);
        if (t.Outcome == ModbusOutcome.Exception) throw Rejected(t, address);
        if (t.Outcome != ModbusOutcome.Ok) throw Lost(t.Outcome, address);
    }

    private static DriveRejectedException Rejected(ModbusTransaction t, ushort address) =>
        new($"{address:X4}H reddedildi: {ModbusRtu.ExceptionText(t.Response!.ExceptionCode)}");

    private static DriveLineException Lost(ModbusOutcome outcome, ushort address) => new(outcome switch
    {
        ModbusOutcome.Timeout => $"{address:X4}H: sürücü cevap vermedi. Kabloyu ve beslemeyi kontrol et.",
        ModbusOutcome.CrcError => $"{address:X4}H: hat bozuk (CRC). A/B uçlarını, ekranı ve sonlandırmayı kontrol et.",
        _ => $"{address:X4}H: beklenmeyen cevap. Hatta başka bir master (PLC) olabilir; çıkar ve tekrar dene.",
    });
}
