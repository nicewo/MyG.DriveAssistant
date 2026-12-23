using System.Globalization;
using System.Text.RegularExpressions;
using MyG.DriveAssistant.Core.Drives;
using MyG.DriveAssistant.Core.Modbus;

namespace MyG.DriveAssistant.Core.Link;

public sealed record FoundDrive(DriveLine Line, byte Slave)
{
    public string Text => $"{Line.Combo}, adres {Slave}";
}

/// <summary>Hat ayarını ve adresi bulur. Yalnız okur (FC03).</summary>
public static partial class DriveFinder
{
    [GeneratedRegex(@"^(?<baud>\d+) (?<data>[78])(?<parity>[NEO])(?<stop>[12]) (?<mode>ASCII|RTU)\b")]
    private static partial Regex FactoryLine();

    /// <summary>"9600 7N2 ASCII" → hat ayarı. Fabrikada Modbus kapalıysa null.</summary>
    public static ScanCombo? ParseFactory(string text)
    {
        var m = FactoryLine().Match(text);
        return m.Success ? Combo(int.Parse(m.Groups["baud"].Value, CultureInfo.InvariantCulture), m.Groups["data"].Value + m.Groups["parity"].Value + m.Groups["stop"].Value, m.Groups["mode"].Value == "ASCII") : null;
    }

    public static ScanCombo Combo(int baud, string format, bool ascii) => new(
        ascii ? ScanProtocol.Ascii : ScanProtocol.Rtu, baud, format[0] - '0',
        format[1] switch { 'E' => SerialParity.Even, 'O' => SerialParity.Odd, _ => SerialParity.None }, format[2] - '0');

    /// <summary>Denenme sırası: tarifte istenen ayar, fabrika ayarı, sonra genel tarama.</summary>
    public static List<ScanCombo> Combos(DriveProfile drive, ScanCombo? preferred)
    {
        ArgumentNullException.ThrowIfNull(drive);
        IEnumerable<ScanCombo?> first = [preferred, ParseFactory(drive.Communication.FactoryDefault)];
        return [.. first.OfType<ScanCombo>().Concat(ScanPlan.Build(rtu: true, ascii: true, mks: false)).Distinct()];
    }

    public static List<byte> Slaves(DriveProfile drive, byte? preferred)
    {
        ArgumentNullException.ThrowIfNull(drive);
        IEnumerable<byte?> list = [preferred, drive.Communication.FactorySlave, 1, 2, 3];
        return [.. list.OfType<byte>().Where(s => s is > 0 and <= 247).Distinct()];
    }

    public static async Task<FoundDrive?> FindAsync(
        DriveProfile drive, IReadOnlyList<ScanCombo> combos, IReadOnlyList<byte> slaves,
        Func<ScanCombo, Task<DriveLine>> open, Action<int, ScanCombo>? progress, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(drive);
        ArgumentNullException.ThrowIfNull(combos);
        ArgumentNullException.ThrowIfNull(slaves);
        ArgumentNullException.ThrowIfNull(open);
        var probe = drive.Communication.StoppedCheck ?? throw new InvalidOperationException($"{drive} için haberleşme tanımlı değil.");
        for (var i = 0; i < combos.Count; i++)
        {
            ct.ThrowIfCancellationRequested();
            progress?.Invoke(i, combos[i]);
            var line = await open(combos[i]);
            var keep = false;
            try
            {
                foreach (var slave in slaves)
                {
                    var t = await line.TransactAsync(ModbusRtu.ReadRequest(slave, ModbusFunction.ReadHoldingRegisters, probe, 1), combos[i].ProbeTimeout(60), ct);
                    // İstisna cevabı da "burada bir cihaz var" demektir
                    if (t.Outcome is not (ModbusOutcome.Ok or ModbusOutcome.Exception)) continue;
                    keep = true;
                    return new FoundDrive(line, slave);
                }
            }
            finally
            {
                if (!keep) await line.DisposeAsync();
            }
        }
        return null;
    }
}
