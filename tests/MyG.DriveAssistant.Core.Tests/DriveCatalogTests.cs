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
        // Yalnız 230 V üretilen seride (M100) motor üçgen bağlanır
        var m = motor ?? (Drive(drive).VoltageClasses.Any(v => v.Id == "460") ? Motor : Motor with { Voltage = 230 });
        var inputs = PlanBuilder.DefaultInputs(Recipe(recipe), m);
        var d = Drive(drive);
        foreach (var i in Recipe(recipe).Inputs.Where(i => i.Kind == InputKind.Choice))
        {
            var options = PlanBuilder.SupportedOptions(d, Recipe(recipe), i);
            if (options.All(o => o.Key != inputs[i.Key])) inputs[i.Key] = options[0].Key;
        }
        inputs["driveCurrent"] = "4.2";
        foreach (var (k, v) in changes) inputs[k] = v;
        return PlanBuilder.Build(d, d.VoltageClasses[^1], Recipe(recipe), m, inputs);
    }

    private static decimal Value(SetupPlan plan, string code) => plan.Items.Single(i => i.Code == code).Value;

    [Fact]
    public void Embedded_data_loads_with_expected_drives_and_recipes()
    {
        Assert.Equal(["abb-acs310", "abb-acs355", "danfoss-fc51", "delta-c200", "delta-c2000", "delta-c2000-plus", "delta-cfp2000", "delta-ch2000", "delta-cp2000", "delta-ct2000", "delta-me300", "delta-mh300", "delta-ms300", "delta-vfd-b", "delta-vfd-e", "delta-vfd-el", "delta-vfd-el-w", "delta-vfd-f", "delta-vfd-l", "delta-vfd-m", "delta-vfd-s", "delta-vfd-ve", "fuji-frenic-mini-c2", "invt-gd20", "invt-gd200a", "ls-g100", "ls-ig5a", "ls-m100", "ls-s100", "mitsubishi-fr-d700", "mitsubishi-fr-e700", "schneider-atv12", "schneider-atv320", "siemens-g120-cu240e2", "siemens-g120c", "siemens-v20", "veichi-ac310", "yaskawa-ga500", "yaskawa-v1000"], Catalog.Drives.Select(d => d.Id).Order(StringComparer.Ordinal));
        Assert.Equal(["terminal-run-modbus-speed", "two-wire-pot", "multi-speed", "modbus-control"], Catalog.Recipes.Select(r => r.Id));
    }

    [Fact]
    public void Live_registers_are_listed_first_with_speed_hint_only_without_speed_register()
    {
        var ms300 = Plan("delta-ms300", "modbus-control");
        Assert.Equal([RegisterKind.OutputFrequency, RegisterKind.OutputCurrent, RegisterKind.MotorSpeed], ms300.LiveRegisters.Select(r => r.Kind!.Value));
        Assert.Null(ms300.SpeedHint);
        Assert.DoesNotContain(ms300.OtherRegisters, r => r.Kind is not null);
        Assert.Equal("2104H · 8452", ms300.LiveRegisters[1].AddressText);

        var vfde = Plan("delta-vfd-e", "modbus-control", Motor with { Speed = 1410 });
        Assert.Equal([RegisterKind.OutputFrequency, RegisterKind.OutputCurrent], vfde.LiveRegisters.Select(r => r.Kind!.Value));
        Assert.Equal("Devir register'ı yok. Yaklaşık devir = çıkış frekansı (Hz) × 28,2 (motor etiketi 1410 d/dk, 50 Hz)", vfde.SpeedHint);

        var hidden = Plan("delta-vfd-e", "two-wire-pot");
        Assert.Empty(hidden.LiveRegisters);
        Assert.Empty(hidden.OtherRegisters);
        Assert.Null(hidden.SpeedHint);
    }

    [Fact]
    public void Every_drive_has_live_output_registers()
    {
        foreach (var d in Catalog.Drives)
        {
            Assert.Contains(d.Registers, r => r.Kind == RegisterKind.OutputFrequency);
            Assert.Contains(d.Registers, r => r.Kind == RegisterKind.OutputCurrent);
        }
    }

    [Theory]
    [InlineData("delta-ms300", "0x2103", "0x2104", "0x210C")]
    [InlineData("siemens-v20", "0x0155", "0x0158", "0x0154")]
    public void Live_register_addresses_match_manual(string drive, string frequency, string current, string speed)
    {
        string At(RegisterKind kind) => Drive(drive).Registers.Single(r => r.Kind == kind).Address;
        Assert.Equal([frequency, current, speed], [At(RegisterKind.OutputFrequency), At(RegisterKind.OutputCurrent), At(RegisterKind.MotorSpeed)]);
    }

    [Fact]
    public void Delta_addresses_follow_parameter_code()
    {
        foreach (var p in Catalog.Drives.Where(d => d.Brand == "Delta").SelectMany(d => d.Parameters).Where(p => p.Address is not null))
        {
            var parts = p.Code.Split('-', '.');
            Assert.Equal<int?>((int.Parse(parts[0], CultureInfo.InvariantCulture) << 8) | int.Parse(parts[1], CultureInfo.InvariantCulture), p.RegisterAddress);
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
            string[] values = i.Kind == InputKind.Bool ? ["true", "false"] : [.. PlanBuilder.SupportedOptions(Drive(drive), Recipe(recipe), i).Select(o => o.Key)];
            variants = [.. variants.SelectMany(v => values.Select(x => v.Append((i.Key, x)).ToArray()))];
        }
        foreach (var v in variants)
        {
            var plan = Plan(drive, recipe, null, v);
            Assert.False(plan.HasErrors, string.Join(" | ", plan.Messages.Select(m => m.Text)));
            Assert.Equal(plan.Items.Count, plan.Items.Select(i => i.Code).Distinct().Count());
            Assert.All(plan.Items, i => Assert.Null(i.Parameter.Check(i.Value)));
            // Komut kaynağı hep en sonda; başka ayarları sıfırladığı seride (V20) ise en başta
            var run = plan.Items.Single(i => i.Parameter.Role == "runSource");
            Assert.True(run.Parameter.EnterFirst ? plan.Items.TakeWhile(i => i.Parameter.EnterFirst).Contains(run) : plan.Items[^1] == run);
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
            Assert.True(plan.Items.Single(i => i.Parameter.Role is "commTimeout" or "commTimeoutMs").Value > 0);
            if (d.ParameterByRole("commFaultAction") is null) continue; // V20 zaman aşımında zaten arızaya geçer
            Assert.Contains(plan.Items.Where(i => i.Parameter.Role == "commFaultAction").Select(i => i.Parameter.OptionByValue(i.Value)!.Key).Single(), new[] { "ramp", "coast", "trip" });
        }
    }

    [Fact]
    public void Multi_speed_ties_analog_input_to_common_so_unselected_speed_is_zero()
    {
        var plan = Plan("delta-me300", "multi-speed", null, ("step1", "12,5"));
        Assert.Contains(plan.Connections, c => c.From == "AVI" && c.To == "ACM");
        Assert.Equal(1250, plan.Items.Single(i => i.Code == "04-00").Raw);
    }

    /// <summary>Fabrikada hıza eklenen ya da kapalı gelen ayarlar listede olmalı.</summary>
    [Fact]
    public void Factory_traps_of_new_series_are_covered()
    {
        var fc51 = Plan("danfoss-fc51", "terminal-run-modbus-speed");
        Assert.Equal((11m, 0m, 0m, 2m, 9m, 0m), (Value(fc51, "3-15"), Value(fc51, "3-16"), Value(fc51, "3-17"), Value(fc51, "8-30"), Value(fc51, "5-40"), Value(fc51, "8-01")));
        Assert.Equal(1m, Value(Plan("ls-g100", "two-wire-pot"), "bA-10"));
        var fuji = Plan("fuji-frenic-mini-c2", "terminal-run-modbus-speed");
        Assert.Equal((1m, 1m, 0m, 3m, 0m, 3.4m), (Value(fuji, "H30"), Value(fuji, "F02"), Value(fuji, "y10"), Value(fuji, "y08"), Value(fuji, "y02"), Value(fuji, "F11")));
        Assert.Equal(3m, Value(Plan("fuji-frenic-mini-c2", "modbus-control"), "H30"));
        Assert.DoesNotContain(Plan("fuji-frenic-mini-c2", "two-wire-pot").Items, i => i.Code == "H30");
    }

    /// <summary>ABB'de 40005 kullanıcı ayarına (5310) bağlıdır: 0 iken motor dönse de "duruyor" okunur. Denetim parametre 0103'ü okumalı.</summary>
    [Fact]
    public void Abb_stopped_check_does_not_depend_on_mapping()
    {
        Assert.Equal("0x0066", Drive("abb-acs355").Communication.StoppedCheckAddress);
        Assert.False(Drive("abb-acs310").SupportsLink);
        Assert.Contains(Plan("yaskawa-ga500", "terminal-run-modbus-speed").Connections, c => c is { From: "SC", To: "SP (+24 V)", Kind: ConnectionKind.Bridge });
        Assert.Equal((3m, 6m), (Value(Plan("ls-s100", "terminal-run-modbus-speed"), "In-67"), Value(Plan("ls-s100", "terminal-run-modbus-speed"), "Frq")));
    }

    /// <summary>Kılavuz adresleri: AC310 F16.01 = 0x5001 (F00.01'in 0x1001 kalıcı adresiyle karışmamalı), F14.44 = 0x0E2C, C02.14 = 0x230E; G100 OU-05 = 0x1605; S100 OU-05 = 0x1605, Cn-12/13/15/16 adresi boş; M100 registers 0x0006 "rw". Kılavuzların hiçbirinde bir adres iki parametrede yok.</summary>
    [Fact]
    public void Manual_addresses_match_and_are_unique()
    {
        var manuals = ManualCatalog.LoadEmbedded(Catalog);
        var ac310 = manuals.For(Drive("veichi-ac310")).Manual;
        var g100 = manuals.For(Drive("ls-g100")).Manual;
        var s100 = manuals.For(Drive("ls-s100")).Manual;
        var m100 = manuals.For(Drive("ls-m100")).Manual;
        static IEnumerable<ManualParameter> Params(DriveManual m) => m.Groups.SelectMany(g => g.Parameters);
        static string? Addr(DriveManual m, string code) => Params(m).Single(p => p.Code == code).Address;
        Assert.Equal(("0x5001", "0x0E2C", "0x230E"), (Addr(ac310, "F16.01"), Addr(ac310, "F14.44"), Addr(ac310, "C02.14")));
        Assert.Equal("0x1605", Addr(g100, "OU-05"));
        Assert.Equal("0x1605", Addr(s100, "OU-05"));
        Assert.All(new[] { "Cn-12", "Cn-13", "Cn-15", "Cn-16" }, code => Assert.Null(Addr(s100, code)));
        Assert.Contains(m100.Registers, r => r.Address == "0x0006" && r.Access == RegisterAccess.Rw);
        foreach (var m in new[] { ac310, g100, s100, m100 })
        {
            var addresses = Params(m).Where(p => p.Address is not null).Select(p => p.Address!.ToUpperInvariant()).ToList();
            Assert.Equal(addresses.Count, addresses.Distinct().Count());
        }
    }

    /// <summary>Schneider: SIM kalırsa Fr1 = Mdb start'ı da Modbus'a alır; start klemenste kalmalıysa SEP + tEr şart (ATV12 kılavuzu, uygulama notu).</summary>
    [Theory]
    [InlineData("schneider-atv320", "LI3")]
    [InlineData("schneider-atv12", "L3H")]
    public void Schneider_shows_panel_mnemonics(string id, string li3)
    {
        string Text(string recipe, string code) => Plan(id, recipe).Items.Single(i => i.Code == code).ValueText;
        Assert.Equal(("SEP", "Mdb", "tEr", li3, "FLt", "9.6", "8E1", "YES"), (Text("terminal-run-modbus-speed", "CHCF"), Text("terminal-run-modbus-speed", "Fr1"), Text("terminal-run-modbus-speed", "Cd1"),
            Text("terminal-run-modbus-speed", "rSF"), Text("terminal-run-modbus-speed", "r1"), Text("terminal-run-modbus-speed", "tbr"), Text("terminal-run-modbus-speed", "tFO"), Text("terminal-run-modbus-speed", "SLL")));
        Assert.Equal(("Mdb", "Mdb"), (Text("modbus-control", "Fr1"), Text("modbus-control", "Cd1")));
        var multi = Plan(id, "multi-speed").Items.Select(i => i.Code).ToList();
        Assert.True(multi.IndexOf("PS2") < multi.IndexOf("PS4"));
        Assert.Contains("SP4", multi);
        Assert.True(multi.IndexOf("CHCF") < multi.IndexOf("Cd1"));
    }

    /// <summary>G120 hızı d/dk ister; 4 kutup 50 Hz = 1500. Start klemenste kalırken hız Modbus'tan gelmeli.</summary>
    [Theory]
    [InlineData("siemens-g120-cu240e2")]
    [InlineData("siemens-g120c")]
    public void G120_uses_rpm_and_signal_names(string id)
    {
        var multi = Plan(id, "multi-speed", null, ("step1", "15"), ("step2", "30"));
        Assert.Equal((1500m, 1500m, 450m, 900m, 2m), (Value(multi, "p1082"), Value(multi, "p2000"), Value(multi, "p1001"), Value(multi, "p1002"), Value(multi, "p1016")));
        var plan = Plan(id, "terminal-run-modbus-speed");
        string Text(string code) => plan.Items.Single(i => i.Code == code).ValueText;
        Assert.Equal(("r3333.0", "r2050[1]", "r3333.1", "r722.1", "r722.2", "r52.3", "3000 ms"), (Text("p0840[0]"), Text("p1070[0]"), Text("p1113[0]"), Text("p3331[0]"), Text("p2103[0]"), Text("p0730"), Text("p2040")));
        Assert.Equal("p0015", plan.Items[0].Code);
        Assert.Equal("r2090.0", Plan(id, "modbus-control").Items[^1].ValueText);
        Assert.Contains(plan.Connections, c => c is { From: "28 (GND)", Kind: ConnectionKind.Bridge });
        // Hızın kabulü için 40100'e 047EH yazılmalı; register listesinden düşmemeli
        Assert.Contains(plan.Registers, r => r.Address == "0x0063");
    }

    /// <summary>Eski Delta serileri motor akımını yüzde ister; sürücü akımı girilmeden liste verilmemeli.</summary>
    [Theory]
    [InlineData("delta-vfd-b", "07-00")]
    [InlineData("delta-vfd-f", "07-02")]
    [InlineData("delta-vfd-s", "7-00")]
    [InlineData("delta-vfd-l", "7-00")]
    public void Percent_motor_current_needs_drive_rating(string id, string code)
    {
        Assert.Equal(81m, Value(Plan(id, "two-wire-pot"), code));
        Assert.True(Plan(id, "two-wire-pot", null, ("driveCurrent", "0")).HasErrors);
        Assert.False(Plan("delta-ms300", "two-wire-pot", null, ("driveCurrent", "0")).HasErrors);
    }

    /// <summary>VFD-L rölesi NO: "sağlamken 1" yazan adım PLC programını ters kurdurur.</summary>
    [Fact]
    public void Fault_logic_text_follows_the_contact_type()
    {
        Assert.Contains(Plan("delta-vfd-l", "terminal-run-modbus-speed").Steps, s => s.Contains("arızada 1 olur", StringComparison.Ordinal));
        Assert.Contains(Plan("delta-vfd-b", "terminal-run-modbus-speed").Steps, s => s.Contains("sağlamken 1 olmalı", StringComparison.Ordinal));
    }

    private static ushort Raw(SetupPlan plan, string code) => plan.Items.Single(i => i.Code == code).Raw;

    [Fact]
    public void Invt_uses_percent_speeds_and_own_input_codes()
    {
        var plan = Plan("invt-gd20", "multi-speed", null, ("step1", "15"), ("reverse", "true"));
        Assert.Equal(300, Raw(plan, "P10.04")); // 15 / 50 Hz = %30.0
        Assert.Equal(1, Raw(plan, "P05.01"));
        Assert.Equal(2, Raw(plan, "P05.02"));
        Assert.Equal(16, Raw(plan, "P05.03"));
        Assert.Equal<int?>(0x0505 - 1, plan.Items.Single(i => i.Code == "P05.04").Parameter.RegisterAddress);
        Assert.Equal(1, Raw(Plan("invt-gd20", "modbus-control"), "P14.02")); // 8E1
    }

    [Fact]
    public void Abb_selects_speeds_with_one_parameter_and_resets_from_di3()
    {
        var multi = Plan("abb-acs355", "multi-speed");
        Assert.Equal(9, Raw(multi, "1201"));
        Assert.Equal(9, Raw(multi, "1001"));
        Assert.Equal<int?>(1102, multi.Items.Single(i => i.Code == "1103").Parameter.RegisterAddress); // 41103 → 1102
        var pot = Plan("abb-acs355", "two-wire-pot", null, ("resetInput", "true"));
        Assert.Equal(0, Raw(pot, "1201"));
        Assert.Equal(3, Raw(pot, "1604"));
        Assert.Equal(500, Raw(pot, "1105"));
        Assert.Equal("9902", pot.Items[0].Code);
        Assert.Equal(1, Raw(Plan("abb-acs355", "modbus-control"), "3018"));
    }

    [Fact]
    public void V20_enters_command_source_before_inputs_and_splits_format()
    {
        var plan = Plan("siemens-v20", "multi-speed", null, ("reverse", "true"));
        var codes = plan.Items.Select(i => i.Code).ToList();
        Assert.True(codes.IndexOf("P0700") < codes.IndexOf("P0701"));
        Assert.Equal(23, Value(plan, "P1000"));
        Assert.Equal(722.2m, Value(plan, "P1020"));
        Assert.Equal(2, Value(plan, "P0702"));
        Assert.All(plan.Items, i => Assert.Equal("—", i.AddressText));
        Assert.Contains(plan.Steps, s => s.Contains("P0010", StringComparison.Ordinal));
        var bus = Plan("siemens-v20", "modbus-control", null, ("format", "rtu-8N2"));
        Assert.Equal(0, Value(bus, "P2034"));
        Assert.Equal(2, Value(bus, "P2035"));
        Assert.Equal(3000, Value(bus, "P2014"));
    }

    [Fact]
    public void Mitsubishi_uses_operation_mode_and_hides_8N1()
    {
        var plan = Plan("mitsubishi-fr-d700", "multi-speed");
        Assert.Equal(2, Value(plan, "Pr.79"));
        Assert.Equal("Pr.79", plan.Items[^1].Code);
        Assert.Equal(["Pr.6", "Pr.5", "Pr.24"], plan.Items.Where(i => i.Parameter.Role.StartsWith("step", StringComparison.Ordinal)).Select(i => i.Code));
        Assert.Equal<int?>(1078, plan.Items[^1].Parameter.RegisterAddress);
        Assert.Contains(Plan("mitsubishi-fr-d700", "two-wire-pot").Connections, c => c.Via.Contains("1 kΩ", StringComparison.Ordinal));
        var r = Recipe("modbus-control");
        var formats = PlanBuilder.SupportedOptions(Drive("mitsubishi-fr-d700"), r, r.Inputs.Single(i => i.Key == "format"));
        Assert.DoesNotContain(formats, o => o.Key == "rtu-8N1");
    }

    [Fact]
    public void C2000_run_inputs_are_separate_terminals()
    {
        var plan = Plan("delta-c2000", "multi-speed");
        Assert.Equal(1, Value(plan, "02-01"));
        Assert.Contains(plan.Connections, c => c.From == "FWD" && c.To == "DCM");
        Assert.Contains(plan.Connections, c => c.From == "MI1");
        Assert.Equal(0, Value(plan, "02-00"));
    }

    /// <summary>En sık kullanım: ileri/geri/reset klemensten, frekans Modbus'tan, arıza röleden.</summary>
    [Theory]
    [InlineData("delta-ms300", "00-21=1 00-20=1 02-00=1 02-03=5 02-13=11 09-02=1", "RB")]
    [InlineData("delta-me300", "00-21=1 00-20=1 02-00=1 02-03=5 02-13=11 09-02=1", "RB")]
    [InlineData("delta-c200", "00-21=1 00-20=1 02-00=0 02-01=5 02-13=11 09-02=1", "RB1")]
    [InlineData("delta-c2000", "00-21=1 00-20=1 02-00=0 02-01=5 02-13=11 09-02=1", "RB1")]
    [InlineData("delta-vfd-e", "02.01=1 02.00=3 04.04=0 04.05=5 03.00=8 09.02=1", "RB")]
    [InlineData("delta-vfd-el", "02.01=1 02.00=3 04.04=0 04.05=5 03.00=8 09.02=1", "RB")]
    [InlineData("invt-gd20", "P00.01=1 P00.06=8 P05.01=1 P05.02=2 P05.03=7 P06.03=5 P14.05=0", "RO1B")]
    [InlineData("abb-acs355", "1001=9 1103=8 1604=3 1401=3 3018=1 9802=1", "19 (RONO)")]
    [InlineData("siemens-v20", "P0700=2 P1000=5 P0701=1 P0702=2 P0703=9 P0732=52.3 P2023=2", "18 (DO2 NO)")]
    [InlineData("mitsubishi-fr-d700", "Pr.79=0 Pr.340=1 Pr.338=1 Pr.339=0 Pr.178=60 Pr.179=61 Pr.180=62 Pr.192=99 Pr.502=1", "B")]
    [InlineData("mitsubishi-fr-e700", "Pr.79=0 Pr.340=1 Pr.338=1 Pr.178=60 Pr.179=61 Pr.184=62 Pr.192=99", "B")]
    [InlineData("delta-mh300", "00-21=1 00-20=1 02-00=1 02-03=5 02-13=11", "RB")]
    [InlineData("delta-cp2000", "00-21=1 00-20=1 02-00=0 02-01=5 02-13=11", "RB1")]
    [InlineData("veichi-ac310", "F01.01=1 F01.02=6 F05.00=1 F05.01=2 F05.02=8 F06.22=4 F12.07=1", "TB")]
    [InlineData("yaskawa-v1000", "b1-02=1 b1-01=2 H1-01=64 H1-02=65 H1-04=20 H2-01=14 H5-04=0", "MB")]
    [InlineData("ls-ig5a", "drv=1 Frq=7 I17=0 I18=1 I20=3 I55=17 I62=2", "3B (30B)")]
    public void Terminal_run_with_modbus_speed(string drive, string expected, string faultContact)
    {
        var plan = Plan(drive, "terminal-run-modbus-speed");
        var actual = plan.Items.ToDictionary(i => i.Code, i => i.Value);
        foreach (var pair in expected.Split(' ').Select(x => x.Split('=')))
        {
            Assert.Equal((pair[0], decimal.Parse(pair[1], CultureInfo.InvariantCulture)), (pair[0], actual[pair[0]]));
        }
        Assert.Contains(plan.Connections, c => c.From == faultContact && c.To is null);
        Assert.DoesNotContain(plan.Registers, r => r.RunCommand);
        Assert.NotEmpty(plan.Registers);
    }

    [Fact]
    public void Communication_watch_can_be_switched_off()
    {
        foreach (var d in Catalog.Drives)
        {
            var plan = Plan(d.Id, "terminal-run-modbus-speed", null, ("watch", "false"), ("timeout", "bos"));
            Assert.False(plan.HasErrors);
            var p = plan.Items.Single(i => i.Parameter.Role is "commTimeout" or "commTimeoutMs");
            Assert.Equal("off", p.Parameter.OptionByValue(p.Value)!.Key);
            Assert.Contains(plan.Messages, m => m.Text.Contains("denetimi kapalı", StringComparison.Ordinal));
        }
        var special = Plan("mitsubishi-fr-d700", "modbus-control", null, ("watch", "false")).Items.Single(i => i.Code == "Pr.122");
        Assert.Equal(9999, special.Value);
        Assert.Equal(65535, special.Raw);
        Assert.Equal(9999, special.Parameter.FromRaw(65535));
    }

    [Fact]
    public void Hex_values_are_shown_as_on_the_keypad()
    {
        var plan = Plan("yaskawa-v1000", "terminal-run-modbus-speed", null, ("slave", "10"));
        string Text(string code) => plan.Items.Single(i => i.Code == code).ValueText;
        Assert.Equal(("40", "41", "14", "E", "A"), (Text("H1-01"), Text("H1-02"), Text("H1-04"), Text("H2-01"), Text("H5-01")));
        Assert.Contains(plan.Connections, c => c.From == "S4" && c.To == "SC");
        Assert.Equal("10", Plan("veichi-ac310", "two-wire-pot").Items.Single(i => i.Code == "F07.05").ValueText);
        Assert.Contains(Plan("mitsubishi-fr-e700", "terminal-run-modbus-speed").Connections, c => c.From == "RES");
    }

    /// <summary>Yaskawa aynı görevi iki girişte görürse oPE verir; plan içinde de aynı giriş görevi iki kez olmamalı.</summary>
    [Theory]
    [MemberData(nameof(Combinations))]
    public void No_input_function_is_assigned_twice(string drive, string recipe)
    {
        var used = Plan(drive, recipe, null, ("reverse", "true")).Items
            .Where(i => i.Parameter.Role is "di1" or "di2" or "di3" or "di4" or "resetInput")
            .Select(i => i.Parameter.OptionByValue(i.Value)!.Key).Where(k => k != "none").ToList();
        Assert.Equal(used.Distinct(), used);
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
            {"schema":1,"id":"x","brand":"X","series":"1","description":"d","source":"s","factoryReset":"r","potValue":"p","faultContactNote":"n",
             "voltageClasses":[{"id":"230","name":"230","maxMotorVoltage":255}],
             "communication":{"factoryDefault":"9600","factorySlave":1,"connector":"RJ45","outputFrequencyRegister":"1","frequencyCommand":"f"},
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
