using MyG.DriveAssistant.Core.Drives;
using MyG.DriveAssistant.Core.Link;
using MyG.DriveAssistant.Core.Modbus;
using MyG.DriveAssistant.ViewModels;

namespace MyG.DriveAssistant.Core.Tests;

public class DriveLinkTests
{
    private static readonly DriveCatalog Catalog = DriveCatalog.LoadEmbedded();
    private static readonly MotorNameplate Motor = new() { Power = 1.5m, Voltage = 400, Current = 3.4m, Frequency = 50, Speed = 1420 };
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static SetupPlan Plan(DriveProfile d, string recipe = "terminal-run-modbus-speed")
    {
        var r = Catalog.Recipes.Single(x => x.Id == recipe);
        return PlanBuilder.Build(d, d.VoltageClasses[^1], r, Motor, new Dictionary<string, string>(PlanBuilder.DefaultInputs(r, Motor)) { ["driveCurrent"] = "4.2" });
    }

    private static DriveProfile Drive(string id) => Catalog.Drives.Single(d => d.Id == id);

    public static TheoryData<string> Linkable() => [.. Catalog.Drives.Where(d => d.SupportsLink).Select(d => d.Id)];

    private static async Task<Dictionary<string, ushort>> ReadAll(IRegisterLink link, DriveProfile d) =>
        (await DriveTuner.BackupAsync(link, d, "test", true, null, Ct)).Entries.Where(e => e.Raw is not null).ToDictionary(e => e.Code, e => e.Raw!.Value);

    private static List<WriteStep> Steps(DriveComparison c) => [.. c.Changes.Where(x => x.State == ChangeState.Different).Select(x => new WriteStep(x.Item.Parameter, x.Item.Raw))];

    [Theory]
    [MemberData(nameof(Linkable))]
    public async Task Backup_compare_write_verify_on_every_linkable_drive(string id)
    {
        var d = Drive(id);
        var sim = new SimulatedDrive(d, 5);
        var plan = Plan(d);
        var before = DriveTuner.Compare(plan, await ReadAll(sim, d));
        Assert.False(before.Blocked, string.Join(" | ", before.Messages.Select(m => m.Text)));
        var results = new List<WriteOutcome>();
        await DriveTuner.WriteAsync(sim, d, Steps(before), results.Add, Ct);
        Assert.NotEmpty(results);
        Assert.All(results, r => Assert.Equal(WriteResult.Verified, r.Result));
        var after = DriveTuner.Compare(plan, await ReadAll(sim, d));
        Assert.DoesNotContain(after.Changes, c => c.State == ChangeState.Different);
    }

    /// <summary>Güvenlik ilkesi: hiçbir tarif, hiçbir seride start komutu register'ına ya da haberleşme ayarına yazmaz.</summary>
    [Theory]
    [MemberData(nameof(Linkable))]
    public async Task Never_writes_run_command_or_line_settings(string id)
    {
        var d = Drive(id);
        var commands = d.Registers.Select(r => Convert.ToUInt16(r.Address, 16)).ToHashSet();
        foreach (var r in Catalog.Recipes)
        {
            var sim = new SimulatedDrive(d, 5);
            await DriveTuner.WriteAsync(sim, d, Steps(DriveTuner.Compare(Plan(d, r.Id), await ReadAll(sim, d))), _ => { }, Ct);
            Assert.DoesNotContain(sim.Writes, w => commands.Contains(w.Address));
            var line = d.Parameters.Where(DriveTuner.IsPanelOnly).Where(p => p.RegisterAddress is not null).Select(p => (ushort)(p.RegisterAddress!.Value + (d.Id == "veichi-ac310" ? 0x1000 : 0)));
            Assert.Empty(sim.Writes.Select(w => w.Address).Intersect(line));
        }
    }

    [Fact]
    public async Task Turning_motor_stops_writing()
    {
        var d = Drive("delta-ms300");
        var sim = new SimulatedDrive(d, 5);
        var steps = Steps(DriveTuner.Compare(Plan(d), await ReadAll(sim, d)));
        var n = 0;
        await Assert.ThrowsAsync<DriveLineException>(() => DriveTuner.WriteAsync(sim, d, steps, _ => { if (++n == 2) sim.Registers[0x2103] = 1500; }, Ct));
        Assert.Equal(2, sim.Writes.Count);
    }

    [Fact]
    public async Task Rejected_parameter_keeps_command_source_untouched()
    {
        var d = Drive("delta-ms300");
        var sim = new SimulatedDrive(d, 5);
        sim.Rejects.Add(0x0501);
        var results = new List<WriteOutcome>();
        await DriveTuner.WriteAsync(sim, d, Steps(DriveTuner.Compare(Plan(d), await ReadAll(sim, d))), results.Add, Ct);
        Assert.Equal(WriteResult.Rejected, results.Single(r => r.Parameter.Code == "05-01").Result);
        Assert.Equal(WriteResult.Skipped, results.Single(r => r.Parameter.Code == "00-21").Result);
        Assert.DoesNotContain(sim.Writes, w => w.Address is 0x0014 or 0x0015);
    }

    [Fact]
    public async Task Abb_saves_and_veichi_writes_to_permanent_area()
    {
        var abb = new SimulatedDrive(Drive("abb-acs355"), 5);
        await DriveTuner.WriteAsync(abb, Drive("abb-acs355"), Steps(DriveTuner.Compare(Plan(Drive("abb-acs355")), await ReadAll(abb, Drive("abb-acs355")))), _ => { }, Ct);
        Assert.Equal((1606, 1), ((int, int))abb.Writes[^1]);
        var v = new SimulatedDrive(Drive("veichi-ac310"), 5);
        await DriveTuner.WriteAsync(v, Drive("veichi-ac310"), Steps(DriveTuner.Compare(Plan(Drive("veichi-ac310")), await ReadAll(v, Drive("veichi-ac310")))), _ => { }, Ct);
        Assert.All(v.Writes, w => Assert.Equal(0x1000, w.Address & 0xF000));
    }

    [Fact]
    public async Task Wrong_series_or_too_big_motor_blocks_writing()
    {
        var other = new SimulatedDrive(Drive("delta-vfd-e"), 5);
        Assert.True(DriveTuner.Compare(Plan(Drive("delta-ms300")), await ReadAll(other, Drive("delta-ms300"))).Blocked);
        var small = new SimulatedDrive(Drive("delta-ms300"), 2);
        Assert.True(DriveTuner.Compare(Plan(Drive("delta-ms300")), await ReadAll(small, Drive("delta-ms300"))).Blocked);
    }

    [Fact]
    public async Task Backup_file_round_trips()
    {
        var d = Drive("delta-me300");
        var b = await DriveTuner.BackupAsync(new SimulatedDrive(d, 5), d, "COM3", false, null, Ct);
        var again = DriveBackup.FromJson(b.ToJson());
        Assert.Equal(b.Entries, again.Entries);
        Assert.Contains("00-20;", b.ToCsv(), StringComparison.Ordinal);
    }

    /// <summary>Gerçek çerçevelerle: sahte slave yalnız 9600 7N2 ASCII, adres 1'de cevap verir (Delta fabrika ayarı).</summary>
    [Fact]
    public async Task Finder_finds_delta_factory_line_and_reads_over_ascii()
    {
        var d = Drive("delta-ms300");
        var sim = new SimulatedDrive(d, 5);
        var opened = new List<ScanCombo>();
        Task<DriveLine> Open(ScanCombo c)
        {
            opened.Add(c);
            var master = new ModbusMaster { Ascii = c.Protocol == ScanProtocol.Ascii };
            return Task.FromResult(new DriveLine(c, master, async wire =>
            {
                if (c.ToString() != "9600 7N2 Modbus ASCII" || ModbusAscii.TryDecode(wire, out var rtu) != AsciiDecodeStatus.Ok || rtu[0] != 1) return;
                var address = (ushort)(rtu[2] << 8 | rtu[3]);
                if (rtu[1] == 3)
                {
                    var v = await sim.ReadAsync(address, Ct);
                    master.Feed(ModbusAscii.Encode(Crc([1, 3, 2, (byte)(v >> 8), (byte)v])));
                }
                else
                {
                    await sim.WriteAsync(address, (ushort)(rtu[4] << 8 | rtu[5]), Ct);
                    master.Feed(wire);
                }
            }, () => ValueTask.CompletedTask));
        }

        var combos = DriveFinder.Combos(d, DriveFinder.Combo(9600, "8E1", ascii: false));
        var found = await DriveFinder.FindAsync(d, combos, DriveFinder.Slaves(d, 5), Open, null, Ct);
        Assert.NotNull(found);
        Assert.Equal((2, (byte)1), (opened.Count, found.Slave));
        var link = new ModbusRegisterLink(found.Line, found.Slave);
        await link.WriteAsync(0x010C, 1234, Ct);
        Assert.Equal(1234, await link.ReadAsync(0x010C, Ct));
    }

    /// <summary>Ayarlı sürücünün yedeği aynı seri ve güçteki yeni sürücüye yüklenince ikisi aynı olmalı (hat ayarı hariç).</summary>
    [Theory]
    [MemberData(nameof(Linkable))]
    public async Task Backup_clones_to_same_series_and_power(string id)
    {
        var d = Drive(id);
        var source = new SimulatedDrive(d, 5);
        await DriveTuner.WriteAsync(source, d, Steps(DriveTuner.Compare(Plan(d), await ReadAll(source, d))), _ => { }, Ct);
        var backup = await DriveTuner.BackupAsync(source, d, "COM3", false, null, Ct);
        var fresh = new SimulatedDrive(d, 5);
        var steps = DriveTuner.RestoreSteps(d, backup, await ReadAll(fresh, d), simulated: false);
        Assert.NotEmpty(steps);
        Assert.DoesNotContain(steps.SkipLast(1), s => s.Parameter.Role == "runSource"); // yazılacaksa en sonda
        Assert.DoesNotContain(steps, s => s.Parameter.Role == "reset" || DriveTuner.IsPanelOnly(s.Parameter));
        await DriveTuner.WriteAsync(fresh, d, steps, r => Assert.Equal(WriteResult.Verified, r.Result), Ct);
        Assert.Empty(DriveTuner.RestoreSteps(d, backup, await ReadAll(fresh, d), simulated: false));
    }

    [Fact]
    public async Task Backup_is_refused_for_other_series_power_or_simulation()
    {
        var d = Drive("delta-ms300");
        var backup = await DriveTuner.BackupAsync(new SimulatedDrive(d, 5), d, "COM3", false, null, Ct);
        var bigger = await ReadAll(new SimulatedDrive(d, 11), d);
        var same = await ReadAll(new SimulatedDrive(d, 5), d);
        Assert.Throws<FormatException>(() => DriveTuner.RestoreSteps(d, backup, bigger, false));
        Assert.Throws<FormatException>(() => DriveTuner.RestoreSteps(Drive("delta-me300"), backup, same, false));
        Assert.Throws<FormatException>(() => DriveTuner.RestoreSteps(d, backup with { Simulated = true }, same, false));
    }

    private static LineSetting Factory(DriveProfile d) => new(DriveFinder.ParseFactory(d.Communication.FactoryDefault) ?? DriveFinder.Combo(19200, "8E1", false), Math.Max((byte)1, d.Communication.FactorySlave));

    private static List<WriteStep> LineSteps(DriveProfile d, int baud, string format, int slave)
    {
        WriteStep Step(string role, decimal value) => new(d.ParameterByRole(role)!, d.ParameterByRole(role)!.ToRaw(value));
        decimal Option(string role, string key) => d.ParameterByRole(role)!.OptionByKey(key)!.Value;
        return [Step("commAddress", slave), Step("commBaud", Option("commBaud", baud.ToString(System.Globalization.CultureInfo.InvariantCulture))), Step("commFormat", Option("commFormat", format))];
    }

    public static TheoryData<string, bool> LinkableBothWays()
    {
        var data = new TheoryData<string, bool>();
        foreach (var d in Catalog.Drives.Where(d => d.SupportsLink))
        {
            data.Add(d.Id, false);
            data.Add(d.Id, true);
        }
        return data;
    }

    /// <summary>Hemen geçen ve enerji kesilince geçen sürücüde de yeni ayarla bağlanmalı.</summary>
    [Theory]
    [MemberData(nameof(LinkableBothWays))]
    public async Task Line_change_reconnects_with_new_setting(string id, bool afterPowerCycle)
    {
        var d = Drive(id);
        var sim = new SimulatedDrive(d, 5) { Line = Factory(d), AppliesAfterPowerCycle = afterPowerCycle };
        var asked = 0;
        var done = new List<string>();
        var changer = new LineChanger(d, s => Task.FromResult(sim.Connect(s))) { WaitDelay = TimeSpan.Zero, Settle = TimeSpan.Zero, WaitAttempts = 5 };
        var line = await changer.ChangeAsync(Factory(d), LineSteps(d, 38400, "rtu-8O1", 7), s =>
        {
            if (!s.Contains("enerjisini kes", StringComparison.Ordinal)) return;
            asked++;
            sim.PowerCycle();
        }, (p, _) => done.Add(p.Role), Ct);
        Assert.Equal(new LineSetting(DriveFinder.Combo(38400, "8O1", false), 7), line);
        Assert.Equal(sim.Line, line);
        Assert.Equal(["commFormat", "commBaud", "commAddress"], done);
        Assert.Equal(afterPowerCycle ? 1 : 0, asked);
        if (d.Brand == "ABB") Assert.Contains(sim.Writes, w => w.Address == 1606);
    }

    [Fact]
    public async Task Line_change_refuses_occupied_address_and_turning_motor()
    {
        var d = Drive("delta-ms300");
        var sim = new SimulatedDrive(d, 5) { Line = Factory(d) };
        var other = new SimulatedDrive(d, 5) { Line = Factory(d) with { Slave = 7 } };
        var busy = new LineChanger(d, s => Task.FromResult(s.Slave == 7 ? other.Connect(s) : sim.Connect(s)));
        await Assert.ThrowsAsync<DriveLineException>(() => busy.ChangeAsync(Factory(d), LineSteps(d, 9600, "rtu-8E1", 7), _ => { }, (_, _) => { }, Ct));
        Assert.Empty(sim.Writes);

        sim.Registers[0x2103] = 1000;
        var turning = new LineChanger(d, s => Task.FromResult(sim.Connect(s)));
        await Assert.ThrowsAsync<DriveLineException>(() => turning.ChangeAsync(Factory(d), LineSteps(d, 9600, "rtu-8E1", 3), _ => { }, (_, _) => { }, Ct));
        Assert.Empty(sim.Writes);
    }

    [Fact]
    public async Task Line_change_gives_up_with_instructions_when_drive_stays_silent()
    {
        var d = Drive("delta-ms300");
        var sim = new SimulatedDrive(d, 5) { Line = Factory(d), AppliesAfterPowerCycle = true };
        var changer = new LineChanger(d, s => Task.FromResult(sim.Connect(s))) { WaitDelay = TimeSpan.Zero, Settle = TimeSpan.Zero, WaitAttempts = 3 };
        var ex = await Assert.ThrowsAsync<DriveLineException>(() => changer.ChangeAsync(Factory(d), LineSteps(d, 9600, "rtu-8E1", 1), _ => { }, (_, _) => { }, Ct));
        Assert.Contains("Bul ve bağlan", ex.Message, StringComparison.Ordinal);
    }

    private static byte[] Crc(byte[] body)
    {
        var crc = Checksums.Crc16Modbus(body);
        return [.. body, (byte)crc, (byte)(crc >> 8)];
    }

    private sealed class Host : IDriveLinkHost
    {
        public List<DriveBackup> Backups { get; } = [];
        public bool Answer { get; set; } = true;
        public Task<IReadOnlyList<PortChoice>> GetPortsAsync() => Task.FromResult<IReadOnlyList<PortChoice>>([]);
        public Task<DriveLine> OpenAsync(string port, ScanCombo combo, Action<string> lost) => throw new IOException("port yok");
        public string SaveBackup(DriveBackup backup) { Backups.Add(backup); return "yedek.csv"; }
        public string? BackupJson { get; set; }
        public TaskCompletionSource<string?>? PendingBackup { get; set; }
        public TaskCompletionSource<bool>? PendingAnswer { get; set; }
        public int Asked { get; private set; }
        public Task<string?> OpenBackupAsync() => PendingBackup?.Task ?? Task.FromResult(BackupJson);
        public Task<bool> ConfirmAsync(string title, string text)
        {
            Asked++;
            return PendingAnswer?.Task ?? Task.FromResult(Answer);
        }
        public void Log(string text, bool error) { }
    }

    [Fact]
    public async Task View_model_requires_backup_and_safety_check_then_writes_and_undoes()
    {
        var w = new WizardViewModel(Catalog);
        w.SelectedDrive = w.Drives.Single(d => d.Id == "delta-ms300");
        w.SelectedSupply = w.Supplies[^1];
        w.SelectedRecipe = w.Recipes[0];
        (w.MotorPower, w.MotorVoltage, w.MotorCurrent, w.MotorSpeed) = ("1.5", "400", "3.4", "1420");
        var host = new Host();
        var link = new DriveLinkViewModel(w, host) { SelectedPort = PortChoice.Simulation };

        await link.ConnectCommand.ExecuteAsync(null);
        Assert.True(link.IsConnected);
        link.IsSafe = true;
        Assert.False(link.WriteCommand.CanExecute(null)); // yedek alınmadan yazılamaz
        await link.CompareCommand.ExecuteAsync(null);
        Assert.Single(host.Backups);
        Assert.True(link.WriteCommand.CanExecute(null));

        host.Answer = false;
        await link.WriteCommand.ExecuteAsync(null);
        Assert.Contains(w.Rows, r => r.LinkState == "yazılacak"); // onay verilmedi

        host.Answer = true;
        await link.WriteCommand.ExecuteAsync(null);
        Assert.DoesNotContain(w.Rows, r => r.LinkState == "yazılacak");
        Assert.False(link.IsSafe); // her yazmada yeniden istenir
        Assert.Empty(w.VerifiedCodes); // simülasyon rapora "doğrulandı" diye geçmez
        Assert.True(link.HasLineChange);
        link.IsSafe = true;
        await link.ChangeLineCommand.ExecuteAsync(null);
        Assert.True(link.IsConnected, link.Status);
        Assert.Contains("9600 8E1 Modbus RTU, adres 1", link.Status, StringComparison.Ordinal);
        Assert.False(link.HasLineChange);
        Assert.False(link.IsSafe);

        link.IsSafe = true;
        await link.UndoCommand.ExecuteAsync(null);
        Assert.Equal("0", w.Rows.Single(r => r.Item.Code == "00-21").CurrentText);
        // Yedekten yükleme: değiştir, sonra ilk yedeğe dön
        link.IsSafe = true;
        await link.WriteCommand.ExecuteAsync(null);
        host.BackupJson = host.Backups[0].ToJson();
        link.IsSafe = true;
        await link.RestoreCommand.ExecuteAsync(null);
        Assert.Equal("0", w.Rows.Single(r => r.Item.Code == "00-21").CurrentText);
        host.BackupJson = "bozuk";
        link.IsSafe = true;
        await link.RestoreCommand.ExecuteAsync(null);
        Assert.Contains("okunamadı", link.Status, StringComparison.Ordinal);
        w.SelectedDrive = w.Drives.Single(d => d.Id == "delta-me300");
        Assert.False(link.IsConnected);
    }

    [Fact]
    public async Task View_model_writes_nothing_when_cancelled_or_disconnected_while_waiting()
    {
        var w = new WizardViewModel(Catalog);
        w.SelectedDrive = w.Drives.Single(d => d.Id == "delta-ms300");
        w.SelectedSupply = w.Supplies[^1];
        w.SelectedRecipe = w.Recipes[0];
        (w.MotorPower, w.MotorVoltage, w.MotorCurrent, w.MotorSpeed) = ("1.5", "400", "3.4", "1420");
        var host = new Host();
        var link = new DriveLinkViewModel(w, host) { SelectedPort = PortChoice.Simulation };
        await link.ConnectCommand.ExecuteAsync(null);
        await link.CompareCommand.ExecuteAsync(null);

        // İptal: bağlantı açık kalır, sürücü yeniden okununca farklar aynen durur
        link.IsSafe = true;
        host.PendingAnswer = new();
        var write = link.WriteCommand.ExecuteAsync(null);
        link.CancelCommand.Execute(null);
        host.PendingAnswer.SetResult(true);
        await write;
        await link.CompareCommand.ExecuteAsync(null);
        Assert.Contains(w.Rows, r => r.LinkState == "yazılacak");
        Assert.False(link.UndoCommand.CanExecute(null));

        // Kopma: onay sonradan gelse de yazma denenmez
        link.IsSafe = true;
        host.PendingAnswer = new();
        write = link.WriteCommand.ExecuteAsync(null);
        await link.DisconnectCommand.ExecuteAsync(null);
        host.PendingAnswer.SetResult(true);
        await write;
        Assert.Equal("Bağlantı kesildi.", link.Status);

        // Dosya seçilirken kopma: onay bile sorulmaz
        await link.ConnectCommand.ExecuteAsync(null);
        await link.CompareCommand.ExecuteAsync(null);
        link.IsSafe = true;
        host.PendingAnswer = null;
        host.PendingBackup = new();
        var asked = host.Asked;
        var restore = link.RestoreCommand.ExecuteAsync(null);
        await link.DisconnectCommand.ExecuteAsync(null);
        host.PendingBackup.SetResult(host.Backups[0].ToJson());
        await restore;
        Assert.Equal(asked, host.Asked);
        Assert.Equal("Bağlantı kesildi.", link.Status);
    }
}
