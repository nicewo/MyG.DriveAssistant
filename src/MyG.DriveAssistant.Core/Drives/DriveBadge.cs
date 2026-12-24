using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MyG.DriveAssistant.Core.Drives;

/// <summary>Profil dosyasındaki sahada doğrulama kaydı. Alan yoksa profil denenmemiş sayılır.</summary>
public sealed record FieldVerification
{
    public required DateOnly Date { get; init; }
    /// <summary>Denenen sürücünün tam modeli, ör. "MS300 3,7 kW".</summary>
    public required string Drive { get; init; }
    public string? Note { get; init; }
}

public enum VerificationLevel
{
    /// <summary>Yalnız kılavuzdan; hiçbir sürücüde denenmedi.</summary>
    Manual,
    /// <summary>Bu bilgisayarda teknisyen "çalıştı" dedi.</summary>
    ThisPc,
    /// <summary>Profile işlenmiş sahada doğrulama.</summary>
    Field,
}

/// <summary>Sürücü seçiminde ve raporda gösterilen doğrulama durumu.</summary>
public sealed record DriveBadge(VerificationLevel Level, string Text, string Detail)
{
    public bool IsVerified => Level != VerificationLevel.Manual;

    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    public static DriveBadge Of(DriveProfile profile, VerificationStore? local = null)
    {
        ArgumentNullException.ThrowIfNull(profile);
        if (profile.FieldVerified is { } f)
        {
            var note = string.IsNullOrWhiteSpace(f.Note) ? "" : $" {f.Note.Trim()}";
            return new(VerificationLevel.Field, "Sahada doğrulandı", string.Create(Tr, $"Sahada doğrulandı: {f.Drive}, {f.Date:dd.MM.yyyy}.{note}"));
        }
        if (local?.Find(profile.Id) is { } l)
        {
            return new(VerificationLevel.ThisPc, "Bu PC'de doğrulandı", string.Create(Tr, $"Bu bilgisayarda doğrulandı: {l.Date:dd.MM.yyyy}, sürüm {l.Version}."));
        }
        return new(VerificationLevel.Manual, "Kılavuzdan, denenmedi", "Kılavuzdan alındı; gerçek sürücüde denenmedi.");
    }
}

public sealed record LocalVerification(string Series, DateOnly Date, string Version);

/// <summary>
/// "Bu seri çalıştı" kayıtları (%AppData%\MYG TECH\DriveAssistant\dogrulananlar.json).
/// Bozuk ya da okunamayan dosya yok sayılır: boş liste olarak başlar, ilk kayıtta yeniden yazılır.
/// Yol verilmezse yalnız bellekte tutulur.
/// </summary>
public sealed class VerificationStore
{
    public const string FileName = "dogrulananlar.json";

    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
    };

    private readonly string? _path;
    private readonly List<LocalVerification> _items;

    public VerificationStore(string? path = null)
    {
        _path = path;
        _items = path is null ? [] : Load(path);
    }

    public IReadOnlyList<LocalVerification> Items => _items;

    public LocalVerification? Find(string series) => _items.FirstOrDefault(i => i.Series == series);

    /// <summary>Aynı seri varsa güncellenir. Dosya yazılamazsa IOException / UnauthorizedAccessException atar; bellekteki kayıt değişmez.</summary>
    public void Add(string series, string version, DateOnly date)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(series);
        var next = _items.Where(i => i.Series != series).Append(new LocalVerification(series, date, version ?? "")).ToList();
        if (_path is not null) Save(_path, next);
        _items.Clear();
        _items.AddRange(next);
    }

    private sealed class FileModel
    {
        [JsonPropertyName("verified")]
        public List<Entry?>? Verified { get; set; }
    }

    private sealed class Entry
    {
        public string? Series { get; set; }
        public DateOnly? Date { get; set; }
        public string? Version { get; set; }
    }

    private static List<LocalVerification> Load(string path)
    {
        try
        {
            if (!File.Exists(path)) return [];
            var model = JsonSerializer.Deserialize<FileModel>(File.ReadAllText(path), Json);
            return [.. (model?.Verified ?? [])
                .Where(e => e is { Series: { Length: > 0 }, Date: not null })
                .Select(e => new LocalVerification(e!.Series!, e.Date!.Value, e.Version ?? ""))
                .GroupBy(e => e.Series).Select(g => g.Last())];
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException or NotSupportedException or InvalidOperationException)
        {
            return [];
        }
    }

    private static void Save(string path, List<LocalVerification> items)
    {
        var dir = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
        var model = new FileModel { Verified = [.. items.Select(i => new Entry { Series = i.Series, Date = i.Date, Version = i.Version })] };
        var temp = path + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(model, Json));
        File.Move(temp, path, overwrite: true);
    }
}
