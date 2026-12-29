using MyG.DriveAssistant.Core.Drives;
using MyG.DriveAssistant.ViewModels;

namespace MyG.DriveAssistant.Core.Tests;

public class SetupFileTests
{
    private static WizardViewModel Empty() => new(DriveCatalog.LoadEmbedded());

    private static WizardViewModel Filled()
    {
        var w = Empty();
        w.SelectedDrive = w.Drives.Single(d => d.Id == "delta-ms300");
        w.SelectedSupply = w.Supplies[^1];
        w.SelectedRecipe = w.Recipes.Single(r => r.Id == "two-wire-pot");
        w.MotorPower = "1,5";
        w.MotorVoltage = w.SelectedSupply.Id == "460" ? "400" : "230";
        w.MotorCurrent = "3,4";
        w.MotorSpeed = "1420";
        w.Inputs.Single(i => i.Key == "driveCurrent").Value = "4,2";
        w.Inputs.Single(i => i.Key == "accel").Value = "7";
        w.Customer = "Örnek Müşteri";
        w.MarkAllCommand.Execute(null);
        return w;
    }

    [Fact]
    public void Round_trip_restores_inputs_plan_and_marks_but_not_verification()
    {
        var source = Filled();
        source.Rows[0].IsVerified = true;
        var target = Empty();

        target.Apply(SetupFile.Parse(source.ToSetupFile().ToJson()));

        Assert.True(target.IsReady);
        Assert.Equal(source.ListAsText(), target.ListAsText());
        Assert.Equal("Örnek Müşteri", target.Customer);
        Assert.True(target.Rows.All(r => r.IsDone));
        Assert.True(target.Rows.All(r => !r.IsVerified));
    }

    [Theory]
    [InlineData("")]
    [InlineData("{ bozuk")]
    [InlineData("null")]
    [InlineData("{}")]
    [InlineData("{\"schema\":2}")]
    [InlineData("{\"schema\":1,\"driveId\":null}")]
    [InlineData("{\"schema\":1,\"done\":[null]}")]
    public void Broken_file_is_rejected(string json) => Assert.Throws<FormatException>(() => SetupFile.Parse(json));

    [Fact]
    public void Too_large_file_is_rejected() =>
        Assert.Throws<FormatException>(() => SetupFile.Parse(new string(' ', SetupFile.MaxBytes + 1)));

    [Fact]
    public void Unknown_drive_recipe_or_supply_leaves_the_screen_untouched()
    {
        var w = Filled();
        var before = w.ToSetupFile().ToJson();
        var file = w.ToSetupFile() with { Customer = "Başka" };

        Assert.Throws<FormatException>(() => w.Apply(file with { DriveId = "yok-seri" }));
        Assert.Throws<FormatException>(() => w.Apply(file with { SupplyId = "yok" }));
        Assert.Throws<FormatException>(() => w.Apply(file with { RecipeId = "yok" }));

        Assert.Equal(before, w.ToSetupFile().ToJson());
    }

    [Fact]
    public void Mark_is_dropped_when_the_value_differs()
    {
        var file = Filled().ToSetupFile();
        file.Inputs["accel"] = "5";
        var w = Empty();

        w.Apply(file);

        Assert.Equal("01-12", Assert.Single(w.Rows, r => !r.IsDone).Item.Code);
    }
}
