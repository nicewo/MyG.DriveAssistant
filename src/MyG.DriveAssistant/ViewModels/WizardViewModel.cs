using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MyG.DriveAssistant.Core.Drives;

namespace MyG.DriveAssistant.ViewModels;

/// <summary>Tarif girişi (sayı / seçim / evet-hayır). Değer her zaman metin olarak tutulur.</summary>
public sealed partial class RecipeInputViewModel : ObservableObject
{
    private readonly Action _changed;
    private bool _quiet;

    public RecipeInputViewModel(RecipeInput input, string value, Action changed)
    {
        Input = input;
        _changed = changed;
        SetDefault(value);
    }

    public RecipeInput Input { get; }
    public string Key => Input.Key;
    public string Label => string.IsNullOrEmpty(Input.Unit) ? Input.Label : $"{Input.Label} ({Input.Unit})";
    public string Help => Input.Help ?? "";
    public bool HasHelp => Input.Help is not null;
    public bool IsNumber => Input.Kind == InputKind.Number;
    public bool IsChoice => Input.Kind == InputKind.Choice;
    public bool IsBool => Input.Kind == InputKind.Bool;

    /// <summary>Seçili sürücüde geçerli seçenekler.</summary>
    [ObservableProperty] public partial IReadOnlyList<InputOption> Options { get; private set; } = [];

    public void SetOptions(IReadOnlyList<InputOption> options)
    {
        if (Options.SequenceEqual(options)) return;
        var value = Value;
        _quiet = true;
        Options = options; // ComboBox, listede olmayan değeri boşaltabilir
        Value = options.Any(o => o.Key == value) ? value : options.FirstOrDefault()?.Key ?? "";
        _quiet = false;
    }

    /// <summary>Kullanıcı elle değiştirdi: motor etiketi değişince üzerine yazılmaz.</summary>
    public bool IsTouched { get; private set; }

    /// <summary>Koşulu sağlanmayan giriş gizlenir (denetim kapalıyken bekleme süresi).</summary>
    [ObservableProperty] public partial bool IsVisible { get; set; } = true;

    [ObservableProperty] public partial string Value { get; set; } = "";

    public bool Flag
    {
        get => Value == "true";
        set => Value = value ? "true" : "false";
    }

    public void SetDefault(string value)
    {
        _quiet = true;
        Value = value;
        _quiet = false;
    }

    partial void OnValueChanged(string value)
    {
        // ComboBox seçenek listesi değişirken null gönderebilir
        if (value is null) return;
        OnPropertyChanged(nameof(Flag));
        if (_quiet) return;
        IsTouched = true;
        _changed();
    }
}

/// <summary>Panelden girilecek parametre satırı; teknisyen girdikçe işaretler.</summary>
public sealed partial class PlanRowViewModel(PlanItem item, bool done, Action changed) : ObservableObject
{
    public PlanItem Item { get; } = item;
    [ObservableProperty] public partial bool IsDone { get; set; } = done;

    /// <summary>Sürücüdeki değer ve durum; bağlı değilken boş.</summary>
    [ObservableProperty] public partial string CurrentText { get; set; } = "";
    [ObservableProperty] public partial string LinkState { get; set; } = "";
    [ObservableProperty] public partial bool IsVerified { get; set; }
    [ObservableProperty] public partial bool IsFailed { get; set; }

    partial void OnIsDoneChanged(bool value) => changed();
}

/// <summary>
/// Sihirbazın durumu. Her değişiklikte plan baştan hesaplanır; eski plan ekranda kalmaz.
/// WPF türü kullanmaz (testlerde de derlenir).
/// </summary>
public sealed partial class WizardViewModel : ObservableObject
{
    private bool _rebuilding;

    public WizardViewModel(DriveCatalog catalog, VerificationStore? verifications = null)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        Verifications = verifications ?? new VerificationStore();
        Drives = catalog.Drives;
        Recipes = catalog.Recipes;
        Brands = [.. Drives.Select(d => d.Brand).Distinct()];
        SelectedBrand = Brands.Contains("Delta") ? "Delta" : Brands.FirstOrDefault();
        Rebuild();
    }

    /// <summary>"Bu seri çalıştı" kayıtları (bu bilgisayar).</summary>
    public VerificationStore Verifications { get; }

    /// <summary>Seçili serinin rozeti; seçim yoksa null.</summary>
    [ObservableProperty] public partial DriveBadge? SelectedDriveBadge { get; private set; }

    public DriveBadge BadgeFor(DriveProfile drive) => DriveBadge.Of(drive, Verifications);

    /// <summary>Bu seriyi bu bilgisayarda doğrulanmış olarak kaydeder. Dosya yazılamazsa IOException atar.</summary>
    public void MarkVerified(DriveProfile drive, string version)
    {
        Verifications.Add(drive.Id, version, DateOnly.FromDateTime(DateTime.Now));
        if (SelectedDrive == drive) SelectedDriveBadge = BadgeFor(drive);
    }

    public IReadOnlyList<DriveProfile> Drives { get; }
    public IReadOnlyList<Recipe> Recipes { get; }
    public ObservableCollection<RecipeInputViewModel> Inputs { get; } = [];

    /// <summary>Plan değişti (durum hapı için).</summary>
    public event Action? Changed;

    // 1 — sürücü
    public IReadOnlyList<string> Brands { get; }
    [ObservableProperty] public partial string? SelectedBrand { get; set; }
    [ObservableProperty] public partial IReadOnlyList<DriveProfile> BrandDrives { get; private set; } = [];
    [ObservableProperty] public partial DriveProfile? SelectedDrive { get; set; }
    [ObservableProperty] public partial IReadOnlyList<VoltageClass> Supplies { get; private set; } = [];
    [ObservableProperty] public partial VoltageClass? SelectedSupply { get; set; }

    // 2 — tarif
    [ObservableProperty] public partial Recipe? SelectedRecipe { get; set; }

    // 3 — motor etiketi: varsayılanla dolu gelir, kullanıcı değiştirmedikçe besleme sınıfını izler
    private const string DefaultPower = "0,75";
    private const string DefaultFrequency = "50";
    private const string DefaultSpeed = "1410";
    private bool _settingDefaults;
    private bool _motorEdited;
    private bool _motorFromFile;

    [ObservableProperty] public partial string MotorPower { get; set; } = DefaultPower;
    [ObservableProperty] public partial string MotorVoltage { get; set; } = "400";
    [ObservableProperty] public partial string MotorCurrent { get; set; } = "1,9";
    [ObservableProperty] public partial string MotorFrequency { get; set; } = DefaultFrequency;
    [ObservableProperty] public partial string MotorSpeed { get; set; } = DefaultSpeed;
    [ObservableProperty] public partial bool IsDefaultMotor { get; private set; }
    [ObservableProperty] public partial string DefaultMotorWarning { get; private set; } = "";
    [ObservableProperty] public partial bool ForcedCooling { get; set; }
    [ObservableProperty] public partial string MotorSummary { get; private set; } = "";

    // 4–6 — sonuç
    [ObservableProperty] public partial SetupPlan? Plan { get; private set; }
    [ObservableProperty] public partial bool IsReady { get; private set; }
    [ObservableProperty] public partial bool HasRegisters { get; private set; }
    [ObservableProperty] public partial IReadOnlyList<PlanMessage> Problems { get; private set; } = [];
    [ObservableProperty] public partial IReadOnlyList<PlanMessage> Advice { get; private set; } = [];
    [ObservableProperty] public partial IReadOnlyList<PlanRowViewModel> Rows { get; private set; } = [];
    [ObservableProperty] public partial string ProgressText { get; private set; } = "";

    [ObservableProperty] public partial string Customer { get; set; } = "";
    [ObservableProperty] public partial string Machine { get; set; } = "";
    [ObservableProperty] public partial string DriveSerial { get; set; } = "";
    [ObservableProperty] public partial string Technician { get; set; } = "";

    public MotorNameplate Motor => new()
    {
        Power = Number(MotorPower),
        Voltage = Number(MotorVoltage),
        Current = Number(MotorCurrent),
        Frequency = Number(MotorFrequency),
        Speed = Number(MotorSpeed),
        ForcedCooling = ForcedCooling,
    };

    public ReportInfo ReportInfo => new(Customer, Machine, DriveSerial, Technician, DateTime.Now);
    public IReadOnlySet<string> DoneCodes => Rows.Where(r => r.IsDone).Select(r => r.Item.Code).ToHashSet(StringComparer.Ordinal);

    public IReadOnlySet<string> VerifiedCodes => Rows.Where(r => r.IsVerified).Select(r => r.Item.Code).ToHashSet(StringComparer.Ordinal);

    /// <summary>Panoya: "00-20 = 2   Frekans komut kaynağı (Analog giriş)".</summary>
    public string ListAsText() => Plan is null ? "" : string.Join(Environment.NewLine,
        Plan.Items.Select(i => $"{i.Code} = {i.ValueText}   {i.Name}{(i.Meaning.Length > 0 ? $" ({i.Meaning})" : "")}").Prepend($"{Plan.Drive} — {Plan.Recipe.Name}"));

    /// <summary>Ekrandaki girişler ve işaretler; "sürücüde doğrulandı" bilgisi alınmaz.</summary>
    public SetupFile ToSetupFile() => new()
    {
        Schema = SetupFile.CurrentSchema,
        DriveId = SelectedDrive?.Id ?? "",
        SupplyId = SelectedSupply?.Id ?? "",
        RecipeId = SelectedRecipe?.Id ?? "",
        MotorPower = MotorPower,
        MotorVoltage = MotorVoltage,
        MotorCurrent = MotorCurrent,
        MotorFrequency = MotorFrequency,
        MotorSpeed = MotorSpeed,
        ForcedCooling = ForcedCooling,
        Inputs = Inputs.ToDictionary(i => i.Key, i => i.Value, StringComparer.Ordinal),
        Customer = Customer,
        Machine = Machine,
        DriveSerial = DriveSerial,
        Technician = Technician,
        Done = [.. Rows.Where(r => r.IsDone).Select(r => new SetupMark(r.Item.Code, r.Item.Value))],
    };

    /// <summary>
    /// Dosyayı ekrana yükler. Plan yeniden hesaplanır; işaret yalnız kod ve değer aynıysa gelir.
    /// Dosya bu programla açılamıyorsa hiçbir şeyi değiştirmeden <see cref="FormatException"/> atar.
    /// </summary>
    public void Apply(SetupFile file)
    {
        ArgumentNullException.ThrowIfNull(file);
        var drive = Drives.FirstOrDefault(d => d.Id == file.DriveId)
            ?? throw new FormatException($"Dosyadaki sürücü serisi bu programda yok: \"{file.DriveId}\".");
        var supply = drive.VoltageClasses.FirstOrDefault(s => s.Id == file.SupplyId)
            ?? throw new FormatException($"Dosyadaki besleme sınıfı {drive.Brand} {drive.Series} serisinde yok: \"{file.SupplyId}\".");
        var recipe = Recipes.FirstOrDefault(r => r.Id == file.RecipeId)
            ?? throw new FormatException($"Dosyadaki uygulama bu programda yok: \"{file.RecipeId}\".");
        foreach (var input in recipe.Inputs)
        {
            if (!file.Inputs.TryGetValue(input.Key, out var v) || v.Length == 0) continue;
            var options = PlanBuilder.SupportedOptions(drive, recipe, input);
            var valid = input.Kind switch
            {
                InputKind.Choice => options.Count == 0 || options.Any(o => o.Key == v),
                InputKind.Bool => v is "true" or "false",
                _ => true,
            };
            if (!valid) throw new FormatException($"Dosyadaki \"{input.Label}\" değeri bu sürücüde geçersiz: \"{v}\".");
        }

        SelectedRecipe = null; // ekrandaki elle girişler yeni dosyaya taşınmasın
        SelectedBrand = drive.Brand;
        SelectedDrive = drive;
        SelectedSupply = supply;
        MotorPower = file.MotorPower;
        MotorVoltage = file.MotorVoltage;
        MotorCurrent = file.MotorCurrent;
        MotorFrequency = file.MotorFrequency;
        MotorSpeed = file.MotorSpeed;
        _motorEdited = _motorFromFile = true; // dosyadaki değerler kullanıcının değeridir
        ForcedCooling = file.ForcedCooling;
        SelectedRecipe = recipe;
        foreach (var i in Inputs)
        {
            // Varsayılanla aynı olan giriş "elle değiştirildi" sayılmaz
            if (file.Inputs.TryGetValue(i.Key, out var v) && v != i.Value) i.Value = v;
        }
        Customer = file.Customer;
        Machine = file.Machine;
        DriveSerial = file.DriveSerial;
        Technician = file.Technician;

        Rows = []; // önceki işaret ve doğrulamalar bu dosyaya ait değil
        Rebuild();
        var done = file.Done.Select(m => (m.Code, m.Value)).ToHashSet();
        foreach (var r in Rows) r.IsDone = done.Contains((r.Item.Code, r.Item.Value));
    }

    partial void OnSelectedBrandChanged(string? value)
    {
        BrandDrives = [.. Drives.Where(d => d.Brand == value)];
        if (SelectedDrive is { } d && d.Brand != value) SelectedDrive = null;
    }

    partial void OnSelectedDriveChanged(DriveProfile? value)
    {
        SelectedDriveBadge = value is null ? null : BadgeFor(value);
        var keep = SelectedSupply?.Id;
        Supplies = value?.VoltageClasses ?? [];
        SelectedSupply = Supplies.FirstOrDefault(s => s.Id == keep);
        FilterOptions();
        Rebuild();
    }

    partial void OnSelectedSupplyChanged(VoltageClass? value)
    {
        if (!_motorEdited) FillDefaultMotor();
        Rebuild();
    }

    /// <summary>Besleme sınıfına göre 0,75 kW motor: 400 V yıldız ya da 230 V üçgen. Sınıf yoksa 400 V.</summary>
    private (string Voltage, string Current) DefaultConnection() =>
        SelectedSupply is { MaxMotorVoltage: < 380 } ? ("230", "3,3") : ("400", "1,9");

    private void FillDefaultMotor()
    {
        var (voltage, current) = DefaultConnection();
        var rebuilding = _rebuilding;
        _rebuilding = _settingDefaults = true; // ara değerlerle plan kurulmaz, işaretler kaybolmaz
        try
        {
            MotorPower = DefaultPower;
            MotorVoltage = voltage;
            MotorCurrent = current;
            MotorFrequency = DefaultFrequency;
            MotorSpeed = DefaultSpeed;
        }
        finally
        {
            _rebuilding = rebuilding;
            _settingDefaults = false;
        }
    }

    [RelayCommand]
    private void ResetMotor()
    {
        _motorEdited = _motorFromFile = false;
        FillDefaultMotor();
        Rebuild();
    }

    private void OnMotorEdited()
    {
        if (!_settingDefaults)
        {
            _motorEdited = true;
            _motorFromFile = false;
        }
        Rebuild();
    }

    partial void OnSelectedRecipeChanged(Recipe? value)
    {
        // Tarif değişince ortak girişlere (rampa, frekans) elle yazılanlar korunur
        var old = Inputs.Where(i => i.IsTouched).ToDictionary(i => i.Key, i => i.Value, StringComparer.Ordinal);
        Inputs.Clear();
        if (value is not null)
        {
            var defaults = PlanBuilder.DefaultInputs(value, Motor);
            foreach (var i in value.Inputs)
            {
                var vm = new RecipeInputViewModel(i, defaults[i.Key], Rebuild);
                Inputs.Add(vm);
                if (old.TryGetValue(i.Key, out var v)) vm.Value = v;
            }
            FilterOptions();
        }
        Rebuild();
    }

    private void FilterOptions()
    {
        if (SelectedRecipe is not { } r) return;
        foreach (var i in Inputs) i.SetOptions(PlanBuilder.SupportedOptions(SelectedDrive, r, i.Input));
    }

    partial void OnMotorPowerChanged(string value) => OnMotorEdited();
    partial void OnMotorVoltageChanged(string value) => OnMotorEdited();
    partial void OnMotorCurrentChanged(string value) => OnMotorEdited();
    partial void OnMotorSpeedChanged(string value) => OnMotorEdited();
    partial void OnForcedCoolingChanged(bool value) => Rebuild();

    partial void OnMotorFrequencyChanged(string value)
    {
        if (SelectedRecipe is { } r)
        {
            var defaults = PlanBuilder.DefaultInputs(r, Motor);
            foreach (var i in Inputs.Where(i => !i.IsTouched)) i.SetDefault(defaults[i.Key]);
        }
        OnMotorEdited();
    }

    [RelayCommand]
    private void MarkAll()
    {
        var all = Rows.All(r => r.IsDone);
        foreach (var r in Rows) r.IsDone = !all;
    }

    private void Rebuild()
    {
        if (_rebuilding) return;
        _rebuilding = true;
        try
        {
            var motor = Motor;
            MotorSummary = motor.Poles is >= 2 and <= 20
                ? $"{motor.Poles} kutup · senkron {motor.SynchronousSpeed:0} d/dk"
                : "";

            var (voltage, current) = DefaultConnection();
            IsDefaultMotor = !_motorFromFile
                && motor.Power == Number(DefaultPower) && motor.Voltage == Number(voltage) && motor.Current == Number(current)
                && motor.Frequency == Number(DefaultFrequency) && motor.Speed == Number(DefaultSpeed);
            DefaultMotorWarning = IsDefaultMotor
                ? $"Varsayılan motor değerleri kullanılıyor (0,75 kW, {current} A). Motor farklıysa etiketten gir; akım ve termik koruma buna göre ayarlanır."
                : "";

            var values = Inputs.ToDictionary(i => i.Key, i => i.Value, StringComparer.Ordinal);
            foreach (var i in Inputs) i.IsVisible = PlanBuilder.Applies(SelectedDrive, i.Input) && PlanBuilder.IsActive(i.Input.When, values);

            var missing = new List<PlanMessage>();
            if (SelectedDrive is null) missing.Add(new(MessageLevel.Error, "1. adım: sürücü serisini seç."));
            if (SelectedDrive is not null && SelectedSupply is null) missing.Add(new(MessageLevel.Error, "1. adım: sürücünün besleme sınıfını seç."));
            if (SelectedRecipe is null) missing.Add(new(MessageLevel.Error, "2. adım: uygulamayı seç."));

            Plan = SelectedDrive is { } d && SelectedSupply is { } s && SelectedRecipe is { } r
                ? PlanBuilder.Build(d, s, r, motor, values)
                : null;
            if (Plan is not null && IsDefaultMotor)
                Plan = Plan with { Messages = [.. Plan.Messages, new(MessageLevel.Warning, DefaultMotorWarning)] };

            var messages = Plan?.Messages ?? missing;
            Problems = [.. messages.Where(m => m.Level == MessageLevel.Error)];
            Advice = [.. messages.Where(m => m.Level != MessageLevel.Error)];
            IsReady = Plan is { HasErrors: false };
            HasRegisters = IsReady && Plan!.Registers.Count > 0;

            // Değeri değişmeyen satırların işareti kalır; değişen satır yeniden girilmeli
            var verified = Rows.Where(x => x.IsVerified).Select(x => (x.Item.Code, x.Item.Value, x.Item.Parameter)).ToHashSet();
            var done = Rows.Where(x => x.IsDone).Select(x => (x.Item.Code, x.Item.Value, x.Item.Parameter)).ToHashSet();
            Rows = [.. (Plan?.Items ?? []).Select(i => new PlanRowViewModel(i, done.Contains((i.Code, i.Value, i.Parameter)), UpdateProgress) { IsVerified = verified.Contains((i.Code, i.Value, i.Parameter)) })];
        }
        finally
        {
            _rebuilding = false;
        }
        UpdateProgress();
    }

    private void UpdateProgress()
    {
        ProgressText = $"{Rows.Count(r => r.IsDone)} / {Rows.Count} girildi";
        Changed?.Invoke();
    }

    private static decimal Number(string text) => PlanBuilder.TryParseNumber(text, out var v) ? v : 0;
}
