using System.Globalization;

namespace MyG.DriveAssistant.Core.Drives;

public sealed record ManualHit(ManualGroup Group, ManualParameter Parameter);

/// <summary>
/// Parametre araması: kod, ad, açıklama ve seçenek metni. Büyük/küçük harf (İ/I/ı/i aynı) ve kod ayraçları önemsizdir.
/// </summary>
public static class ManualSearch
{
    /// <summary>Kod eşleşmeleri (tam, baştan, içinde) önce gelir; eşitlerde kılavuz sırası korunur. Boş arama her şeyi döndürür.</summary>
    public static IReadOnlyList<ManualHit> Find(DriveManual manual, string? query)
    {
        ArgumentNullException.ThrowIfNull(manual);
        var all = manual.Groups.SelectMany(g => g.Parameters.Select(p => new ManualHit(g, p)));
        var text = Fold((query ?? "").Trim());
        if (text.Length == 0) return [.. all];
        var code = Compact(text);
        return [.. all.Select(h => (Hit: h, Rank: Rank(h.Parameter, text, code))).Where(x => x.Rank >= 0).OrderBy(x => x.Rank).Select(x => x.Hit)];
    }

    /// <summary>Metinlerden biri aramayı içeriyor mu (Türkçe harf farkı önemsiz). Boş arama her şeyi bulur.</summary>
    public static bool HasText(string? query, params IEnumerable<string?> values)
    {
        var text = Fold((query ?? "").Trim());
        return values.Any(v => v is not null && Fold(v).Contains(text, StringComparison.Ordinal));
    }

    /// <summary>Kod aramayı içeriyor mu; ayraçlar önemsiz.</summary>
    public static bool HasCode(string? query, string code)
    {
        ArgumentNullException.ThrowIfNull(code);
        var text = Compact(Fold((query ?? "").Trim()));
        return text.Length > 0 && Compact(Fold(code)).Contains(text, StringComparison.Ordinal);
    }

    /// <summary>Onaltılık adres araması: "2103", "2103H" ve "0x2103" aynı register'dır; baştan yazılan kısım da bulur ("210").</summary>
    public static bool HasAddress(string? query, ushort address)
    {
        var text = Compact(Fold((query ?? "").Trim()));
        if (text.StartsWith("0x", StringComparison.Ordinal)) text = text[2..];
        if (text.EndsWith('h')) text = text[..^1];
        if (text.Length is 0 or > 4 || !ushort.TryParse(text, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var value)) return false;
        return value == address || address.ToString("x4", CultureInfo.InvariantCulture).StartsWith(text, StringComparison.Ordinal);
    }

    private static int Rank(ManualParameter p, string text, string code)
    {
        if (code.Length > 0)
        {
            var own = Compact(Fold(p.Code));
            if (own == code) return 0;
            if (own.StartsWith(code, StringComparison.Ordinal)) return 1;
            if (own.Contains(code, StringComparison.Ordinal)) return 2;
        }
        return Has(p.Code) || Has(p.Name) || Has(p.Description) || p.Options.Any(o => Has(o.Text)) ? 3 : -1;

        bool Has(string? value) => value is not null && Fold(value).Contains(text, StringComparison.Ordinal);
    }

    private static string Fold(string value) => string.Create(value.Length, value, static (span, source) =>
    {
        for (var i = 0; i < source.Length; i++) span[i] = source[i] is 'İ' or 'I' or 'ı' ? 'i' : char.ToLowerInvariant(source[i]);
    });

    private static string Compact(string code) => string.Concat(code.Where(c => c is not ('-' or '.' or '_' or ' ')));
}
