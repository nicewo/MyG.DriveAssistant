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
