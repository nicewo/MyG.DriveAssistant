using MyG.DriveAssistant.Core.Drives;
using MyG.DriveAssistant.ViewModels;

namespace MyG.DriveAssistant.Core.Tests;

public class WizardViewModelTests
{
    private static WizardViewModel Filled(string drive = "delta-ms300", string recipe = "two-wire-pot")
    {
        var w = new WizardViewModel(DriveCatalog.LoadEmbedded());
        w.SelectedDrive = w.Drives.Single(d => d.Id == drive);
        w.SelectedSupply = w.Supplies[^1];
        w.SelectedRecipe = w.Recipes.Single(r => r.Id == recipe);
        w.MotorPower = "1,5";
        w.MotorVoltage = w.SelectedSupply.Id == "460" ? "400" : "230";
        w.MotorCurrent = "3,4";
        w.MotorSpeed = "1420";
        w.Inputs.Single(i => i.Key == "driveCurrent").Value = "4,2";
        return w;
    }

    [Fact]
    public void Starts_empty_and_says_what_is_missing()
    {
        var w = new WizardViewModel(DriveCatalog.LoadEmbedded());
        Assert.False(w.IsReady);
        Assert.Equal(2, w.Problems.Count);
        Assert.Empty(w.Rows);
    }

    [Theory]
    [InlineData("230", "230", "3,3")]
    [InlineData("460", "400", "1,9")]
    public void Untouched_default_motor_is_ready_and_warned(string supply, string voltage, string current)
    {
        var w = new WizardViewModel(DriveCatalog.LoadEmbedded());
        w.SelectedDrive = w.Drives.Single(d => d.Id == "delta-ms300");
        w.SelectedSupply = w.Supplies.Single(s => s.Id == supply);
        w.SelectedRecipe = w.Recipes.Single(r => r.Id == "two-wire-pot");
        Assert.True(w.IsReady);
        Assert.True(w.IsDefaultMotor);
        Assert.Equal(voltage, w.MotorVoltage);
        Assert.Equal(current, w.MotorCurrent);
        Assert.Contains(w.Advice, m => m.Text == w.DefaultMotorWarning);
        Assert.Contains(w.Plan!.Messages, m => m.Text == w.DefaultMotorWarning);
    }

    [Fact]
    public void Typed_motor_values_survive_supply_change_until_reset()
    {
        var w = Filled();
        w.SelectedSupply = w.Supplies.Single(s => s.Id == "230");
        Assert.Equal("1,5", w.MotorPower);
        Assert.Equal("3,4", w.MotorCurrent);
        Assert.False(w.IsDefaultMotor);
        w.ResetMotorCommand.Execute(null);
        Assert.True(w.IsDefaultMotor);
        Assert.Equal("3,3", w.MotorCurrent);
    }

    [Fact]
    public void Changing_power_but_keeping_default_current_warns()
    {
        var w = Filled("delta-ms300");
        w.ResetMotorCommand.Execute(null);
        w.MotorPower = "5,5";
        Assert.False(w.IsDefaultMotor);
        Assert.Contains(w.Plan!.Messages, m => m.Level != MessageLevel.Info && m.Text.Contains("birbirini tutmuyor"));
    }

    [Fact]
    public void Values_from_a_setup_file_count_as_typed()
    {
        var source = new WizardViewModel(DriveCatalog.LoadEmbedded());
        source.SelectedDrive = source.Drives.Single(d => d.Id == "delta-ms300");
        source.SelectedSupply = source.Supplies.Single(s => s.Id == "460");
        source.SelectedRecipe = source.Recipes.Single(r => r.Id == "two-wire-pot");
        var w = new WizardViewModel(DriveCatalog.LoadEmbedded());
        w.Apply(source.ToSetupFile());
        Assert.False(w.IsDefaultMotor);
    }

    [Fact]
    public void Ready_after_all_steps_and_not_ready_when_a_value_is_cleared()
    {
        var w = Filled();
        Assert.True(w.IsReady);
        Assert.NotEmpty(w.Rows);
        w.MotorCurrent = "";
        Assert.False(w.IsReady);
        Assert.Empty(w.Rows);
    }

    [Fact]
    public void Done_marks_survive_unless_value_or_drive_changes()
    {
        var w = Filled();
        w.MarkAllCommand.Execute(null);
        Assert.True(w.Rows.All(r => r.IsDone));
        w.Inputs.Single(i => i.Key == "accel").Value = "5";
        Assert.Equal("01-12", Assert.Single(w.Rows, r => !r.IsDone).Item.Code);
        w.SelectedDrive = w.Drives.Single(d => d.Id == "delta-vfd-e");
        Assert.Equal("460", w.SelectedSupply!.Id);
        Assert.True(w.Rows.All(r => !r.IsDone));
    }

    [Fact]
    public void Motor_frequency_updates_only_untouched_inputs()
    {
        var w = Filled();
        w.MotorFrequency = "60";
        Assert.Equal("60", w.Inputs.Single(i => i.Key == "maxHz").Value);
        w.Inputs.Single(i => i.Key == "maxHz").Value = "55";
        w.MotorFrequency = "50";
        Assert.Equal("55", w.Inputs.Single(i => i.Key == "maxHz").Value);
        w.SelectedRecipe = w.Recipes.Single(r => r.Id == "multi-speed");
        Assert.Equal("55", w.Inputs.Single(i => i.Key == "maxHz").Value);
    }

    [Fact]
    public void Unsupported_choice_falls_back_when_drive_changes()
    {
        var w = Filled("delta-ms300", "modbus-control");
        var format = w.Inputs.Single(i => i.Key == "format");
        format.Value = "rtu-8N1";
        Assert.True(w.IsReady);
        w.SelectedDrive = w.Drives.Single(d => d.Id == "mitsubishi-fr-d700");
        Assert.Contains(format.Options, o => o.Key == format.Value);
        Assert.NotEqual("rtu-8N1", format.Value);
        Assert.True(w.IsReady);
    }

    [Fact]
    public void Brand_filters_series_and_clears_other_brands_drive()
    {
        var w = Filled();
        Assert.All(w.BrandDrives, d => Assert.Equal("Delta", d.Brand));
        w.SelectedBrand = "ABB";
        Assert.Null(w.SelectedDrive);
        Assert.False(w.IsReady);
        Assert.Contains(w.BrandDrives, d => d.Id == "abb-acs355");
    }

    /// <summary>Her sürücü × tarif: planın her klemensi çizimde olmalı, şekiller kâğıttan taşmamalı.</summary>
    [Fact]
    public void Drawing_shows_every_terminal_inside_the_page()
    {
        var w = Filled("delta-ms300", "modbus-control");
        foreach (var (drive, recipe) in w.Drives.ToList().SelectMany(d => w.Recipes.ToList().Select(r => (d.Id, r.Id))))
        {
            var plan = Filled(drive, recipe).Plan!;
            var d = WiringDrawing.From(plan);
            var labels = d.Shapes.OfType<DrawLabel>().ToList();
            Assert.All(plan.Connections, c => Assert.Contains(labels, l => l.Text == c.From && l.Style == LabelStyle.Terminal));
            Assert.All(plan.Connections, c => Assert.Contains(labels, l => l.Text == c.Via));
            Assert.All(plan.Connections.Where(c => c.To is not null), c => Assert.Contains(labels, l => l.Text == c.To));
            Assert.All(labels, l => Assert.InRange(l.Y, 0, d.Height));
            Assert.All(labels.Where(l => l.AlignRight), l => Assert.True(l.Text.Length <= 28, l.Text));
            Assert.All(labels.Where(l => !l.AlignRight), l => Assert.True(l.X + (l.Text.Length * 7) <= d.Width, l.Text));
            Assert.Contains("<svg", d.ToSvg(), StringComparison.Ordinal);
        }
    }

    [Theory]
    [InlineData("abb-acs355", "11 (DCOM)")]
    [InlineData("siemens-v20", "14 (0V)")]
    public void Input_jumper_is_listed_only_when_contacts_are_used(string id, string to)
    {
        Assert.Contains(Filled(id, "terminal-run-modbus-speed").Plan!.Connections, c => c.To == to && c.Kind == ConnectionKind.Bridge);
        Assert.DoesNotContain(Filled(id, "modbus-control").Plan!.Connections, c => c.To == to);
    }

    [Fact]
    public void Report_escapes_text_and_counts_unconfirmed_parameters()
    {
        var w = Filled("delta-vfd-el", "modbus-control");
        w.Customer = "<b>A&B</b>";
        w.Rows[0].IsDone = true;
        var html = SetupReport.ToHtml(w.Plan!, w.ReportInfo, w.DoneCodes, w.VerifiedCodes, "v0");
        Assert.Contains("&lt;b&gt;A&amp;B", html, StringComparison.Ordinal);
        Assert.Contains($"{w.Rows.Count} parametreden 1 tanesi", html, StringComparison.Ordinal);
        Assert.Contains("2000H &#183; 8192", html, StringComparison.Ordinal);
    }
}
