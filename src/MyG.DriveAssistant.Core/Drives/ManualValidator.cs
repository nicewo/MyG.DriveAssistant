namespace MyG.DriveAssistant.Core.Drives;

/// <summary>Kılavuz verisinin anlam denetimi; biçim denetimini JSON ayarları yapar.</summary>
public static class ManualValidator
{
    /// <param name="m">Denetlenecek veri.</param>
    /// <param name="profile">Verinin ait olduğu profil; <c>driveId</c> bilinmiyorsa null.</param>
    public static IReadOnlyList<string> Check(DriveManual m, DriveProfile? profile)
    {
        ArgumentNullException.ThrowIfNull(m);
        var e = new List<string>();

        // Listedeki "null" öğeyi JSON ayarları yakalamaz
        if (HasNull(m))
        {
            e.Add("listede boş (null) öğe var");
            return e;
        }

        if (m.Schema != DriveCatalog.SchemaVersion) e.Add($"şema {m.Schema} desteklenmiyor");
        if (profile is null || profile.Id != m.DriveId) e.Add($"bilinmeyen driveId: {m.DriveId}");
        Required(m.Source.Title, "kaynak başlığı");
        if (m.Source.Url.Length > 0 && !m.Source.Url.StartsWith("https://", StringComparison.Ordinal)) e.Add($"kılavuz adresi https olmalı: {m.Source.Url}");
        if (m.Complete && m.Missing.Count > 0) e.Add("complete: true iken missing boş olmalı");

        Unique(m.Groups.Select(g => g.Code), "grup kodu");
        foreach (var g in m.Groups)
        {
            Required(g.Code, "grup kodu");
            Required(g.Name, $"grup {g.Code} adı");
        }

        var parameters = m.Groups.SelectMany(g => g.Parameters).ToList();
        Unique(parameters.Select(p => p.Code), "parametre kodu");
        foreach (var p in parameters)
        {
            Required(p.Code, "parametre kodu");
            Required(p.Name, $"parametre {p.Code} adı");
            if (p.Address is not null) Address(p.Address, p.Code);
            Page(p.Page, p.Code);
            Unique(p.Options.Select(o => o.Value), $"{p.Code} seçenek değeri");
            foreach (var o in p.Options)
            {
                Required(o.Value, $"{p.Code} seçenek değeri");
                Required(o.Text, $"{p.Code} seçenek metni");
            }
        }

        Unique(m.Diagrams.Select(d => d.Id), "şekil kimliği");
        foreach (var d in m.Diagrams)
        {
            Required(d.Id, "şekil kimliği");
            Required(d.Title, $"şekil {d.Id} başlığı");
            if (d.Rows.Count == 0) e.Add($"şekil {d.Id}: satır yok");
            Page(d.Page, d.Id);
            foreach (var r in d.Rows)
            {
                Required(r.From, $"şekil {d.Id} 'from'");
                Required(r.To, $"şekil {d.Id} 'to'");
            }
        }

        // Klemens adı yinelenebilir (iki ayrı GND, CM)
        foreach (var t in m.Terminals)
        {
            Required(t.Name, "klemens adı");
            Page(t.Page, t.Name);
        }

        foreach (var r in m.Registers)
        {
            Required(r.Name, "register adı");
            Address(r.Address, $"register {r.Name}");
            Page(r.Page, r.Name);
            foreach (var b in r.Bits)
            {
                Required(b.Bit, $"register {r.Name} biti");
                Required(b.Text, $"register {r.Name} bit anlamı");
            }
        }

        Unique(m.Faults.Select(f => $"{f.Code} {f.Number}".TrimEnd()), "arıza kodu");
        foreach (var f in m.Faults)
        {
            // Kılavuz bazı arızalara panel kodu vermez (VFD-VE fan arızası); register numarası yeterli.
            if (f.Number is null) Required(f.Code, "arıza kodu");
            Required(f.Name, $"arıza {f.Code} adı");
            Page(f.Page, f.Code);
        }

        if (profile is not null) CompareWithProfile(m, profile, parameters, e);
        return e;

        void Required(string value, string what)
        {
            if (string.IsNullOrWhiteSpace(value)) e.Add($"boş {what}");
        }

        void Unique(IEnumerable<string> items, string what) =>
            e.AddRange(DriveCatalog.Duplicates(items).Select(x => $"{what} iki kez: {x}"));

        void Address(string text, string where)
        {
            if (!DriveParameter.TryParseAddress(text, out _)) e.Add($"{where}: geçersiz adres '{text}'");
        }

        void Page(int? page, string where)
        {
            if (page < 1) e.Add($"{where}: sayfa 1'den küçük olamaz");
        }
    }

    /// <summary>Tam listede profildeki her kod bulunmalı; iki yerde de adres varsa aynı olmalı.</summary>
    private static void CompareWithProfile(DriveManual m, DriveProfile profile, List<ManualParameter> parameters, List<string> e)
    {
        var byCode = parameters.DistinctBy(p => p.Code, StringComparer.Ordinal).ToDictionary(p => p.Code, StringComparer.Ordinal);
        foreach (var p in profile.Parameters)
        {
            if (!byCode.TryGetValue(p.Code, out var full))
            {
                if (m.Complete) e.Add($"profildeki {p.Code} tam listede yok");
                continue;
            }
            if (p.Address is not null && full.Address is not null
                && DriveParameter.TryParseAddress(p.Address, out var a) && DriveParameter.TryParseAddress(full.Address, out var b) && a != b)
            {
                e.Add($"{p.Code}: adres profilde {p.Address}, listede {full.Address}");
            }
        }
    }

    private static bool HasNull(DriveManual m)
    {
        return Any(m.Missing) || Any(m.Groups) || Any(m.Diagrams) || Any(m.Terminals) || Any(m.Registers) || Any(m.Faults)
            || m.Groups.Any(g => Any(g.Parameters) || g.Parameters.Any(p => Any(p.Options) || Any(p.Notes) || Any(p.Models)))
            || m.Diagrams.Any(d => Any(d.Rows) || Any(d.Notes))
            || m.Registers.Any(r => Any(r.Bits))
            || m.Faults.Any(f => Any(f.Causes) || Any(f.Remedies));

        static bool Any<T>(IReadOnlyList<T> list) => list.Any(x => x is null);
    }
}
