using MyG.DriveAssistant.Core.Drives;

namespace MyG.DriveAssistant.Core.Tests;

public class VerificationTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "myg-verif-" + Guid.NewGuid().ToString("N"));
    private string FilePath => Path.Combine(_dir, VerificationStore.FileName);

    public void Dispose()
    {
        if (Directory.Exists(_dir)) Directory.Delete(_dir, recursive: true);
    }

    private static string FirstProfileJson()
    {
        var asm = typeof(DriveCatalog).Assembly;
        var name = asm.GetManifestResourceNames().Order(StringComparer.Ordinal).First(n => n.StartsWith("profiles/", StringComparison.Ordinal));
        using var reader = new StreamReader(asm.GetManifestResourceStream(name)!);
        return reader.ReadToEnd();
    }

    private static string WithField(string json, string field)
    {
        var i = json.IndexOf('{');
        return json[..(i + 1)] + $"\"fieldVerified\": {field}," + json[(i + 1)..];
    }

    [Fact]
    public void Profile_without_field_loads_with_null()
    {
        var p = DriveCatalog.ParseProfile(FirstProfileJson());
        Assert.Null(p.FieldVerified);
        Assert.False(DriveBadge.Of(p).IsVerified);
        Assert.Equal("Kılavuzdan, denenmedi", DriveBadge.Of(p).Text);
    }

    [Fact]
    public void No_embedded_profile_claims_field_verification()
    {
        Assert.All(DriveCatalog.LoadEmbedded().Drives, d => Assert.Null(d.FieldVerified));
    }

    [Fact]
    public void Profile_with_field_is_read()
    {
        var p = DriveCatalog.ParseProfile(WithField(FirstProfileJson(), """{"date":"2026-03-14","drive":"Deneme 1,5 kW","note":"RS-485 yazma"}"""));
        Assert.NotNull(p.FieldVerified);
        Assert.Equal(new DateOnly(2026, 3, 14), p.FieldVerified.Date);
        Assert.Equal("Deneme 1,5 kW", p.FieldVerified.Drive);
        var badge = DriveBadge.Of(p);
        Assert.Equal(VerificationLevel.Field, badge.Level);
        Assert.Equal("Sahada doğrulandı", badge.Text);
        Assert.Contains("14.03.2026", badge.Detail);
    }

    [Fact]
    public void Field_with_blank_drive_is_rejected()
    {
        Assert.Throws<FormatException>(() => DriveCatalog.ParseProfile(WithField(FirstProfileJson(), """{"date":"2026-03-14","drive":" "}""")));
    }

    [Fact]
    public void Unknown_field_member_is_still_rejected()
    {
        Assert.Throws<FormatException>(() => DriveCatalog.ParseProfile(WithField(FirstProfileJson(), """{"date":"2026-03-14","drive":"x","bogus":1}""")));
    }

    [Fact]
    public void Report_contains_verification_line()
    {
        var catalog = DriveCatalog.LoadEmbedded();
        var d = catalog.Drives.Single(x => x.Id == "delta-ms300");
        var r = catalog.Recipes.Single(x => x.Id == "terminal-run-modbus-speed");
        var motor = new MotorNameplate { Power = 1.5m, Voltage = 400, Current = 3.4m, Frequency = 50, Speed = 1420 };
        var plan = PlanBuilder.Build(d, d.VoltageClasses[^1], r, motor, new Dictionary<string, string>(PlanBuilder.DefaultInputs(r, motor)) { ["driveCurrent"] = "4.2" });
        var info = new ReportInfo("", "", "", "", new DateTime(2026, 1, 1));
        var empty = new HashSet<string>();
        var html = SetupReport.ToHtml(plan, info, empty, empty, "v0");
        Assert.Contains("Veri durumu", html);
        Assert.Contains(System.Net.WebUtility.HtmlEncode(DriveBadge.Of(d).Detail), html);
        var local = SetupReport.ToHtml(plan, info, empty, empty, "v0", new DriveBadge(VerificationLevel.ThisPc, "Bu PC'de doğrulandı", "Bu bilgisayarda doğrulandı"));
        Assert.Contains(System.Net.WebUtility.HtmlEncode("Bu bilgisayarda doğrulandı"), local);
    }

    [Fact]
    public void Store_roundtrip_gives_this_pc_badge()
    {
        var p = DriveCatalog.ParseProfile(FirstProfileJson());
        var store = new VerificationStore(FilePath);
        store.Add(p.Id, "v0.1.5", new DateOnly(2026, 5, 1));

        var again = new VerificationStore(FilePath);
        var found = Assert.Single(again.Items);
        Assert.Equal((p.Id, new DateOnly(2026, 5, 1), "v0.1.5"), (found.Series, found.Date, found.Version));
        var badge = DriveBadge.Of(p, again);
        Assert.Equal(VerificationLevel.ThisPc, badge.Level);
        Assert.Equal("Bu PC'de doğrulandı", badge.Text);
    }

    [Fact]
    public void Store_adding_same_series_updates_it()
    {
        var store = new VerificationStore(FilePath);
        store.Add("a", "v1", new DateOnly(2026, 1, 1));
        store.Add("b", "v1", new DateOnly(2026, 1, 1));
        store.Add("a", "v2", new DateOnly(2026, 2, 2));
        var again = new VerificationStore(FilePath);
        Assert.Equal(2, again.Items.Count);
        Assert.Equal("v2", again.Find("a")!.Version);
    }

    [Theory]
    [InlineData("{ bu json degil")]
    [InlineData("")]
    [InlineData("[1,2,3]")]
    [InlineData("""{"verified":[null,{"series":"","date":"2026-01-01"},{"series":"x","date":"bozuk"}]}""")]
    [InlineData("""{"verified":"yanlis"}""")]
    public void Corrupt_local_file_is_ignored(string content)
    {
        Directory.CreateDirectory(_dir);
        File.WriteAllText(FilePath, content);
        var store = new VerificationStore(FilePath);
        Assert.Empty(store.Items);
        Assert.Null(store.Find("x"));
        var p = DriveCatalog.ParseProfile(FirstProfileJson());
        Assert.Equal(VerificationLevel.Manual, DriveBadge.Of(p, store).Level);
    }

    [Fact]
    public void Corrupt_local_file_is_replaced_on_next_save()
    {
        Directory.CreateDirectory(_dir);
        File.WriteAllText(FilePath, "çöp");
        var store = new VerificationStore(FilePath);
        store.Add("a", "v1", new DateOnly(2026, 1, 1));
        Assert.Single(new VerificationStore(FilePath).Items);
    }

    [Fact]
    public void Missing_file_is_empty()
    {
        Assert.Empty(new VerificationStore(FilePath).Items);
    }
}
