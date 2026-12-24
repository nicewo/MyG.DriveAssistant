using System.Globalization;
using System.Text.RegularExpressions;

namespace MyG.DriveAssistant.Core.Drives;

/// <summary>Tarifi bir sürücü profiline uygular. Hatalı girişte istisna atmaz; <see cref="SetupPlan.Messages"/> içine hata yazar.</summary>
public static partial class PlanBuilder
{
    /// <summary>Tarifte "{motor.cooling}": etiketteki soğutma bilgisinden "standard" / "forcedCooling".</summary>
    internal const string MotorCooling = "motor.cooling";

    [GeneratedRegex(@"\{(?<kind>[tpid]):(?<name>[A-Za-z0-9|]+)\}")]
    private static partial Regex Placeholder();

    /// <summary>Tarifin bu sürücüde neden kullanılamayacağını listeler; boşsa kullanılabilir.</summary>
    public static IReadOnlyList<string> MissingRoles(DriveProfile drive, Recipe recipe)
    {
        ArgumentNullException.ThrowIfNull(drive);
        ArgumentNullException.ThrowIfNull(recipe);
        return
        [
            .. recipe.Assignments.Where(a => !a.Optional && Pick(drive, a) is null).Select(a => a.Role),
            .. recipe.Connections.Where(c => !c.Optional).SelectMany(c => c.To is null ? new[] { c.From } : [c.From, c.To]).Where(r => drive.TerminalByRole(r) is null).Distinct(),
        ];
    }

    /// <summary>Rolü bu sürücüde bulunan ilk seçenek (atamanın kendisi, yoksa alternatifleri); hiçbiri yoksa null.</summary>
    private static (RecipeAssignment Assignment, DriveParameter Parameter)? Pick(DriveProfile drive, RecipeAssignment a)
    {
        for (var x = a; x is not null; x = x.Alternative)
        {
            if (drive.ParameterByRole(x.Role) is { } p) return (x, p);
        }
        return null;
    }

    /// <summary>Seçim girişinin bu sürücüde geçerli seçenekleri. Sürücü ayarı hiç bilmiyorsa yalnız varsayılan kalır.</summary>
    public static IReadOnlyList<InputOption> SupportedOptions(DriveProfile? drive, Recipe recipe, RecipeInput input)
    {
        ArgumentNullException.ThrowIfNull(recipe);
        ArgumentNullException.ThrowIfNull(input);
        if (drive is null || input.Kind != InputKind.Choice) return input.Options;
        var token = "{" + input.Key + "}";
        var uses = recipe.Assignments.Where(a => a.Set == token).ToList();
        if (uses.Count == 0) return input.Options;
        var picks = uses.Select(a => Pick(drive, a)).ToList();
        if (picks.All(p => p?.Assignment.Set != token)) return [.. input.Options.Where(o => o.Key == input.Default)];
        return [.. input.Options.Where(o => picks.All(p => p?.Assignment.Set != token || p.Value.Parameter.OptionByKey(o.Key) is not null))];
    }

    /// <summary>Giriş bu seride soruluyor mu.</summary>
    public static bool Applies(DriveProfile? drive, RecipeInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        return input.ForRole is null || drive?.ParameterByRole(input.ForRole) is not null;
    }

    /// <summary>Girişlerin varsayılanları (sayı formülleri motor etiketiyle hesaplanır).</summary>
    public static Dictionary<string, string> DefaultInputs(Recipe recipe, MotorNameplate motor)
    {
        ArgumentNullException.ThrowIfNull(recipe);
        ArgumentNullException.ThrowIfNull(motor);
        var values = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var input in recipe.Inputs)
        {
            values[input.Key] = input.Kind == InputKind.Number
                ? FormulaEvaluator.Evaluate(input.Default, n => Variable(n, motor, values)).ToString("0.##", CultureInfo.InvariantCulture)
                : input.Default;
        }
        return values;
    }

    /// <summary>Koşul: "giriş" (bool true), "!giriş", "giriş=değer", "giriş!=değer". Boş koşul her zaman doğrudur.</summary>
    public static bool IsActive(string? when, IReadOnlyDictionary<string, string> inputs)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        if (string.IsNullOrWhiteSpace(when)) return true;
        string Get(string key) => inputs.TryGetValue(key, out var v) ? v : throw new FormatException($"Koşul '{when}': '{key}' girişi yok.");
        if (when.Split("!=", 2) is [var nk, var nv]) return Get(nk) != nv;
        if (when.Split('=', 2) is [var k, var v]) return Get(k) == v;
        return when[0] == '!' ? Get(when[1..]) != "true" : Get(when) == "true";
    }

    public static bool TryParseNumber(string? text, out decimal value) =>
        decimal.TryParse(text?.Trim().Replace(',', '.'), NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);

    public static SetupPlan Build(DriveProfile drive, VoltageClass supply, Recipe recipe, MotorNameplate motor, IReadOnlyDictionary<string, string> inputs)
    {
        ArgumentNullException.ThrowIfNull(drive);
        ArgumentNullException.ThrowIfNull(supply);
        ArgumentNullException.ThrowIfNull(recipe);
        ArgumentNullException.ThrowIfNull(motor);
        ArgumentNullException.ThrowIfNull(inputs);

        var messages = new List<PlanMessage>(motor.Check(supply));
        messages.AddRange(MissingRoles(drive, recipe).Select(r => new PlanMessage(MessageLevel.Error, $"{drive} bu tarif için gerekli '{r}' özelliğini tanımlamıyor.")));
        messages.AddRange(CheckInputs(drive, recipe, inputs).Select(t => new PlanMessage(MessageLevel.Error, t)));
        if (messages.Any(m => m.Level == MessageLevel.Error))
        {
            // Eksik/yanlış girişle yarım liste vermek, tam sanılıp sürücüye girilebilir
            return new SetupPlan(drive, supply, recipe, motor, [], [], [], messages);
        }

        var items = new List<PlanItem>();
        foreach (var a in recipe.Assignments.Where(a => IsActive(a.When, inputs)))
        {
            if (Pick(drive, a) is not var (used, p)) continue; // isteğe bağlı rol, bu seride yok
            try
            {
                var value = p.Round(Resolve(used, p, motor, inputs));
                if (items.Find(i => i.Parameter == p) is { } same)
                {
                    // İki rol aynı parametreye çıkabilir (ABB 1201: iki seçim girişi tek kod); değer aynıysa tek satır
                    if (same.Value != value) messages.Add(new(MessageLevel.Error, $"{p.Code}: tarif iki farklı değer istiyor."));
                    continue;
                }
                if (p.Check(value) is { } error) messages.Add(new(MessageLevel.Error, $"{p.Name}: {error}"));
                else items.Add(new PlanItem(p, value, used.Note is null ? p.Note : Expand(used.Note, drive, inputs)));
            }
            catch (FormatException ex)
            {
                messages.Add(new(MessageLevel.Error, $"{p.Code} {p.Name}: {ex.Message}"));
            }
        }

        if (inputs.TryGetValue("maxHz", out var maxText) && TryParseNumber(maxText, out var maxHz) && maxHz > motor.Frequency)
        {
            messages.Add(new(MessageLevel.Warning, $"En yüksek frekans ({maxHz:0.##} Hz) motor etiketinin ({motor.Frequency:0.##} Hz) üstünde: tork düşer, rulman ve makine bu devre uygun olmalı."));
        }
        messages.AddRange(recipe.Warnings.Where(w => IsActive(w.When, inputs)).Select(w => new PlanMessage(MessageLevel.Warning, Expand(w.Text, drive, inputs))));
        messages.AddRange(drive.Notes.Select(n => new PlanMessage(MessageLevel.Info, n)));

        var connections = recipe.Connections
            .Where(c => IsActive(c.When, inputs))
            .Select(c => (c, from: drive.TerminalByRole(c.From), to: c.To is null ? null : drive.TerminalByRole(c.To)))
            .Where(x => x.from is not null && (x.c.To is null || x.to is not null))
            .Select(x => new PlanConnection(x.from!.Name, x.to?.Name, Expand(x.c.Via, drive, inputs), x.c.Note is null ? null : Expand(x.c.Note, drive, inputs),
                x.c.Bridge ? ConnectionKind.Bridge : x.to is not null ? ConnectionKind.Contact
                : x.from.Kind switch { TerminalKind.Relay => ConnectionKind.Relay, TerminalKind.Rs485 => ConnectionKind.Rs485, _ => ConnectionKind.Pot }))
            .ToList();
        if (drive.InputJumper is { } jumper && connections.FindLastIndex(c => c.Kind == ConnectionKind.Contact) is var last and >= 0)
        {
            connections.Insert(last + 1, new PlanConnection(jumper.From, jumper.To, "Köprü", jumper.Note, ConnectionKind.Bridge));
        }
        // Başkalarını sıfırlayan en önce, çalıştırma kaynağı en sonda; OrderBy kalan sırayı korur
        items = [.. items.OrderBy(i => i.Parameter.EnterFirst ? 0 : i.Parameter.Role == "runSource" ? 2 : 1)];
        var steps = recipe.Steps.Where(s => IsActive(s.When, inputs)).Select(s => Expand(s.Text, drive, inputs)).ToList();
        steps.InsertRange(Math.Min(4, steps.Count), drive.EntrySteps);

        // Tek bir geçersiz değer varsa da liste verilmez
        if (messages.Any(m => m.Level == MessageLevel.Error)) items.Clear();
        return new SetupPlan(drive, supply, recipe, motor, items, connections, steps, messages);
    }

    private static IEnumerable<string> CheckInputs(DriveProfile drive, Recipe recipe, IReadOnlyDictionary<string, string> inputs)
    {
        foreach (var i in recipe.Inputs)
        {
            if (!Applies(drive, i)) continue;
            if (!inputs.TryGetValue(i.Key, out var text))
            {
                yield return $"{i.Label}: değer girilmedi.";
                continue;
            }
            if (i.When is { } when && !IsActive(when, inputs)) continue;
            switch (i.Kind)
            {
                case InputKind.Number when !TryParseNumber(text, out _):
                    yield return $"{i.Label}: '{text}' sayı değil.";
                    break;
                case InputKind.Number when TryParseNumber(text, out var n) && (n < i.Min || n > i.Max):
                    yield return $"{i.Label}: {i.Min:0.##}–{i.Max:0.##} {i.Unit}".TrimEnd() + " aralığında olmalı.";
                    break;
                case InputKind.Choice when i.Options.All(o => o.Key != text):
                    yield return $"{i.Label}: bir seçenek seç.";
                    break;
                case InputKind.Bool when text is not ("true" or "false"):
                    yield return $"{i.Label}: evet/hayır olmalı.";
                    break;
            }
        }
        if (Number("minHz") is { } min && Number("maxHz") is { } max && min >= max)
        {
            yield return "En düşük frekans, en yüksek frekanstan küçük olmalı.";
        }
        foreach (var i in recipe.Inputs.Where(i => i.Key.StartsWith("step", StringComparison.Ordinal)))
        {
            if (Number(i.Key) is { } hz && Number("maxHz") is { } top && hz > top)
            {
                yield return $"{i.Label}: en yüksek frekansı ({top:0.##} Hz) aşıyor; sürücü bu hıza çıkmaz.";
            }
        }

        decimal? Number(string key) => inputs.TryGetValue(key, out var t) && TryParseNumber(t, out var v) ? v : null;
    }

    private static decimal Resolve(RecipeAssignment a, DriveParameter p, MotorNameplate motor, IReadOnlyDictionary<string, string> inputs)
    {
        if (a.Set is not { } key) return FormulaEvaluator.Evaluate(a.Formula!, n => Variable(n, motor, inputs));
        if (key is ['{', .. var name, '}']) key = name == MotorCooling ? (motor.ForcedCooling ? "forcedCooling" : "standard") : inputs[name];
        return key.Split('|').Select(p.OptionByKey).FirstOrDefault(o => o is not null)?.Value ?? throw new FormatException($"bu seride '{key}' seçeneği yok.");
    }

    private static decimal? Variable(string name, MotorNameplate m, IReadOnlyDictionary<string, string> inputs) => name switch
    {
        "motor.power" => m.Power,
        "motor.voltage" => m.Voltage,
        "motor.current" => m.Current,
        "motor.frequency" => m.Frequency,
        "motor.speed" => m.Speed,
        "motor.poles" => m.Poles,
        _ => inputs.TryGetValue(name, out var t) && TryParseNumber(t, out var v) ? v : null,
    };

    private static string Expand(string text, DriveProfile drive, IReadOnlyDictionary<string, string> inputs) =>
        Placeholder().Replace(text, m =>
        {
            var name = m.Groups["name"].Value;
            return m.Groups["kind"].Value switch
            {
                "t" => drive.TerminalByRole(name)?.Name,
                "p" => drive.ParameterByRole(name)?.Code,
                "d" => name switch
                {
                    "reset" => drive.FactoryReset,
                    "pot" => drive.PotValue,
                    "freqCommand" => drive.Communication.FrequencyCommand,
                    "faultContact" => drive.FaultContactNote,
                    "faultLogic" => drive.FaultContactClosesOnFault
                        ? "PLC arıza girişi sağlamken 0, arızada 1 olur (yalnız NO kontak var). Giriş 1 olunca arıza say"
                        : "PLC arıza girişi sağlamken 1 olmalı. Giriş 0 olunca arıza say",
                    "freqRegister" => drive.Communication.OutputFrequencyRegister,
                    _ => null,
                },
                _ => inputs.TryGetValue(name, out var v) ? v : null,
            } ?? "—";
        });
}
