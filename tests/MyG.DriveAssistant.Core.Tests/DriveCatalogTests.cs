using System.Globalization;
using MyG.DriveAssistant.Core.Drives;

namespace MyG.DriveAssistant.Core.Tests;

public class DriveCatalogTests
{
    private static readonly DriveCatalog Catalog = DriveCatalog.LoadEmbedded();
    private static readonly MotorNameplate Motor = new() { Power = 1.5m, Voltage = 400, Current = 3.4m, Frequency = 50, Speed = 1420 };

    private static DriveProfile Drive(string id) => Catalog.Drives.Single(d => d.Id == id);
    private static Recipe Recipe(string id) => Catalog.Recipes.Single(r => r.Id == id);

    private static SetupPlan Plan(string drive, string recipe, MotorNameplate? motor = null, params (string Key, string Value)[] changes)
    {
        var m = motor ?? Motor;
        var inputs = PlanBuilder.DefaultInputs(Recipe(recipe), m);
        foreach (var (k, v) in changes) inputs[k] = v;
        var d = Drive(drive);
        return PlanBuilder.Build(d, d.VoltageClasses.Single(v => v.Id == "460"), Recipe(recipe), m, inputs);
    }

    private static decimal Value(SetupPlan plan, string code) => plan.Items.Single(i => i.Code == code).Value;

    [Fact]
    public void Embedded_data_loads_with_expected_drives_and_recipes()
    {
        Assert.Equal(["delta-me300", "delta-ms300", "delta-vfd-e", "delta-vfd-el"], Catalog.Drives.Select(d => d.Id).Order());
        Assert.Equal(["two-wire-pot", "multi-speed", "modbus-control"], Catalog.Recipes.Select(r => r.Id));
    }

    [Fact]
    public void Delta_addresses_follow_parameter_code()
    {
        foreach (var p in Catalog.Drives.Where(d => d.Brand == "Delta").SelectMany(d => d.Parameters))
        {
            var parts = p.Code.Split('-', '.');
            Assert.Equal((int.Parse(parts[0], CultureInfo.InvariantCulture) << 8) | int.Parse(parts[1], CultureInfo.InvariantCulture), p.RegisterAddress);
        }
    }

    public static TheoryData<string, string> Combinations()
    {
        var data = new TheoryData<string, string>();
        foreach (var d in Catalog.Drives)
        {
            foreach (var r in Catalog.Recipes) data.Add(d.Id, r.Id);
        }
        return data;
    }

    /// <summary>Her tarif her seride, bütün seçim ve evet/hayır değerleriyle eksiksiz plan üretmeli.</summary>
    [Theory]
    [MemberData(nameof(Combinations))]
    public void Every_recipe_builds_on_every_drive_with_every_option(string drive, string recipe)
    {
        var variants = new List<(string, string)[]> { Array.Empty<(string, string)>() };
        foreach (var i in Recipe(recipe).Inputs.Where(i => i.Kind != InputKind.Number))
        {
            string[] values = i.Kind == InputKind.Bool ? ["true", "false"] : [.. i.Options.Select(o => o.Key)];
            variants = [.. variants.SelectMany(v => values.Select(x => v.Append((i.Key, x)).ToArray()))];
        }
        foreach (var v in variants)
        {
            var plan = Plan(drive, recipe, null, v);
            Assert.False(plan.HasErrors, string.Join(" | ", plan.Messages.Select(m => m.Text)));
            Assert.Equal(plan.Items.Count, plan.Items.Select(i => i.Code).Distinct().Count());
            Assert.All(plan.Items, i => Assert.Null(i.Parameter.Check(i.Value)));
            Assert.Equal("runSource", plan.Items[^1].Parameter.Role); // komut kaynağı hep en son
            Assert.NotEmpty(plan.Connections);
            var texts = plan.Steps.Concat(plan.Messages.Select(m => m.Text)).Concat(plan.Items.Select(i => i.Note ?? "")).Concat(plan.Connections.Select(c => c.Note ?? ""));
            Assert.All(texts, t => Assert.DoesNotContain("{", t, StringComparison.Ordinal));
        }
    }

    [Fact]
    public void Ms300_pot_recipe_matches_manual_values()
    {
        var plan = Plan("delta-ms300", "two-wire-pot");
        Assert.Equal(2, Value(plan, "00-20")); // analog
        Assert.Equal(1, Value(plan, "00-21")); // klemens
        Assert.Equal(1, Value(plan, "00-23")); // geri kapalı
        Assert.Equal(1, Value(plan, "02-00"));
        Assert.Equal(1, Value(plan, "06-13")); // standart motor
        Assert.Equal(340, plan.Items.Single(i => i.Code == "05-01").Raw);
        Assert.Equal(4000, plan.Items.Single(i => i.Code == "01-02").Raw);
        Assert.Equal(4, Value(plan, "05-04"));
    }

    [Fact]
    public void Same_recipe_uses_each_series_own_codes_and_values()
    {
        var plan = Plan("delta-vfd-e", "two-wire-pot", null, ("minHz", "10"), ("resetInput", "true"));
        Assert.Equal(1, Value(plan, "02.00")); // AVI: MS300'de 2, VFD-E'de 1
        Assert.Equal(1, Value(plan, "02.01"));
        Assert.Equal(0, Value(plan, "06.06")); // standart motor: MS300'de 1, VFD-E'de 0
        Assert.Equal(20, Value(plan, "01.08")); // 10 Hz / 50 Hz = %20
        Assert.Equal(5, Value(plan, "04.05"));
        Assert.Equal(34, plan.Items.Single(i => i.Code == "07.00").Raw);
    }

    [Theory]
    [InlineData("delta-ms300", "09-01", 192, "09-04", 14)]
    [InlineData("delta-vfd-el", "09.01", 2, "09.04", 4)]
    public void Modbus_format_is_translated_per_series(string drive, string baudCode, int baudRaw, string formatCode, int formatRaw)
    {
        var plan = Plan(drive, "modbus-control", null, ("baud", "19200"), ("format", "rtu-8E1"));
        Assert.Equal(baudRaw, plan.Items.Single(i => i.Code == baudCode).Raw);
        Assert.Equal(formatRaw, plan.Items.Single(i => i.Code == formatCode).Raw);
    }

    [Fact]
    public void Lost_communication_stops_the_motor_in_modbus_recipe()
    {
        foreach (var d in Catalog.Drives)
        {
            var plan = Plan(d.Id, "modbus-control");
            Assert.Equal("ramp", plan.Items.Where(i => i.Parameter.Role == "commFaultAction").Select(i => i.Parameter.OptionByValue(i.Value)!.Key).Single());
            Assert.True(plan.Items.Single(i => i.Parameter.Role == "commTimeout").Value > 0);
        }
    }

    [Fact]
    public void Multi_speed_ties_analog_input_to_common_so_unselected_speed_is_zero()
    {
        var plan = Plan("delta-me300", "multi-speed", null, ("step1", "12,5"));
        Assert.Contains(plan.Connections, c => c.From == "AVI" && c.To == "ACM");
        Assert.Equal(1250, plan.Items.Single(i => i.Code == "04-00").Raw);
    }

    [Fact]
    public void Invalid_input_gives_error_and_no_partial_list()
    {
        foreach (var bad in new[] { ("accel", "abc"), ("minHz", "55"), ("accel", "9999"), ("pot", "yok") })
        {
            var plan = Plan("delta-ms300", "two-wire-pot", null, bad);
            Assert.True(plan.HasErrors);
            Assert.Empty(plan.Items);
        }
        Assert.True(Plan("delta-ms300", "multi-speed", null, ("step2", "80")).HasErrors);
    }

    [Fact]
    public void Motor_check_catches_wrong_voltage_row()
    {
        var v230 = Drive("delta-ms300").VoltageClasses.Single(v => v.Id == "230");
        var v460 = Drive("delta-ms300").VoltageClasses.Single(v => v.Id == "460");
        Assert.Contains(Motor.Check(v230), m => m.Level == MessageLevel.Error);
        Assert.Empty(Motor.Check(v460));
        Assert.Contains((Motor with { Voltage = 230, Current = 5.9m }).Check(v460), m => m.Level == MessageLevel.Warning);
        Assert.Contains((Motor with { Current = 5.9m * 2 }).Check(v460), m => m.Level == MessageLevel.Warning);
    }

    [Theory]
    [InlineData(50, 2850, 2)]
    [InlineData(50, 1410, 4)]
    [InlineData(50, 940, 6)]
    [InlineData(50, 700, 8)]
    [InlineData(60, 1710, 4)]
    [InlineData(50, 1500, 4)]
    public void Pole_count_from_nameplate(int hz, int rpm, int poles) => Assert.Equal(poles, new MotorNameplate { Frequency = hz, Speed = rpm }.Poles);

    [Theory]
    [InlineData("2 + 3 * 4", 14)]
    [InlineData("(2+3)*4", 20)]
    [InlineData("a.b / 4 - 1", 1.5)]
    [InlineData("-2 * -3", 6)]
    public void Formula(string f, double expected) => Assert.Equal((decimal)expected, FormulaEvaluator.Evaluate(f, n => n == "a.b" ? 10m : null));

    [Theory]
    [InlineData("1/0")]
    [InlineData("yok")]
    [InlineData("(1")]
    [InlineData("1 2")]
    [InlineData("")]
    public void Bad_formula_is_rejected(string f) => Assert.Throws<FormatException>(() => FormulaEvaluator.Evaluate(f, _ => null));

    [Fact]
    public void Loader_rejects_unknown_missing_and_inconsistent_data()
    {
        const string ok = """
            {"schema":1,"id":"x","brand":"X","series":"1","description":"d","source":"s",
             "voltageClasses":[{"id":"230","name":"230","maxMotorVoltage":255}],
             "communication":{"factoryDefault":"9600","factorySlave":1,"connector":"RJ45"},
             "parameters":[{"code":"1","role":"a","name":"A","group":"info","address":"0x0001","min":0,"max":10,"default":5},
                           {"code":"2","role":"b","name":"B","group":"info","address":"0x0002","min":0,"max":10}],
             "terminals":[]}
            """;
        Assert.Equal(2, DriveCatalog.ParseProfile(ok).Parameters.Count);
        foreach (var (from, to) in new[]
        {
            ("\"brand\":\"X\",", ""), ("\"brand\"", "\"marka\""), ("0x0002", "0x0001"), ("0x0002", "2"),
            ("\"role\":\"b\"", "\"role\":\"a\""), ("\"default\":5", "\"default\":11"), ("\"schema\":1", "\"schema\":2"), ("\"group\":\"info\"", "\"group\":\"bilgi\""),
        })
        {
            Assert.Throws<FormatException>(() => DriveCatalog.ParseProfile(ok.Replace(from, to, StringComparison.Ordinal)));
        }
    }

    [Fact]
    public void Recipe_with_unknown_role_is_reported_as_unsupported()
    {
        var r = Recipe("two-wire-pot");
        var extra = r with { Assignments = [.. r.Assignments, new RecipeAssignment { Role = "pidMode", Set = "on" }] };
        Assert.Equal(["pidMode"], PlanBuilder.MissingRoles(Drive("delta-ms300"), extra));
    }
}
