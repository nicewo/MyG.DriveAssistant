using System.Collections.Concurrent;
using System.Globalization;

namespace MyG.DriveAssistant.Core.Drives;

/// <summary>Full: kılavuzun tamamı; Partial: dosya var ama eksik; BasicOnly: dosya yok, liste profilden üretildi.</summary>
public enum ManualStatus { Full, Partial, BasicOnly }

public sealed record ManualEntry(DriveManual Manual, ManualStatus Status);

/// <summary>Kılavuz verisini seri istendiğinde okur ve bellekte tutar; açılışta hiçbir dosya okunmaz.</summary>
public sealed class ManualCatalog
{
    private const string Prefix = "manuals/", Suffix = ".json";

    private readonly IReadOnlyList<DriveProfile> _drives;
    private readonly IReadOnlyDictionary<string, Func<string>> _files;
    private readonly ConcurrentDictionary<string, ManualEntry> _cache = new(StringComparer.Ordinal);

    /// <param name="drives">Bilinen profiller.</param>
    /// <param name="files">driveId → dosya içeriğini okuyan işlev.</param>
    public ManualCatalog(IReadOnlyList<DriveProfile> drives, IReadOnlyDictionary<string, Func<string>> files)
    {
        _drives = drives;
        _files = files;
    }

    /// <summary>Verisi dosyadan gelen serilerin kimlikleri.</summary>
    public IEnumerable<string> FileIds => _files.Keys;

    /// <summary>Kaynak adı "manuals/delta/ms300.json" → kimlik "delta-ms300".</summary>
    public static ManualCatalog LoadEmbedded(DriveCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        var asm = typeof(ManualCatalog).Assembly;
        var files = asm.GetManifestResourceNames()
            .Where(n => n.StartsWith(Prefix, StringComparison.Ordinal))
            .ToDictionary(n => n[Prefix.Length..^Suffix.Length].Replace('/', '-'), n => (Func<string>)(() => DriveCatalog.Read(asm, n)), StringComparer.Ordinal);
        return new ManualCatalog(catalog.Drives, files);
    }

    /// <exception cref="FormatException">Dosya bozuk ya da tutarsız.</exception>
    public ManualEntry For(DriveProfile drive)
    {
        ArgumentNullException.ThrowIfNull(drive);
        return _cache.GetOrAdd(drive.Id, _ => Load(drive));
    }

    public static DriveManual Parse(string json, IReadOnlyList<DriveProfile> drives, string name = "kılavuz")
    {
        var m = DriveCatalog.Deserialize<DriveManual>(json, name);
        var errors = ManualValidator.Check(m, drives.FirstOrDefault(d => d.Id == m.DriveId));
        return errors.Count == 0 ? m : throw new FormatException($"{name}: {string.Join(" | ", errors)}");
    }

    private ManualEntry Load(DriveProfile drive)
    {
        if (!_files.TryGetValue(drive.Id, out var read)) return new ManualEntry(Basic(drive), ManualStatus.BasicOnly);
        var name = Prefix + drive.Id;
        var manual = Parse(read(), _drives, name);
        if (manual.DriveId != drive.Id) throw new FormatException($"{name}: driveId '{manual.DriveId}' dosya yoluyla uyuşmuyor.");
        return new ManualEntry(manual, manual.Complete ? ManualStatus.Full : ManualStatus.Partial);
    }

    /// <summary>Profildeki parametre, klemens ve register'lardan üretilen temel liste.</summary>
    private static DriveManual Basic(DriveProfile d) => new()
    {
        Schema = DriveCatalog.SchemaVersion,
        DriveId = d.Id,
        Source = new ManualSource
        {
            Title = d.Manuals.Count > 0 ? d.Manuals[0].Title : d.Source,
            Revision = "",
            Url = d.Manuals.Count > 0 ? d.Manuals[0].Url : "",
        },
        Complete = false,
        Missing = ["Tam parametre listesi", "Bağlantı şekilleri", "Arıza kodları"],
        Groups = [.. d.Parameters.GroupBy(p => p.Group).OrderBy(g => g.Key).Select(g => new ManualGroup
        {
            Code = g.Key.ToString().ToLowerInvariant(),
            Name = GroupName(g.Key),
            Parameters = [.. g.Select(BasicParameter)],
        })],
        Terminals = [.. d.Terminals.Select(t => new ManualTerminal
        {
            Name = t.Name,
            Section = t.Kind == TerminalKind.Rs485 ? TerminalSection.Communication : TerminalSection.Control,
            Description = t.Description,
        })],
        Registers = [.. d.Registers.Select(BasicRegister)],
    };

    private static string GroupName(ParameterGroup group) => group switch
    {
        ParameterGroup.Motor => "Motor",
        ParameterGroup.Ramp => "Rampa",
        ParameterGroup.Command => "Komut",
        ParameterGroup.Input => "Giriş / çıkış",
        ParameterGroup.Protection => "Koruma",
        ParameterGroup.Communication => "Haberleşme",
        ParameterGroup.Info => "Sürücü bilgisi",
        _ => throw new InvalidOperationException(group.ToString()),
    };

    private static ManualParameter BasicParameter(DriveParameter p) => new()
    {
        Code = p.Code,
        Name = p.Name,
        Range = p.Min is { } min && p.Max is { } max ? string.Create(CultureInfo.InvariantCulture, $"{min} – {max}") : "",
        Default = p.Default is { } value ? p.Format(value) : "",
        Unit = p.Unit,
        Address = p.Address,
        ReadOnly = p.ReadOnly,
        Options = [.. p.Options.Select(o => new ManualOption { Value = p.Format(o.Value), Text = o.Text })],
        Notes = p.Note is null ? [] : [p.Note],
    };

    /// <summary>Profil register adları "(yaz)" / "(oku)" ile biter; bölüm ve erişim buradan çıkar.</summary>
    private static ManualRegister BasicRegister(DriveRegister r)
    {
        var write = r.Name.Contains("(yaz)", StringComparison.Ordinal);
        var read = r.Name.Contains("(oku)", StringComparison.Ordinal);
        return new ManualRegister
        {
            Section = r.Name.Contains("Arıza", StringComparison.Ordinal) ? RegisterSection.Fault
                : write || r.RunCommand ? RegisterSection.Command : RegisterSection.Monitor,
            Address = r.Address,
            Name = r.Name,
            Access = write ? RegisterAccess.W : read ? RegisterAccess.R : RegisterAccess.Rw,
            Description = r.Description,
        };
    }
}
