using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MyG.DriveAssistant.Core.Drives;
using MyG.DriveAssistant.Core.Link;
using MyG.DriveAssistant.Core.Modbus;

namespace MyG.DriveAssistant.ViewModels;

public sealed record PortChoice(string? Port, string Display)
{
    public static readonly PortChoice Simulation = new(null, "Simülasyon (sürücü yokken dene)");
    public bool IsSimulation => Port is null;
}

/// <summary>Arayüzün dış dünyası: port, dosya, onay penceresi. Testlerde sahtesi verilir.</summary>
public interface IDriveLinkHost
{
    Task<IReadOnlyList<PortChoice>> GetPortsAsync();
    /// <param name="lost">Port kendiliğinden koparsa çağrılır (arayüz iş parçacığında).</param>
    Task<DriveLine> OpenAsync(string port, ScanCombo combo, Action<string> lost);
    /// <summary>Yedeği yazar, dosya yolunu döndürür.</summary>
    string SaveBackup(DriveBackup backup);
    /// <summary>Yedek dosyası seçtirir ve içeriğini (JSON) verir; vazgeçilirse null.</summary>
    Task<string?> OpenBackupAsync();
    Task<bool> ConfirmAsync(string title, string text);
    void Log(string text, bool error);
}

/// <summary>Sürücüye bağlan → yedekle ve karşılaştır → yaz → geri al. WPF türü kullanmaz.</summary>
public sealed partial class DriveLinkViewModel : ObservableObject
{
    private readonly WizardViewModel _wizard;
    private readonly IDriveLinkHost _host;
    private readonly string _version;
    private readonly Dictionary<string, ushort> _current = new(StringComparer.Ordinal);
    private readonly Dictionary<string, ushort> _original = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> _failures = new(StringComparer.Ordinal);
    private readonly HashSet<string> _written = new(StringComparer.Ordinal);
    private CancellationTokenSource? _cts;
    private IRegisterLink? _link;
    private DriveLine? _line;
    private DriveProfile? _drive;
    private string _lineText = "";
    private string? _port;
    private LineSetting? _setting;
    private SimulatedDrive? _simulation;
    private bool _compared;
    private DriveComparison? _comparison;

    public DriveLinkViewModel(WizardViewModel wizard, IDriveLinkHost host, string version = "")
    {
        _version = version;
        ArgumentNullException.ThrowIfNull(wizard);
        ArgumentNullException.ThrowIfNull(host);
        _wizard = wizard;
        _host = host;
        Ports = [PortChoice.Simulation];
        wizard.PropertyChanged += async (_, e) =>
        {
            if (e.PropertyName == nameof(WizardViewModel.Rows)) Apply();
            if (e.PropertyName == nameof(WizardViewModel.SelectedDrive))
            {
                IsSupported = _wizard.SelectedDrive?.SupportsLink ?? true;
                UpdateVerification();
                if (_link is not null) await CloseAsync("Sürücü serisi değişti; bağlantı kesildi.");
            }
        };
    }

    [ObservableProperty] public partial IReadOnlyList<PortChoice> Ports { get; private set; }
    [ObservableProperty][NotifyCanExecuteChangedFor(nameof(ConnectCommand))] public partial PortChoice? SelectedPort { get; set; }
    [ObservableProperty] public partial bool IsSupported { get; private set; } = true;
    [ObservableProperty] public partial bool IsConnected { get; private set; }
    [ObservableProperty] public partial bool IsSimulated { get; private set; }
    [ObservableProperty] public partial bool IsBusy { get; private set; }
    [ObservableProperty] public partial string Status { get; private set; } = "Bağlı değil";
    [ObservableProperty] public partial string BackupText { get; private set; } = "";
    [ObservableProperty] public partial IReadOnlyList<PlanMessage> Messages { get; private set; } = [];
    [ObservableProperty] public partial string WriteText { get; private set; } = "Farkları yaz";
    [ObservableProperty] public partial string LineText { get; private set; } = "";
    [ObservableProperty] public partial bool HasLineChange { get; private set; }
    [ObservableProperty] public partial string PanelText { get; private set; } = "";

    /// <summary>Seçili seri sahada ya da bu PC'de denenmemişse tek satırlık uyarı; denenmişse boş.</summary>
    [ObservableProperty] public partial string UnverifiedWarning { get; private set; } = "";

    /// <summary>Gerçek sürücüye hatasız yazılıp geri okunduktan sonra "Bu seri çalıştı" düğmesi görünür.</summary>
    [ObservableProperty][NotifyCanExecuteChangedFor(nameof(MarkWorkedCommand))] public partial bool CanMarkWorked { get; private set; }

    private void UpdateVerification()
    {
        var drive = _wizard.SelectedDrive;
        UnverifiedWarning = drive is not null && !_wizard.BadgeFor(drive).IsVerified
            ? "Bu seri kılavuzdan hazırlandı, gerçek sürücüde denenmedi: yazmadan önce yedeği kontrol et, değerleri panelden de doğrula."
            : "";
        CanMarkWorked = false;
    }

    [RelayCommand(CanExecute = nameof(CanMarkWorked))]
    private void MarkWorked()
    {
        if (_drive is not { } drive) return;
        try
        {
            _wizard.MarkVerified(drive, _version);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Status = $"Doğrulama kaydedilemedi: {ex.Message}";
            _host.Log(Status, error: true);
            return;
        }
        _host.Log($"{drive}: bu bilgisayarda doğrulandı olarak işaretlendi.", error: false);
        UpdateVerification();
    }

    /// <summary>Teknisyenin beyanı: start girişleri açık, makine çevresi boş. Her yazmadan sonra yeniden istenir.</summary>
    [ObservableProperty][NotifyCanExecuteChangedFor(nameof(WriteCommand), nameof(UndoCommand), nameof(ChangeLineCommand), nameof(RestoreCommand))] public partial bool IsSafe { get; set; }

    [RelayCommand]
    public async Task RefreshPortsAsync()
    {
        IReadOnlyList<PortChoice> found = [.. await _host.GetPortsAsync(), PortChoice.Simulation];
        var keep = SelectedPort; // tarama sürerken seçim değişmiş olabilir
        SelectedPort = null; // aynı değer yeniden atanınca ComboBox boş kalmasın
        Ports = found;
        SelectedPort = Ports.FirstOrDefault(p => p == keep) ?? Ports.FirstOrDefault(p => !p.IsSimulation);
    }

    private bool CanConnect() => !IsBusy && !IsConnected && SelectedPort is not null && _wizard.SelectedDrive is { SupportsLink: true };

    [RelayCommand(CanExecute = nameof(CanConnect))]
    private Task ConnectAsync() => RunAsync(async ct =>
    {
        var drive = _wizard.SelectedDrive!;
        var port = SelectedPort!;
        if (port.IsSimulation)
        {
            _setting = new LineSetting(DriveFinder.ParseFactory(drive.Communication.FactoryDefault) ?? DriveFinder.Combo(19200, "8E1", ascii: false), Math.Max((byte)1, drive.Communication.FactorySlave));
            _simulation = new SimulatedDrive(drive, _wizard.Motor.Current > 0 ? _wizard.Motor.Current * 1.25m : 5) { DelayMs = 15, Line = _setting };
            _link = _simulation.Connect(_setting);
            _lineText = $"simülasyon · {_setting}";
        }
        else
        {
            var (preferred, slave) = PreferredLine();
            var combos = DriveFinder.Combos(drive, preferred);
            var found = await DriveFinder.FindAsync(drive, combos, DriveFinder.Slaves(drive, slave),
                c => _host.OpenAsync(port.Port!, c, OnLost), (i, c) => Status = $"Aranıyor {i + 1} / {combos.Count}: {c}", ct);
            if (found is null)
            {
                Status = "Sürücü bulunamadı. A/B uçlarını ters çevirip dene; PLC’yi hattan çıkar. Fabrika ayarında haberleşme kapalı olan seride önce haberleşme parametrelerini panelden gir.";
                return;
            }
            _line = found.Line;
            _link = new ModbusRegisterLink(found.Line, found.Slave);
            _port = port.Port;
            _setting = new LineSetting(found.Line.Combo, found.Slave);
            _lineText = $"{port.Port} · {_setting}";
        }
        _drive = drive;
        IsSimulated = port.IsSimulation;
        IsConnected = true;
        UpdateVerification();
        Status = $"Bağlı: {_lineText}";
        _host.Log($"{drive}: {_lineText}", error: false);
    });

    [RelayCommand]
    private void Cancel() => _cts?.Cancel();

    [RelayCommand]
    private Task DisconnectAsync() => CloseAsync("Bağlantı kesildi.");

    private bool CanCompare() => !IsBusy && IsConnected;

    [RelayCommand(CanExecute = nameof(CanCompare))]
    private Task CompareAsync() => RunAsync(async ct =>
    {
        var backup = await DriveTuner.BackupAsync(_link!, _drive!, _lineText, IsSimulated, (i, n) => Status = $"Okunuyor {i + 1} / {n}", ct);
        // Yedek diske yazılamazsa yazma adımı açılmaz
        BackupText = $"Yedek: {_host.SaveBackup(backup)}";
        _current.Clear();
        _original.Clear();
        _failures.Clear();
        _written.Clear();
        foreach (var e in backup.Entries.Where(e => e.Raw is not null)) _current[e.Code] = _original[e.Code] = e.Raw!.Value;
        _compared = true;
        Status = $"Bağlı: {_lineText}";
        Apply();
    });

    private IReadOnlyList<DriveChange> Pending => _comparison is { Blocked: false } c ? [.. c.Changes.Where(x => x.State == ChangeState.Different)] : [];

    private bool CanWrite() => !IsBusy && IsConnected && IsSafe && Pending.Count > 0;

    [RelayCommand(CanExecute = nameof(CanWrite))]
    private Task WriteAsync()
    {
        var pending = Pending;
        var text = string.Join(Environment.NewLine, pending.Select(c => $"{c.Item.Code}  {c.CurrentText} → {c.Item.ValueText}   {c.Item.Name}"));
        return WriteStepsAsync("Yazılacak farklar", text, [.. pending.Select(c => new WriteStep(c.Item.Parameter, c.Item.Raw))], markable: true);
    }

    private bool CanUndo() => !IsBusy && IsConnected && IsSafe && _written.Count > 0;

    /// <summary>Bu oturumda yazılanları yedekteki değerlere döndürür.</summary>
    [RelayCommand(CanExecute = nameof(CanUndo))]
    private Task UndoAsync()
    {
        var items = _drive!.Parameters.Where(p => _written.Contains(p.Code) && _original.ContainsKey(p.Code))
            .OrderBy(p => p.Role == "runSource" ? 1 : 0).ToList();
        var text = string.Join(Environment.NewLine, items.Select(p => $"{p.Code} → {p.Format(p.FromRaw(_original[p.Code]))}   {p.Name}"));
        return WriteStepsAsync("Yedekteki değerlere dön", text, [.. items.Select(p => new WriteStep(p, _original[p.Code]))]);
    }

    private bool CanRestore() => !IsBusy && IsConnected && IsSafe && _comparison is { Blocked: false };

    /// <summary>Seçilen yedek dosyasını sürücüye yükler: eski ayara dönme ya da aynı seri ve güçte başka sürücüye kopyalama.</summary>
    [RelayCommand(CanExecute = nameof(CanRestore))]
    private async Task RestoreAsync()
    {
        IReadOnlyList<WriteStep> steps;
        DriveBackup backup;
        try
        {
            if (await _host.OpenBackupAsync() is not { } json) return;
            if (!CanRestore()) return; // dosya seçilirken bağlantı kopmuş olabilir
            backup = DriveBackup.FromJson(json);
            steps = DriveTuner.RestoreSteps(_drive!, backup, _current, IsSimulated);
        }
        catch (Exception ex) when (ex is FormatException or System.Text.Json.JsonException or IOException or UnauthorizedAccessException)
        {
            Status = ex is System.Text.Json.JsonException ? "Dosya okunamadı: MyG Drive Assistant yedeği (.json) seç." : ex.Message;
            return;
        }
        if (steps.Count == 0)
        {
            Status = "Sürücüdeki değerler yedekle aynı; yazılacak bir şey yok.";
            return;
        }
        var text = string.Join(Environment.NewLine, steps.Select(s => $"{s.Parameter.Code}  {Shown(s.Parameter, _current[s.Parameter.Code])} → {Shown(s.Parameter, s.Raw)}   {s.Parameter.Name}"));
        if (_drive!.ParameterByRole("ratedCurrent") is null)
        {
            text += $"{Environment.NewLine}{Environment.NewLine}Bu seride sürücü gücü okunamıyor: yedeğin alındığı sürücüyle aynı güçte olduğunu etiketten kontrol et.";
        }
        await WriteStepsAsync($"Yedekten yükle ({backup.Time:dd.MM.yyyy HH:mm})", text, steps, markable: true);

        static string Shown(DriveParameter p, ushort raw) => p.Format(p.FromRaw(raw));
    }

    /// <summary>Onay alınır; beklerken bağlantı kopmuş ya da işlem iptal edilmişse onay geçersizdir.</summary>
    private async Task<bool> ConfirmedAsync(string title, string text, CancellationToken ct) =>
        await _host.ConfirmAsync(title, text) && !ct.IsCancellationRequested && IsConnected;

    private Task WriteStepsAsync(string title, string text, IReadOnlyList<WriteStep> steps, bool markable = false) => RunAsync(async ct =>
    {
        CanMarkWorked = false;
        if (!await ConfirmedAsync(title, $"{_drive}{(IsSimulated ? " (simülasyon)" : "")}{Environment.NewLine}{Environment.NewLine}{text}{Environment.NewLine}{Environment.NewLine}Bu {steps.Count} değer sürücüye yazılsın mı?", ct)) return;
        var n = 0;
        var bad = 0;
        try
        {
            await DriveTuner.WriteAsync(_link!, _drive!, steps, o =>
            {
                n++;
                Status = $"Yazılıyor {n} / {steps.Count}: {o.Parameter.Code}";
                if (o.Result != WriteResult.Skipped) _written.Add(o.Parameter.Code);
                if (o.ReadBack is { } raw) _current[o.Parameter.Code] = raw;
                if (o.Result == WriteResult.Verified)
                {
                    _failures.Remove(o.Parameter.Code);
                }
                else
                {
                    bad++;
                    _failures[o.Parameter.Code] = o.Detail ?? "yazılamadı";
                    _host.Log($"{o.Parameter.Code}: {o.Detail}", error: true);
                }
            }, ct);
            Status = bad == 0
                ? $"{steps.Count} değer yazıldı, geri okunup doğrulandı."
                : $"{steps.Count - bad} değer doğrulandı, {bad} değer yazılamadı. Kırmızı satırları panelden kontrol et.";
            if (steps.Any(s => s.Parameter.Role is "commTimeout" or "commTimeoutMs" or "commFaultAction"))
            {
                Status += " Bağlantıyı kesince sürücü haberleşme arızası verebilir; PLC bağlanınca reset ver.";
            }
            _host.Log($"{_drive}: {Status}", error: bad > 0);
            // Simülasyon sürücüyü doğrulamaz; zaten doğrulanmış seri için düğme gerekmez
            CanMarkWorked = markable && bad == 0 && !IsSimulated && steps.Count > 0 && !_wizard.BadgeFor(_drive!).IsVerified;
        }
        finally
        {
            IsSafe = false;
            Apply();
        }
    });

    private IReadOnlyList<DriveChange> LineChanges => _comparison is { Blocked: false } c ? [.. c.Changes.Where(x => x.State == ChangeState.LineChange)] : [];

    private LineSetting? TargetLine => _setting is null || LineChanges.Count == 0
        ? null
        : LineChanges.Aggregate(_setting, (line, c) => line.With(c.Item.Parameter, c.Item.Raw));

    // Önce öteki parametreler: yeni ayarda bağlantı kurulamazsa eksik kalan yalnız hat ayarı olsun
    private bool CanChangeLine() => !IsBusy && IsConnected && IsSafe && Pending.Count == 0 && LineChanges.Count > 0;

    /// <summary>Haberleşme ayarını sürücüye yazar ve yeni ayarla yeniden bağlanır.</summary>
    [RelayCommand(CanExecute = nameof(CanChangeLine))]
    private Task ChangeLineAsync() => RunAsync(async ct =>
    {
        var changes = LineChanges;
        var target = TargetLine!;
        var text = string.Join(Environment.NewLine, changes.Select(c => $"{c.Item.Code}  {c.CurrentText} → {c.Item.ValueText}   {c.Item.Meaning}"));
        if (!await ConfirmedAsync("Haberleşme ayarını değiştir", $"{_drive}{(IsSimulated ? " (simülasyon)" : "")}{Environment.NewLine}{Environment.NewLine}{text}{Environment.NewLine}{Environment.NewLine}Şimdiki: {_setting}{Environment.NewLine}Yeni: {target}{Environment.NewLine}{Environment.NewLine}Ayar yazılıp yeni ayarla yeniden bağlanılsın mı?", ct)) return;
        var changer = new LineChanger(_drive!, ConnectLineAsync);
        try
        {
            _setting = await changer.ChangeAsync(_setting!, [.. changes.Select(c => new WriteStep(c.Item.Parameter, c.Item.Raw))],
                s => Status = s, (p, raw) => _current[p.Code] = raw, ct);
        }
        catch (Exception ex) when (ex is DriveLineException or DriveRejectedException or OperationCanceledException or IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            // Hattın hangi ayarda kaldığı belli değil; yarım bağlantıyla devam edilmez
            _host.Log($"{_drive}: haberleşme ayarı: {ex.Message}", error: true);
            await CloseAsync(ex is OperationCanceledException ? "Durduruldu. Sürücünün enerjisini kesip ver, sonra “Bul ve bağlan” de." : ex.Message);
            return;
        }
        _lineText = IsSimulated ? $"simülasyon · {_setting}" : $"{_port} · {_setting}";
        IsSafe = false;
        Status = $"Yeni ayarla bağlandı: {_lineText}";
        _host.Log($"{_drive}: {Status}", error: false);
        Apply();
    });

    /// <summary>Portu verilen ayarla yeniden açar. Aynı ayarda açık olan port kapatılmaz.</summary>
    private async Task<IRegisterLink> ConnectLineAsync(LineSetting setting)
    {
        if (_simulation is { } sim) return _link = sim.Connect(setting);
        if (_line?.Combo != setting.Combo)
        {
            var old = _line;
            _line = null;
            if (old is not null) await old.DisposeAsync();
            _line = await _host.OpenAsync(_port!, setting.Combo, OnLost);
        }
        return _link = new ModbusRegisterLink(_line!, setting.Slave);
    }

    /// <summary>Uzun işlemlerin ortak çerçevesi: tek seferde bir işlem, iptal, hatayı durum satırına yazma.</summary>
    private async Task RunAsync(Func<CancellationToken, Task> work)
    {
        if (IsBusy) return;
        using var cts = new CancellationTokenSource();
        _cts = cts;
        SetBusy(true);
        try
        {
            await work(cts.Token);
        }
        catch (OperationCanceledException)
        {
            Status = "Durduruldu.";
        }
        catch (Exception ex) when (ex is DriveLineException or DriveRejectedException or IOException or UnauthorizedAccessException or InvalidOperationException or ArgumentException)
        {
            Status = ex.Message;
            _host.Log(ex.Message, error: true);
        }
        finally
        {
            _cts = null;
            SetBusy(false);
        }
    }

    private void SetBusy(bool busy)
    {
        IsBusy = busy;
        NotifyCommands();
    }

    private void NotifyCommands()
    {
        ConnectCommand.NotifyCanExecuteChanged();
        CompareCommand.NotifyCanExecuteChanged();
        WriteCommand.NotifyCanExecuteChanged();
        UndoCommand.NotifyCanExecuteChanged();
        ChangeLineCommand.NotifyCanExecuteChanged();
        RestoreCommand.NotifyCanExecuteChanged();
    }

    /// <summary>Tarifteki adres / hız / format varsa taramaya onunla başlanır.</summary>
    private (ScanCombo? Combo, byte? Slave) PreferredLine()
    {
        string? Get(string key) => _wizard.Inputs.FirstOrDefault(i => i.Key == key)?.Value;
        var combo = Get("format") is ['r', 't', 'u', '-', .. { Length: 3 } format] && int.TryParse(Get("baud"), out var baud) ? DriveFinder.Combo(baud, format, ascii: false) : null;
        return (combo, byte.TryParse(Get("slave"), out var slave) ? slave : null);
    }

    private async void OnLost(string reason) => await CloseAsync($"Bağlantı koptu: {reason}");

    public async Task CloseAsync(string status = "Bağlı değil")
    {
        if (_cts is { } cts) await cts.CancelAsync();
        var line = _line;
        _line = null;
        _link = null;
        _simulation = null;
        _setting = null;
        _compared = false;
        _comparison = null;
        _written.Clear();
        _failures.Clear();
        IsConnected = false;
        CanMarkWorked = false;
        IsSafe = false;
        BackupText = "";
        Status = status;
        Apply();
        if (line is not null) await line.DisposeAsync();
    }

    /// <summary>Karşılaştırmayı satırlara işler. Plan değişince de çağrılır; eski karşılaştırma ekranda kalmaz.</summary>
    private void Apply()
    {
        _comparison = _compared && _wizard.Plan is { HasErrors: false } plan && plan.Drive == _drive ? DriveTuner.Compare(plan, _current) : null;
        var byCode = _comparison?.Changes.ToDictionary(c => c.Item.Code, StringComparer.Ordinal);
        foreach (var row in _wizard.Rows)
        {
            if (byCode is null || !byCode.TryGetValue(row.Item.Code, out var c))
            {
                // Bağlantı kapansa da doğrulanmış satır doğrulanmış kalır (rapor için)
                if (!row.IsVerified) (row.CurrentText, row.LinkState) = ("", "");
                continue;
            }
            row.CurrentText = c.CurrentText;
            row.IsFailed = _failures.ContainsKey(c.Item.Code);
            row.IsVerified = c.State == ChangeState.Same && !IsSimulated;
            row.LinkState = _failures.TryGetValue(c.Item.Code, out var why) ? why : c.State switch
            {
                ChangeState.Same => IsSimulated ? "aynı (simülasyon)" : "doğrulandı",
                ChangeState.Different => "yazılacak",
                ChangeState.LineChange => "4. adımda",
                ChangeState.PanelOnly => "panelden gir",
                _ => "okunamadı",
            };
            if (row.IsVerified) row.IsDone = true;
        }
        Messages = _comparison?.Messages ?? [];
        WriteText = Pending.Count > 0 ? $"Farkları yaz ({Pending.Count})" : "Farkları yaz";
        HasLineChange = TargetLine is not null;
        LineText = TargetLine is { } line ? $"Haberleşme: {_setting} → {line}. Önce farklar yazılır, sonra ayar değişir ve program yeni ayarla bağlanır." : "";
        var panel = _comparison?.Changes.Where(c => c.State == ChangeState.PanelOnly).Select(c => c.Item.Code).ToList() ?? [];
        PanelText = panel.Count == 0 ? "" : $"En son panelden gir: {string.Join(", ", panel)}. Bunlar çalışma modunu değiştirdiği için haberleşmeden yazılmaz.";
        NotifyCommands();
    }
}
