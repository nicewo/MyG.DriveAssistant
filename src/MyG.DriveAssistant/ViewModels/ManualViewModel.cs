using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MyG.DriveAssistant.Core.Drives;

namespace MyG.DriveAssistant.ViewModels;

public enum ManualPage { Parameters, Diagrams, Registers, Faults }

/// <summary>Kılavuz ekranındaki bir liste öğesi. Nesneler seri başına bir kez kurulur; arama yalnız seçer.</summary>
public abstract class ManualRow : ObservableObject
{
    /// <summary>Panoya giden sekmeyle ayrılmış satır; boşsa kopyalanmaz.</summary>
    public virtual string CopyText => "";
    public virtual bool Matches(string query) => false;

    protected static string PageOf(int? page) => page is { } p ? $"Kılavuz s. {p}" : "";
}

/// <summary>Başlık ya da tek satır bilgi.</summary>
public sealed class ManualHeadingRow(string title, string text = "") : ManualRow
{
    public string Title { get; } = title;
    public string Text { get; } = text;
}

/// <summary>Parametre grubu: hem soldaki listede hem sağdaki akışta başlık.</summary>
public sealed partial class ManualGroupRow(ManualGroup group, bool showCode) : ManualRow
{
    public ManualGroup Group { get; } = group;
    /// <summary>Profilden üretilen temel listede kılavuz grubu yoktur; kod gösterilmez.</summary>
    public string Code { get; } = showCode ? group.Code : "";
    public string Name => Group.Name;
    public string Description => Group.Description ?? "";
    [ObservableProperty] public partial int Count { get; set; }
    [ObservableProperty] public partial bool IsActive { get; set; }
}

/// <param name="Label">Fabrika, Aralık, Modbus.</param>
/// <param name="Value">Gösterilecek metin.</param>
/// <param name="LinkCode">Doluysa tıklanınca bu parametrenin register satırına gidilir.</param>
public sealed record ManualFact(string Label, string Value, string? LinkCode = null)
{
    public bool IsLink => LinkCode is not null;
}

public sealed partial class ManualParameterRow(ManualGroupRow group, ManualParameter parameter) : ManualRow
{
    public ManualGroupRow Group { get; } = group;
    public string Code { get; } = parameter.Code;
    public string Name { get; } = parameter.Name;
    public IReadOnlyList<ManualFact> Facts { get; } = BuildFacts(parameter);
    public string RunChange { get; } = parameter.ReadOnly ? "Salt okunur" : parameter.RunChange switch
    {
        true => "Çalışırken değişir",
        false => "Durdurarak değişir",
        null => "",
    };
    public bool NeedsStop { get; } = parameter is { ReadOnly: false, RunChange: false };
    public string Description { get; } = parameter.Description ?? "";
    public IReadOnlyList<ManualOption> Options { get; } = parameter.Options;
    public string Notes { get; } = string.Join(Environment.NewLine, parameter.Notes);
    public string Models { get; } = parameter.Models.Count > 0 ? $"Yalnız şu modellerde: {string.Join(", ", parameter.Models)}" : "";
    public string Page { get; } = PageOf(parameter.Page);

    /// <summary>"Bu kurulumda: 10.0 s"; plan bu parametreyi değiştirmiyorsa boş.</summary>
    [ObservableProperty] public partial string SetupText { get; set; } = "";

    private static List<ManualFact> BuildFacts(ManualParameter p)
    {
        var facts = new List<ManualFact>();
        var unit = p.Unit ?? "";
        if (p.Default.Length > 0) facts.Add(new("Fabrika", p.Default));
        if (p.Range.Length > 0) facts.Add(new("Aralık", $"{p.Range} {unit}".TrimEnd()));
        else if (unit.Length > 0) facts.Add(new("Birim", unit));
        if (p.Address is { } a) facts.Add(new("Modbus", ManualAddressedRow.Hex(ManualAddressedRow.Parse(a)), p.Code));
        return facts;
    }
}

public sealed class ManualDiagramRow(ManualDiagram diagram) : ManualRow
{
    public string Title { get; } = diagram.Title;
    /// <summary>Başlık ve notlar seçilebilir metin olarak ayrıca gösterilir; çizimde yinelenmez.</summary>
    public ManualDiagram Drawing { get; } = diagram with { Title = "", Notes = [] };
    public string Notes { get; } = string.Join(Environment.NewLine, diagram.Notes);
    public string Page { get; } = PageOf(diagram.Page);

    public override bool Matches(string query) =>
        ManualSearch.HasText(query, [Title, Notes, .. Drawing.Rows.SelectMany(r => new[] { r.From, r.To, r.Label })]);
}

public sealed class ManualTerminalRow(ManualTerminal terminal) : ManualRow
{
    public string Name { get; } = terminal.Name;
    public string Description { get; } = terminal.Description;
    public string Rating { get; } = terminal.Rating ?? "";
    public string Page { get; } = PageOf(terminal.Page);

    public override bool Matches(string query) => ManualSearch.HasText(query, Name, Description, Rating);
}

public abstract class ManualAddressedRow(string address) : ManualRow
{
    public ushort Number { get; } = Parse(address);
    public string Address => Hex(Number);
    public string Decimal => Number.ToString(CultureInfo.InvariantCulture);

    internal static ushort Parse(string address) =>
        DriveParameter.TryParseAddress(address, out var a) ? a : throw new FormatException($"Geçersiz adres '{address}'.");

    internal static string Hex(ushort address) => address.ToString("X4", CultureInfo.InvariantCulture) + "H";
}

public sealed class ManualRegisterRow(ManualRegister register) : ManualAddressedRow(register.Address)
{
    public string Name { get; } = register.Name;
    public string Access { get; } = register.Access switch
    {
        RegisterAccess.R => "oku",
        RegisterAccess.W => "yaz",
        RegisterAccess.Rw => "oku / yaz",
        _ => throw new InvalidOperationException(register.Access.ToString()),
    };
    /// <summary>"Ölçek 0.01 · Hz".</summary>
    public string Scale { get; } = string.Join(" · ", new[] { register.Scale is null ? null : $"Ölçek {register.Scale}", register.Unit }.Where(x => !string.IsNullOrEmpty(x)));
    public string Description { get; } = register.Description ?? "";
    public IReadOnlyList<RegisterBit> Bits { get; } = register.Bits;
    public string Page { get; } = PageOf(register.Page);

    public override string CopyText => string.Join('\t',
        [Address, Decimal, Access, Name, Scale, Description, string.Join("; ", Bits.Select(b => $"bit {b.Bit}: {b.Text}"))]);

    public override bool Matches(string query) =>
        ManualSearch.HasAddress(query, Number) || ManualSearch.HasText(query, [Name, Description, .. Bits.Select(b => b.Text)]);
}

/// <summary>Adresi olan parametrenin Register sayfasındaki satırı.</summary>
public sealed class ManualAddressRow(ManualParameter parameter) : ManualAddressedRow(parameter.Address!)
{
    public string Code { get; } = parameter.Code;
    public string Name { get; } = parameter.Name;
    public override string CopyText => string.Join('\t', Address, Decimal, Code, Name);

    public override bool Matches(string query) =>
        ManualSearch.HasAddress(query, Number) || ManualSearch.HasCode(query, Code) || ManualSearch.HasText(query, Name);
}

public sealed class ManualFaultRow(ManualFault fault) : ManualRow
{
    public string Code { get; } = fault.Code;
    public string Number { get; } = fault.Number is { } n ? $"Register değeri {n}" : "";
    public string Name { get; } = fault.Name;
    public string Causes { get; } = string.Join(Environment.NewLine, fault.Causes.Select(c => $"• {c}"));
    public string Remedies { get; } = string.Join(Environment.NewLine, fault.Remedies.Select(c => $"• {c}"));
    public string Page { get; } = PageOf(fault.Page);

    public override bool Matches(string query) =>
        ManualSearch.HasCode(query, Code) || (fault.Number is { } n && query == n.ToString(CultureInfo.InvariantCulture)) || ManualSearch.HasText(query, Name, Causes, Remedies);
}

/// <summary>Ekranın bir sekmesi.</summary>
public sealed partial class ManualPageViewModel(ManualPage kind, string title) : ObservableObject
{
    public ManualPage Kind { get; } = kind;
    public string Title { get; } = title;
    [ObservableProperty] public partial bool IsSelected { get; internal set; }
    [ObservableProperty] public partial bool IsVisible { get; internal set; } = true;
    [ObservableProperty] public partial IReadOnlyList<ManualRow> Rows { get; private set; } = [];
    /// <summary>Başlıklar sayılmaz.</summary>
    public int Count { get; private set; }
    /// <summary>Arama varken sekme adının yanındaki sonuç sayısı.</summary>
    [ObservableProperty] public partial string CountText { get; private set; } = "";
    /// <summary>Arama ya da süzgeç hiçbir şey bulamadıysa ne arandığı.</summary>
    [ObservableProperty] public partial string EmptyText { get; private set; } = "";

    internal void Set(IReadOnlyList<ManualRow> rows, int count, string query, bool onlySetup)
    {
        // Aynı liste yeniden verilmez: kaydırma yeri korunur
        if (!Rows.SequenceEqual(rows)) Rows = rows;
        Count = count;
        CountText = query.Length > 0 ? $"({count})" : "";
        var filter = onlySetup ? "“Yalnız bu kurulumdakiler” açıkken " : "";
        EmptyText = count > 0 || (query.Length == 0 && !onlySetup) ? ""
            : query.Length > 0 ? $"{filter}“{query}” için {Title} sayfasında sonuç yok."
            : "Bu kurulumda girilen parametreler bu listede yok.";
    }
}

/// <summary>
/// "Tüm parametreler" ekranı: seçili sürücünün kılavuz verisi. Salt okunurdur; sürücüye ve bağlantıya dokunmaz.
/// WPF türü kullanmaz (testlerde de derlenir).
/// </summary>
public sealed partial class ManualViewModel : ObservableObject
{
    private sealed record Section(ManualRow? Heading, IReadOnlyList<ManualRow> Items);

    private readonly WizardViewModel _wizard;
    private readonly ManualCatalog _manuals;
    private DriveProfile? _drive;
    private DriveManual? _manual;
    private Dictionary<string, ManualGroupRow> _groupRows = [];
    private Dictionary<string, ManualParameterRow> _parameterRows = [];
    private IReadOnlyList<Section> _diagrams = [], _registers = [], _faults = [];

    public ManualViewModel(WizardViewModel wizard, ManualCatalog manuals)
    {
        ArgumentNullException.ThrowIfNull(wizard);
        ArgumentNullException.ThrowIfNull(manuals);
        _wizard = wizard;
        _manuals = manuals;
        Pages = [Parameters, Diagrams, Registers, Faults];
        Parameters.IsSelected = true;
        wizard.Changed += OnWizardChanged;
    }

    public ManualPageViewModel Parameters { get; } = new(ManualPage.Parameters, "Parametreler");
    public ManualPageViewModel Diagrams { get; } = new(ManualPage.Diagrams, "Bağlantı şekilleri");
    public ManualPageViewModel Registers { get; } = new(ManualPage.Registers, "Register adresleri");
    public ManualPageViewModel Faults { get; } = new(ManualPage.Faults, "Arıza kodları");
    public IReadOnlyList<ManualPageViewModel> Pages { get; }

    /// <summary>Görünüm bu satırı listenin üstüne getirir.</summary>
    public event Action<ManualPage, ManualRow>? ScrollRequested;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(EscapeCommand))]
    public partial bool IsOpen { get; private set; }

    [ObservableProperty] public partial string Title { get; private set; } = "";
    /// <summary>Kılavuz adı, revizyonu ve parametre sayısı.</summary>
    [ObservableProperty] public partial string SourceText { get; private set; } = "";
    /// <summary>Liste tam değilse turuncu uyarı; tamsa boş.</summary>
    [ObservableProperty] public partial string StatusText { get; private set; } = "";
    [ObservableProperty] public partial string Query { get; set; } = "";
    [ObservableProperty] public partial bool OnlySetup { get; set; }
    /// <summary>Plan hazır: kurulum işaretleri ve süzgeç kullanılabilir.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowSetupFilter))]
    public partial bool IsSetupReady { get; private set; }
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowSetupFilter))]
    public partial ManualPageViewModel? SelectedPage { get; private set; }
    [ObservableProperty] public partial IReadOnlyList<ManualGroupRow> Groups { get; private set; } = [];
    [ObservableProperty] public partial ManualGroupRow? ActiveGroup { get; private set; }

    public bool ShowSetupFilter => IsSetupReady && SelectedPage == Parameters;

    private string CleanQuery => (Query ?? "").Trim();

    private bool CanOpen() => _wizard.SelectedDrive is not null;

    [RelayCommand(CanExecute = nameof(CanOpen))]
    private void Open()
    {
        if (IsOpen) return;
        Query = "";
        Refresh();
        Select(Parameters);
        IsOpen = true;
    }

    [RelayCommand]
    private void Close() => IsOpen = false;

    /// <summary>Esc: önce arama temizlenir, arama boşsa ekran kapanır.</summary>
    [RelayCommand(CanExecute = nameof(IsOpen))]
    private void Escape()
    {
        if (string.IsNullOrEmpty(Query)) Close();
        else Query = "";
    }

    [RelayCommand]
    private void ClearSearch()
    {
        Query = "";
        OnlySetup = false;
    }

    [RelayCommand]
    private void Select(ManualPageViewModel page)
    {
        SelectedPage = page;
        foreach (var p in Pages) p.IsSelected = p == page;
    }

    [RelayCommand]
    private void GoToGroup(ManualGroupRow group)
    {
        Activate(group);
        ScrollRequested?.Invoke(ManualPage.Parameters, group);
    }

    /// <summary>Parametrenin adres satırına gider; arama o satırı gizliyorsa temizlenir.</summary>
    [RelayCommand]
    private void GoToRegister(string code)
    {
        bool Find(out ManualRow? row) => (row = Registers.Rows.OfType<ManualAddressRow>().FirstOrDefault(r => r.Code == code)) is not null;
        if (!Find(out var row))
        {
            Query = "";
            if (!Find(out row)) return;
        }
        Select(Registers);
        ScrollRequested?.Invoke(ManualPage.Registers, row!);
    }

    [RelayCommand]
    private void GoToParameter(string code)
    {
        if (!_parameterRows.TryGetValue(code, out var row)) return;
        if (!Parameters.Rows.Contains(row)) ClearSearch();
        Select(Parameters);
        Activate(row.Group);
        ScrollRequested?.Invoke(ManualPage.Parameters, row);
    }

    /// <summary>Görünüm bildirir: Parametreler sayfasında en üstte bu satır var.</summary>
    public void ShowTopRow(ManualRow row) => Activate(row as ManualGroupRow ?? (row as ManualParameterRow)?.Group);

    private void Activate(ManualGroupRow? group)
    {
        ActiveGroup = group;
        foreach (var g in _groupRows.Values) g.IsActive = g == group;
    }

    private void OnWizardChanged()
    {
        OpenCommand.NotifyCanExecuteChanged();
        if (!IsOpen) return; // Kapalıyken iş yapılmaz; açılınca yenilenir
        if (_wizard.SelectedDrive is null) Close();
        else Refresh();
    }

    partial void OnQueryChanged(string value) => Filter();
    partial void OnOnlySetupChanged(bool value) => Filter();

    private void Refresh()
    {
        var drive = _wizard.SelectedDrive!;
        if (drive != _drive) Load(drive);

        var plan = _wizard.IsReady ? _wizard.Plan : null;
        foreach (var row in _parameterRows.Values) row.SetupText = "";
        foreach (var item in plan?.Items ?? [])
        {
            if (_parameterRows.TryGetValue(item.Code, out var row)) row.SetupText = $"Bu kurulumda: {item.ValueText}";
        }
        IsSetupReady = plan is not null;
        if (!IsSetupReady) OnlySetup = false;
        Filter();
    }

    private void Load(DriveProfile drive)
    {
        var (manual, status) = _manuals.For(drive);
        _drive = drive;
        _manual = manual;
        _groupRows = manual.Groups.ToDictionary(g => g.Code, g => new ManualGroupRow(g, status != ManualStatus.BasicOnly), StringComparer.Ordinal);
        _parameterRows = manual.Groups.SelectMany(g => g.Parameters.Select(p => new ManualParameterRow(_groupRows[g.Code], p))).ToDictionary(r => r.Code, StringComparer.Ordinal);
        Title = drive.ToString();
        SourceText = string.Join("  ·  ", new[]
        {
            manual.Source.Title,
            manual.Source.Revision.Length > 0 ? $"Revizyon {manual.Source.Revision}" : "",
            $"{_parameterRows.Count} parametre",
        }.Where(t => t.Length > 0));
        StatusText = status switch
        {
            ManualStatus.Full => "",
            ManualStatus.Partial => manual.Missing.Count > 0 ? $"Liste tam değil. Eksik bölümler: {string.Join(", ", manual.Missing)}" : "Liste tam değil; kılavuzun bir bölümü henüz girilmedi.",
            ManualStatus.BasicOnly => "Bu serinin tam listesi henüz eklenmedi; yalnız kurulumda kullanılan parametreler görünüyor.",
            _ => throw new InvalidOperationException(status.ToString()),
        };

        _diagrams = BuildDiagrams(manual);
        _registers = BuildRegisters(manual);
        _faults = [new(null, [.. manual.Faults.Select(f => new ManualFaultRow(f))])];
        Faults.IsVisible = manual.Faults.Count > 0;
        if (SelectedPage is { IsVisible: false }) Select(Parameters);
        Activate(null); // Filter ilk grubu etkinleştirir
    }

    private static List<Section> BuildDiagrams(DriveManual m)
    {
        var sections = new List<Section>
        {
            m.Diagrams.Count > 0
                ? new(null, [.. m.Diagrams.Select(d => new ManualDiagramRow(d))])
                : new(new ManualHeadingRow("Bağlantı şekilleri", "Bu serinin bağlantı şekilleri henüz eklenmedi"), []),
        };
        foreach (var (section, title) in new[]
        {
            (TerminalSection.Power, "Güç klemensleri"), (TerminalSection.Control, "Kumanda klemensleri"), (TerminalSection.Communication, "Haberleşme klemensleri"),
        })
        {
            AddTable(sections, title, m.Terminals.Where(t => t.Section == section).Select(t => new ManualTerminalRow(t)));
        }
        return sections;
    }

    private static List<Section> BuildRegisters(DriveManual m)
    {
        var sections = new List<Section>();
        if (!string.IsNullOrWhiteSpace(m.Addressing)) sections.Add(new(new ManualHeadingRow("Adresleme", m.Addressing), []));
        foreach (var (section, title) in new[]
        {
            (RegisterSection.Command, "Komut register’ları"), (RegisterSection.Monitor, "İzleme register’ları"), (RegisterSection.Fault, "Arıza register’ları"),
        })
        {
            AddTable(sections, title, m.Registers.Where(r => r.Section == section).Select(r => new ManualRegisterRow(r)));
        }
        AddTable(sections, "Parametre adresleri", m.Groups.SelectMany(g => g.Parameters).Where(p => p.Address is not null).Select(p => new ManualAddressRow(p)));
        if (sections.All(s => s.Items.Count == 0)) sections.Add(new(new ManualHeadingRow("Register adresleri", "Bu serinin register adresleri henüz eklenmedi"), []));
        return sections;
    }

    private static void AddTable(List<Section> sections, string title, IEnumerable<ManualRow> rows)
    {
        var items = rows.ToList();
        if (items.Count > 0) sections.Add(new(new ManualHeadingRow(title), items));
    }

    private void Filter()
    {
        if (_manual is null) return;
        var query = CleanQuery;
        FilterParameters(query);
        FilterSections(Diagrams, _diagrams, query);
        FilterSections(Registers, _registers, query);
        FilterSections(Faults, _faults, query);
    }

    private void FilterParameters(string query)
    {
        // Aramada kod eşleşmesi önce gelir: grup sırası ilk sonucun sırasıdır
        var found = query.Length == 0 && !OnlySetup
            ? _manual!.Groups.Select(g => (Group: _groupRows[g.Code], Rows: g.Parameters.Select(p => _parameterRows[p.Code]).ToList())).ToList()
            : [.. ManualSearch.Find(_manual!, query).Select(h => _parameterRows[h.Parameter.Code])
                .Where(r => !OnlySetup || r.SetupText.Length > 0)
                .GroupBy(r => r.Group).Select(g => (Group: g.Key, Rows: g.ToList()))];
        var rows = new List<ManualRow>();
        foreach (var (group, items) in found)
        {
            group.Count = items.Count;
            rows.Add(group);
            rows.AddRange(items);
        }
        var groups = found.Select(f => f.Group).ToList();
        if (!Groups.SequenceEqual(groups)) Groups = groups;
        Parameters.Set(rows, found.Sum(f => f.Rows.Count), query, OnlySetup);
        if (ActiveGroup is null || !groups.Contains(ActiveGroup)) Activate(groups.FirstOrDefault());
    }

    private static void FilterSections(ManualPageViewModel page, IReadOnlyList<Section> sections, string query)
    {
        var (rows, count) = Pick(r => query.Length == 0 || r.Matches(query));
        // Adresler ondalık da görünür; onaltılık olarak bulunamayan sayı ondalık aranır
        if (count == 0 && ushort.TryParse(query, NumberStyles.None, CultureInfo.InvariantCulture, out var number))
        {
            (rows, count) = Pick(r => r is ManualAddressedRow a && a.Number == number);
        }
        page.Set(rows, count, query, onlySetup: false);

        (List<ManualRow> Rows, int Count) Pick(Func<ManualRow, bool> match)
        {
            var picked = new List<ManualRow>();
            var total = 0;
            foreach (var s in sections)
            {
                var items = s.Items.Where(match).ToList();
                if (items.Count == 0 && (query.Length > 0 || s.Items.Count > 0)) continue;
                if (s.Heading is not null) picked.Add(s.Heading);
                picked.AddRange(items);
                total += items.Count;
            }
            return (picked, total);
        }
    }
}
