using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MyG.DriveAssistant.Core.Drives;

/// <summary>Core'a gömülü profil ve tarifleri okur, doğrular. Tanınmayan alan, eksik alan ya da tutarsızlık hatadır.</summary>
public sealed class DriveCatalog
{
    public const int SchemaVersion = 1;

    internal static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        RespectNullableAnnotations = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, allowIntegerValues: false) },
    };

    public IReadOnlyList<DriveProfile> Drives { get; }
    public IReadOnlyList<Recipe> Recipes { get; }

    private DriveCatalog(IReadOnlyList<DriveProfile> drives, IReadOnlyList<Recipe> recipes)
    {
        Drives = drives;
        Recipes = recipes;
    }

    public static DriveCatalog LoadEmbedded()
    {
        var asm = typeof(DriveCatalog).Assembly;
        var names = asm.GetManifestResourceNames().Order(StringComparer.Ordinal).ToList();
        return Create(
            names.Where(n => n.StartsWith("profiles/", StringComparison.Ordinal)).Select(n => ParseProfile(Read(asm, n), n)),
            names.Where(n => n.StartsWith("recipes/", StringComparison.Ordinal)).Select(n => ParseRecipe(Read(asm, n), n)));
    }

    public static DriveCatalog Create(IEnumerable<DriveProfile> profiles, IEnumerable<Recipe> recipes)
    {
        var drives = profiles.OrderBy(d => d.Brand, StringComparer.Ordinal).ThenBy(d => d.Series, StringComparer.Ordinal).ToList();
        var all = recipes.ToList();
        var errors = new List<string>();
        errors.AddRange(Duplicates(drives.Select(d => d.Id)).Select(id => $"Profil kimliği iki kez: {id}"));
        errors.AddRange(Duplicates(all.Select(r => r.Id)).Select(id => $"Tarif kimliği iki kez: {id}"));
        ThrowIfAny("Katalog", errors);

        var fragments = all.Where(r => r.Fragment).ToDictionary(r => r.Id, StringComparer.Ordinal);
        var merged = all.Where(r => !r.Fragment).Select(r => Merge(r, fragments)).OrderBy(r => r.Order).ToList();
        foreach (var r in merged) ThrowIfAny($"Tarif {r.Id}", DriveDataValidator.Check(r));
        return new DriveCatalog(drives, merged);
    }

    public static DriveProfile ParseProfile(string json, string name = "profil")
    {
        var p = Deserialize<DriveProfile>(json, name);
        ThrowIfAny(name, DriveDataValidator.Check(p));
        return p;
    }

    /// <summary>Yalnız ayrıştırır; ortak parçalar birleşince <see cref="Create"/> doğrular.</summary>
    public static Recipe ParseRecipe(string json, string name = "tarif") => Deserialize<Recipe>(json, name);

    internal static T Deserialize<T>(string json, string name)
    {
        try
        {
            return JsonSerializer.Deserialize<T>(json, Json) ?? throw new FormatException($"{name}: boş dosya.");
        }
        catch (JsonException ex)
        {
            throw new FormatException($"{name}: {ex.Message}", ex);
        }
    }

    /// <summary>Ortak parçaların girişleri/atamaları tarifin kendisinden önce gelir (önce motor, sonra komut kaynağı).</summary>
    private static Recipe Merge(Recipe r, Dictionary<string, Recipe> fragments)
    {
        var parts = r.Includes
            .Select(id => fragments.TryGetValue(id, out var f) ? f : throw new FormatException($"Tarif {r.Id}: '{id}' parçası yok."))
            .Append(r).ToList();
        return r with
        {
            Inputs = [.. parts.SelectMany(p => p.Inputs)],
            Assignments = [.. parts.SelectMany(p => p.Assignments)],
            Connections = [.. parts.SelectMany(p => p.Connections)],
            Steps = [.. parts.SelectMany(p => p.Steps)],
            Warnings = [.. parts.SelectMany(p => p.Warnings)],
        };
    }

    internal static string Read(Assembly asm, string name)
    {
        using var reader = new StreamReader(asm.GetManifestResourceStream(name)!);
        return reader.ReadToEnd();
    }

    internal static IEnumerable<string> Duplicates(IEnumerable<string> items) => items.GroupBy(x => x, StringComparer.Ordinal).Where(g => g.Count() > 1).Select(g => g.Key);

    private static void ThrowIfAny(string name, IReadOnlyList<string> errors)
    {
        if (errors.Count > 0) throw new FormatException($"{name}: {string.Join(" | ", errors)}");
    }
}
