using MyG.DriveAssistant.Core.Drives;

namespace MyG.DriveAssistant.Core.Link;

/// <summary>Fabrika değerleriyle dolu sahte sürücü: cihaz yokken deneme, eğitim ve test için.</summary>
public sealed class SimulatedDrive : IRegisterLink
{
    private readonly DriveProfile _drive;
    private readonly Dictionary<ushort, ushort> _registers = [];

    public SimulatedDrive(DriveProfile drive, decimal ratedCurrent)
    {
        ArgumentNullException.ThrowIfNull(drive);
        _drive = drive;
        foreach (var p in drive.Parameters)
        {
            if (p.RegisterAddress is not { } a) continue;
            var value = p.Role == "ratedCurrent" ? ratedCurrent : p.Default ?? p.Min ?? (p.Options.Count > 0 ? p.Options[0].Value : 1);
            _registers[a] = p.ToRaw(p.Round(value));
        }
        if (drive.Communication.StoppedCheck is { } s) _registers[s] = 0;
        if (drive.Communication.Save is { } save) _registers[save] = 0;
    }

    public int DelayMs { get; init; }
    public Dictionary<ushort, ushort> Registers => _registers;
    /// <summary>Bu adreslere yazma reddedilir (test).</summary>
    public HashSet<ushort> Rejects { get; } = [];
    public List<(ushort Address, ushort Value)> Writes { get; } = [];
    public bool Unplugged { get; set; }

    public async Task<ushort> ReadAsync(ushort address, CancellationToken ct = default)
    {
        await StepAsync(ct);
        return _registers.TryGetValue(address, out var v) ? v : throw new DriveRejectedException($"{address:X4}H reddedildi: adres yok");
    }

    public async Task WriteAsync(ushort address, ushort value, CancellationToken ct = default)
    {
        await StepAsync(ct);
        Writes.Add((address, value));
        var target = (ushort)(address == _drive.Communication.Save ? address : address - _drive.Communication.WriteOffsetValue);
        if (!_registers.ContainsKey(target) || Rejects.Contains(target)) throw new DriveRejectedException($"{address:X4}H reddedildi: yazılamaz");
        _registers[target] = address == _drive.Communication.Save ? (ushort)0 : value;
    }

    private async Task StepAsync(CancellationToken ct)
    {
        if (DelayMs > 0) await Task.Delay(DelayMs, ct);
        if (Unplugged) throw new DriveLineException("Sürücü cevap vermedi.");
    }
}
