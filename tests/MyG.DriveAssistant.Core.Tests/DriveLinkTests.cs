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
        return PlanBuilder.Build(d, d.VoltageClasses[^1], r, Motor, PlanBuilder.DefaultInputs(r, Motor));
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
        public bool Confirm(string title, string text) => Answer;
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
        Assert.Contains("09-04", link.PanelText, StringComparison.Ordinal);

        link.IsSafe = true;
        await link.UndoCommand.ExecuteAsync(null);
        Assert.Equal("0", w.Rows.Single(r => r.Item.Code == "00-21").CurrentText);
        w.SelectedDrive = w.Drives.Single(d => d.Id == "delta-me300");
        Assert.False(link.IsConnected);
    }
}
