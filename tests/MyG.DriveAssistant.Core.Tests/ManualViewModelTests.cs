using MyG.DriveAssistant.Core.Drives;
using MyG.DriveAssistant.ViewModels;

namespace MyG.DriveAssistant.Core.Tests;

public class ManualViewModelTests
{
    // Uydurma sürücü ve veri: gerçek hiçbir seriye ait değildir
    private const string Json = """
        {"schema":1,"driveId":"deneme-x1","source":{"title":"Deneme kılavuzu","revision":"A","url":""},
         "complete":false,"missing":["Grup 02","Ek B"],
         "groups":[
           {"code":"00","name":"Sürücü","parameters":[
             {"code":"00-01","name":"Kaynak","range":"0–1","default":"0","address":"0x0001","runChange":false,"options":[{"value":"1","text":"Klemens"}]},
             {"code":"00-20","name":"Boş alanlar","range":"","default":"","description":"01-20 ile ilgili"}]},
           {"code":"01","name":"Temel","parameters":[
             {"code":"01-20","name":"Hızlanma","range":"0–600","default":"10","unit":"s","address":"0x0114","runChange":true,"models":["X1-A"],"notes":["n1","n2"],"page":12}]}],
         "diagrams":[{"id":"main","title":"Ana devre","notes":["Not"],"page":3,"rows":[{"from":"R/L1","to":"Şebeke","via":"breaker","label":"Sigorta"}]}],
         "terminals":[{"name":"R/L1","section":"power","description":"Güç girişi","rating":"230 V"}],
         "addressing":"0 tabanlı.",
         "registers":[{"section":"command","address":"0x2000","name":"Komut","access":"w","bits":[{"bit":"1-0","text":"dur / çalış"}]},
                      {"section":"monitor","address":"0x2103","name":"Frekans","access":"r","scale":"0.01","unit":"Hz"}],
         "faults":[{"code":"ocA","number":1,"name":"Aşırı akım","causes":["kısa devre"],"remedies":["kabloyu ölç"]}]}
        """;

    private static readonly DriveCatalog Embedded = DriveCatalog.LoadEmbedded();

    private static (WizardViewModel Wizard, ManualViewModel Manual) Real(string? drive = "delta-ms300")
    {
        var w = new WizardViewModel(Embedded);
        if (drive is not null) w.SelectedDrive = w.Drives.Single(d => d.Id == drive);
        return (w, new ManualViewModel(w, ManualCatalog.LoadEmbedded(Embedded)));
    }

    /// <summary>Dört sayfası da dolu uydurma seri + verisi olmayan ikinci seri.</summary>
    private static (WizardViewModel Wizard, ManualViewModel Manual) Sample(string json = Json)
    {
        var full = Embedded.Drives[0] with { Id = "deneme-x1", Brand = "Deneme", Series = "X1", Parameters = [], Terminals = [], Registers = [] };
        var empty = full with { Id = "deneme-x2", Series = "X2" };
        var w = new WizardViewModel(DriveCatalog.Create([full, empty], []));
        w.SelectedDrive = w.Drives[0];
        var m = new ManualViewModel(w, new ManualCatalog(w.Drives, new Dictionary<string, Func<string>> { ["deneme-x1"] = () => json }));
        m.OpenCommand.Execute(null);
        return (w, m);
    }

    private static void MakeReady(WizardViewModel w)
    {
        w.SelectedSupply = w.Supplies[^1];
        w.SelectedRecipe = w.Recipes.Single(r => r.Id == "two-wire-pot");
        (w.MotorPower, w.MotorVoltage, w.MotorCurrent, w.MotorSpeed) = ("1,5", "400", "3,4", "1420");
        w.Inputs.Single(i => i.Key == "driveCurrent").Value = "4,2";
        Assert.True(w.IsReady);
    }

    private static IEnumerable<string> Codes(ManualViewModel m) => m.Parameters.Rows.OfType<ManualParameterRow>().Select(r => r.Code);

    [Fact]
    public void Disabled_until_a_drive_is_selected()
    {
        var (w, m) = Real(null);
        Assert.False(m.OpenCommand.CanExecute(null));
        var notified = 0;
        m.OpenCommand.CanExecuteChanged += (_, _) => notified++;
        w.SelectedDrive = w.Drives[0];
        Assert.True(notified > 0);
        Assert.True(m.OpenCommand.CanExecute(null));
    }

    [Fact]
    public void Opens_with_selected_drive_and_says_the_list_is_basic()
    {
        var (w, m) = Real("siemens-g120-cu240e2");
        m.OpenCommand.Execute(null);
        Assert.True(m.IsOpen);
        Assert.Equal(w.SelectedDrive!.ToString(), m.Title);
        Assert.Equal(w.SelectedDrive.Parameters.Select(p => p.Code).Order(), Codes(m).Order());
        Assert.True(m.Parameters.IsSelected);
        Assert.StartsWith("Bu serinin tam listesi henüz eklenmedi", m.StatusText, StringComparison.Ordinal);
        Assert.False(m.Faults.IsVisible);
        Assert.Contains(m.Diagrams.Rows.OfType<ManualHeadingRow>(), h => h.Text == "Bu serinin bağlantı şekilleri henüz eklenmedi");
        Assert.Equal(w.SelectedDrive.Terminals.Count, m.Diagrams.Rows.OfType<ManualTerminalRow>().Count());
    }

    [Fact]
    public void Every_drive_opens()
    {
        var (w, m) = Real(null);
        foreach (var d in w.Drives)
        {
            w.SelectedDrive = d;
            m.OpenCommand.Execute(null);
            Assert.Equal(d.ToString(), m.Title);
            Assert.NotEmpty(Codes(m));
        }
    }

    /// <summary>--smoke ekranının uydurma verisi doğrulayıcıdan geçmeli ve dört sayfayı da doldurmalı.</summary>
    [Fact]
    public void Smoke_sample_is_valid_and_fills_every_page()
    {
        var m = Services.SmokeManual.Create(new WizardViewModel(Embedded));
        m.OpenCommand.Execute(null);
        Assert.All(m.Pages, p => Assert.True(p.IsVisible && p.Count > 0, p.Title));
        Assert.Equal((13, 1202), (m.Groups.Count, m.Parameters.Count));
        m.Query = "0120";
        Assert.Equal("01-20", Codes(m).First());
    }

    [Fact]
    public void Drive_change_reloads_and_leaves_a_page_without_data()
    {
        var (w, m) = Sample();
        Assert.Equal("Liste tam değil. Eksik bölümler: Grup 02, Ek B", m.StatusText);
        Assert.Contains("Revizyon A", m.SourceText, StringComparison.Ordinal);
        Assert.Contains("3 parametre", m.SourceText, StringComparison.Ordinal);
        m.SelectCommand.Execute(m.Faults);
        Assert.Single(m.Faults.Rows);

        w.SelectedDrive = w.Drives[1];
        Assert.Equal("Deneme X2", m.Title);
        Assert.False(m.Faults.IsVisible);
        Assert.Equal(m.Parameters, m.SelectedPage);
        Assert.Empty(Codes(m));

        w.SelectedDrive = null;
        Assert.False(m.IsOpen);
    }

    [Fact]
    public void Status_is_empty_only_for_a_full_list()
    {
        var full = Json.Replace("\"complete\":false,\"missing\":[\"Grup 02\",\"Ek B\"]", "\"complete\":true,\"missing\":[]", StringComparison.Ordinal);
        Assert.Equal("", Sample(full).Manual.StatusText);
    }

    [Fact]
    public void Pages_switch_and_reopening_starts_with_parameters()
    {
        var (_, m) = Sample();
        foreach (var page in m.Pages)
        {
            m.SelectCommand.Execute(page);
            Assert.Equal(page, Assert.Single(m.Pages, p => p.IsSelected));
        }
        m.CloseCommand.Execute(null);
        m.OpenCommand.Execute(null);
        Assert.True(m.Parameters.IsSelected);
    }

    [Fact]
    public void Search_counts_every_page()
    {
        var (_, m) = Sample();
        Assert.All(m.Pages, p => Assert.Equal("", p.CountText));
        m.Query = "FREKANS";
        Assert.Equal(["(0)", "(0)", "(1)", "(0)"], m.Pages.Select(p => p.CountText));
        Assert.Contains("“FREKANS”", m.Parameters.EmptyText, StringComparison.Ordinal);
        Assert.Equal("", m.Registers.EmptyText);
        m.Query = "sigorta";
        Assert.Equal(1, m.Diagrams.Count);
        m.Query = "kısa devre";
        Assert.Equal(1, m.Faults.Count);
        m.ClearSearchCommand.Execute(null);
        Assert.Equal((3, ""), (m.Parameters.Count, m.Parameters.EmptyText));
    }

    [Fact]
    public void Code_match_comes_first_under_its_group()
    {
        var (_, m) = Sample();
        m.Query = "0120";
        Assert.Equal(["01-20"], Codes(m));
        m.Query = "01-20";
        Assert.Equal(["01-20", "00-20"], Codes(m));
        Assert.Equal(["01", "00"], m.Groups.Select(g => g.Code));
        Assert.Equal([1, 1], m.Groups.Select(g => g.Count));
    }

    [Theory]
    [InlineData("2103")]
    [InlineData("2103H")]
    [InlineData("2103h")]
    [InlineData("0x2103")]
    [InlineData("8451")]
    public void Address_is_found_in_every_notation(string query)
    {
        var (_, m) = Sample();
        m.Query = query;
        var row = Assert.Single(m.Registers.Rows.OfType<ManualAddressedRow>());
        Assert.Equal(("2103H", "8451"), (row.Address, row.Decimal));
    }

    [Fact]
    public void Same_rows_are_kept_so_scroll_position_survives()
    {
        var (_, m) = Sample();
        var rows = m.Registers.Rows;
        m.SelectCommand.Execute(m.Registers);
        m.SelectCommand.Execute(m.Parameters);
        m.CloseCommand.Execute(null);
        m.OpenCommand.Execute(null);
        Assert.Same(rows, m.Registers.Rows);
    }

    [Fact]
    public void Empty_fields_have_no_text()
    {
        var (_, m) = Sample();
        var rows = m.Parameters.Rows.OfType<ManualParameterRow>().ToDictionary(r => r.Code);
        Assert.Empty(rows["00-20"].Facts);
        Assert.Equal(("", "", ""), (rows["00-20"].RunChange, rows["00-20"].Notes, rows["00-20"].Page));
        Assert.Equal(["10", "0–600 s", "0114H"], rows["01-20"].Facts.Select(f => f.Value));
        Assert.Equal(("Çalışırken değişir", "Durdurarak değişir"), (rows["01-20"].RunChange, rows["00-01"].RunChange));
    }

    [Fact]
    public void Links_go_both_ways_and_clear_a_hiding_search()
    {
        var (_, m) = Sample();
        var targets = new List<(ManualPage Page, ManualRow Row)>();
        m.ScrollRequested += (p, r) => targets.Add((p, r));
        m.Query = "ilgili";
        m.GoToRegisterCommand.Execute("01-20");
        Assert.True(m.Registers.IsSelected);
        Assert.Equal("", m.Query);
        Assert.Equal("01-20", Assert.IsType<ManualAddressRow>(targets[^1].Row).Code);

        m.Query = "2103";
        m.GoToParameterCommand.Execute("01-20");
        Assert.True(m.Parameters.IsSelected);
        Assert.Contains(targets[^1].Row, m.Parameters.Rows);
        Assert.Equal("01", m.ActiveGroup!.Code);
        m.ShowTopRow(m.Parameters.Rows[0]);
        Assert.Equal("00", Assert.Single(m.Groups, g => g.IsActive).Code);
    }

    [Fact]
    public void Setup_marks_and_filter_follow_the_plan()
    {
        var (w, m) = Real();
        m.OpenCommand.Execute(null);
        Assert.False(m.ShowSetupFilter);
        Assert.All(m.Parameters.Rows.OfType<ManualParameterRow>(), r => Assert.Equal("", r.SetupText));

        MakeReady(w);
        Assert.True(m.ShowSetupFilter);
        m.OnlySetup = true;
        // Kılavuz verisi kısmiyse yalnız "Grup NN" diye eksik bildirilen grupların kodları listede olmayabilir; tam listede fark kabul edilmez
        var entry = ManualCatalog.LoadEmbedded(Embedded).For(w.SelectedDrive!);
        var missing = entry.Status == ManualStatus.Partial ? entry.Manual.Missing : [];
        Assert.All(missing, x => Assert.Contains(x, m.StatusText, StringComparison.Ordinal));
        Assert.Equal(w.Plan!.Items.Select(i => i.Code).Distinct().Where(c => !missing.Contains($"Grup {c[..2]}")).Order(), Codes(m).Order());
        var first = w.Plan.Items[0];
        Assert.Contains(m.Parameters.Rows.OfType<ManualParameterRow>(), r => r.Code == first.Code && r.SetupText == $"Bu kurulumda: {first.ValueText}");
        m.SelectCommand.Execute(m.Registers);
        Assert.False(m.ShowSetupFilter);

        w.MotorCurrent = "";
        Assert.False(m.OnlySetup);
        Assert.False(m.IsSetupReady);
        Assert.All(m.Parameters.Rows.OfType<ManualParameterRow>(), r => Assert.Equal("", r.SetupText));
    }

    [Fact]
    public void Escape_clears_search_first_then_closes_and_values_stay()
    {
        var (w, m) = Real();
        MakeReady(w);
        w.Inputs.Single(i => i.Key == "accel").Value = "7";
        w.Rows[0].IsDone = true;
        var plan = w.Plan;
        Assert.False(m.EscapeCommand.CanExecute(null));
        m.OpenCommand.Execute(null);
        m.Query = "x";
        m.EscapeCommand.Execute(null);
        Assert.Equal((true, ""), (m.IsOpen, m.Query));
        m.EscapeCommand.Execute(null);
        Assert.False(m.IsOpen);
        Assert.Same(plan, w.Plan);
        Assert.True(w.Rows[0].IsDone);
        Assert.Equal(("3,4", "7"), (w.MotorCurrent, w.Inputs.Single(i => i.Key == "accel").Value));
    }
}
