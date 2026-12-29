using System.Text.RegularExpressions;

namespace MyG.DriveAssistant.Core.Drives;

/// <summary>JSON'un biçimi doğru olsa da anlamı yanlış olabilecek yerleri yakalar (adres çakışması, aralık dışı fabrika değeri…).</summary>
public static partial class DriveDataValidator
{
    [GeneratedRegex(@"\{[^}]*\}")]
    private static partial Regex Braces();

    [GeneratedRegex(@"^\{(?:[tpid]):[A-Za-z0-9|]+\}$")]
    private static partial Regex ValidPlaceholder();

    public static IReadOnlyList<string> Check(DriveProfile p)
    {
        ArgumentNullException.ThrowIfNull(p);
        var e = new List<string>();
        if (p.Schema != DriveCatalog.SchemaVersion) e.Add($"şema {p.Schema} desteklenmiyor");
        if (p.VoltageClasses.Count == 0) e.Add("gerilim sınıfı yok");
        e.AddRange(DriveCatalog.Duplicates(p.Parameters.Select(x => x.Code)).Select(c => $"parametre kodu iki kez: {c}"));
        e.AddRange(DriveCatalog.Duplicates(p.Parameters.Select(x => x.Role)).Select(c => $"parametre rolü iki kez: {c}"));
        e.AddRange(DriveCatalog.Duplicates(p.Parameters.Where(x => x.Address is not null).Select(x => x.Address!.ToUpperInvariant())).Select(c => $"Modbus adresi iki kez: {c}"));
        e.AddRange(DriveCatalog.Duplicates(p.Terminals.Select(x => x.Role)).Select(c => $"klemens rolü iki kez: {c}"));
        foreach (var x in p.Parameters)
        {
            if (x.Address is not null && !DriveParameter.TryParseAddress(x.Address, out _)) e.Add($"{x.Code}: geçersiz adres '{x.Address}'");
            if (x.Decimals is < 0 or > 3)
            {
                e.Add($"{x.Code}: decimals 0–3 olmalı");
                continue;
            }
            if (x.Hex && x.Decimals > 0) e.Add($"{x.Code}: onaltılık değerde ondalık olmaz");
            if (x.Min is null != x.Max is null) e.Add($"{x.Code}: min ve max birlikte verilmeli");
            if (x.Min > x.Max) e.Add($"{x.Code}: min > max");
            if (!x.ReadOnly && x.Min is null && x.Options.Count == 0) e.Add($"{x.Code}: yazılabilir ama aralık ya da seçenek yok");
            e.AddRange(DriveCatalog.Duplicates(x.Options.SelectMany(o => o.Aliases.Append(o.Key))).Select(k => $"{x.Code}: seçenek adı iki kez: {k}"));
            if (x.Options.Select(o => o.Value).Distinct().Count() != x.Options.Count) e.Add($"{x.Code}: seçenek değeri iki kez");
            foreach (var o in x.Options)
            {
                if (x.Check(o.Value) is { } bad) e.Add($"seçenek {o.Key}: {bad}");
            }
            if (x.Address is not null && x.Options.Any(o => o.Panel is not null)) e.Add("panel yazılı seçeneğin hat değeri bilinmez; adres verilmemeli");
            if (x.Default is { } d && x.Check(d) is { } error) e.Add($"fabrika değeri: {error}");
        }
        foreach (var a in new[] { p.Communication.StoppedCheckAddress, p.Communication.WriteOffset, p.Communication.SaveAddress })
        {
            if (a is not null && !DriveParameter.TryParseAddress(a, out _)) e.Add($"haberleşme: geçersiz adres '{a}'");
        }
        foreach (var r in p.Registers)
        {
            if (!DriveParameter.TryParseAddress(r.Address, out _)) e.Add($"register {r.Name}: geçersiz adres '{r.Address}'");
            if (r.Kind is not null && r.RunCommand) e.Add($"register {r.Name}: okuma türü olan satır komut olamaz");
        }
        e.AddRange(p.Registers.Where(r => r.Kind is not null).GroupBy(r => r.Kind).Where(g => g.Count() > 1).Select(g => $"register türü iki kez: {g.Key}"));
        if (p.FieldVerified is { } fv && string.IsNullOrWhiteSpace(fv.Drive)) e.Add("fieldVerified: sürücü modeli boş");
        foreach (var m in p.Manuals)
        {
            if (!m.Url.StartsWith("https://", StringComparison.Ordinal)) e.Add($"kılavuz adresi https olmalı: {m.Url}");
        }
        return e;
    }

    public static IReadOnlyList<string> Check(Recipe r)
    {
        ArgumentNullException.ThrowIfNull(r);
        var e = new List<string>();
        if (r.Schema != DriveCatalog.SchemaVersion) e.Add($"şema {r.Schema} desteklenmiyor");
        e.AddRange(DriveCatalog.Duplicates(r.Inputs.Select(i => i.Key)).Select(k => $"giriş iki kez: {k}"));

        Dictionary<string, string> defaults;
        try
        {
            defaults = PlanBuilder.DefaultInputs(r, new MotorNameplate());
        }
        catch (FormatException ex)
        {
            e.Add($"varsayılan değer: {ex.Message}");
            return e;
        }

        foreach (var i in r.Inputs)
        {
            CheckWhen(i.When, $"giriş {i.Key}");
            if (i.Kind == InputKind.Choice && i.Options.All(o => o.Key != i.Default)) e.Add($"giriş {i.Key}: varsayılan '{i.Default}' seçeneklerde yok");
            if (i.Kind == InputKind.Bool && i.Default is not ("true" or "false")) e.Add($"giriş {i.Key}: varsayılan true/false olmalı");
            if (i.Kind == InputKind.Number && (i.Min is null || i.Max is null)) e.Add($"giriş {i.Key}: min/max yok");
        }
        foreach (var a in r.Assignments)
        {
            CheckWhen(a.When, $"atama {a.Role}");
            if (a.Set is null == a.Formula is null) e.Add($"atama {a.Role}: set ya da formula, yalnız biri verilmeli");
            if (a.Set is ['{', .. var name, '}'] && name != PlanBuilder.MotorCooling && !defaults.ContainsKey(name)) e.Add($"atama {a.Role}: '{name}' girişi yok");
            CheckText(a.Note, $"atama {a.Role}");
            for (var x = a.Alternative; x is not null; x = x.Alternative)
            {
                if (x.Set is null == x.Formula is null) e.Add($"alternatif {x.Role}: set ya da formula, yalnız biri verilmeli");
                if (x.When is not null || x.Optional) e.Add($"alternatif {x.Role}: when/optional yalnız asıl atamada olur");
                CheckText(x.Note, $"alternatif {x.Role}");
            }
        }
        foreach (var c in r.Connections)
        {
            CheckWhen(c.When, $"bağlantı {c.From}-{c.To}");
            CheckText(c.Via, $"bağlantı {c.From}-{c.To}");
            CheckText(c.Note, $"bağlantı {c.From}-{c.To}");
        }
        foreach (var t in r.Steps.Concat(r.Warnings))
        {
            CheckWhen(t.When, "metin");
            CheckText(t.Text, "metin");
        }
        return e;

        void CheckWhen(string? when, string where)
        {
            try
            {
                PlanBuilder.IsActive(when, defaults);
            }
            catch (FormatException ex)
            {
                e.Add($"{where}: {ex.Message}");
            }
        }

        void CheckText(string? text, string where)
        {
            foreach (Match m in Braces().Matches(text ?? ""))
            {
                if (!ValidPlaceholder().IsMatch(m.Value)) e.Add($"{where}: tanınmayan yer tutucu {m.Value}");
            }
        }
    }
}
