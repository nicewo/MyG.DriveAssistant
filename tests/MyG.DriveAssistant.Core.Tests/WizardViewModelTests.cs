using MyG.DriveAssistant.Core.Drives;
using MyG.DriveAssistant.ViewModels;

namespace MyG.DriveAssistant.Core.Tests;

public class WizardViewModelTests
{
    private static WizardViewModel Filled(string drive = "delta-ms300", string recipe = "two-wire-pot")
    {
        var w = new WizardViewModel(DriveCatalog.LoadEmbedded());
        w.SelectedDrive = w.Drives.Single(d => d.Id == drive);
        w.SelectedSupply = w.Supplies.Single(s => s.Id == "460");
        w.SelectedRecipe = w.Recipes.Single(r => r.Id == recipe);
        w.MotorPower = "1,5";
        w.MotorVoltage = "400";
        w.MotorCurrent = "3,4";
        w.MotorSpeed = "1420";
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

    [Fact]
    public void Report_escapes_text_and_counts_unconfirmed_parameters()
    {
        var w = Filled("delta-vfd-el", "modbus-control");
        w.Customer = "<b>A&B</b>";
        w.Rows[0].IsDone = true;
        var html = SetupReport.ToHtml(w.Plan!, w.ReportInfo, w.DoneCodes, w.VerifiedCodes, "v0");
        Assert.Contains("&lt;b&gt;A&amp;B", html, StringComparison.Ordinal);
        Assert.Contains($"{w.Rows.Count} parametreden 1 tanesi", html, StringComparison.Ordinal);
        Assert.Contains("0x2000", html, StringComparison.Ordinal);
    }
}
