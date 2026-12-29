using System.Diagnostics;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using MyG.DriveAssistant.Core.Drives;
using MyG.DriveAssistant.Services;

namespace MyG.DriveAssistant.ViewModels;

/// <summary>Sihirbaz adımı (sol menü).</summary>
public sealed record WizardStep(int Number, string Title, string Description);

public sealed partial class MainViewModel : ObservableObject
{
    private readonly AppLog _log;
    private readonly UpdateService _updates;

    public MainViewModel(AppLog log, UpdateService updates, IDriveLinkHost linkHost)
    {
        _log = log;
        _updates = updates;
        VersionText = $"v{_updates.CurrentVersion}";
        var catalog = DriveCatalog.LoadEmbedded();
        Wizard = new WizardViewModel(catalog, new VerificationStore(Path.Combine(AppPaths.DataFolder, VerificationStore.FileName)));
        Wizard.Changed += UpdateState;
        Manual = new ManualViewModel(Wizard, ManualCatalog.LoadEmbedded(catalog));
        Link = new DriveLinkViewModel(Wizard, linkHost, VersionText);
        SelectedStep = Steps[0];
        UpdateState();
    }

    public WizardViewModel Wizard { get; }
    public DriveLinkViewModel Link { get; }
    /// <summary>"Tüm parametreler" ekranı.</summary>
    public ManualViewModel Manual { get; }

    public IReadOnlyList<WizardStep> Steps { get; } =
    [
        new(1, "Sürücü", "Sürücü serisini ve besleme gerilimini seç"),
        new(2, "Uygulama", "Motor nereden start alacak, hızı ne belirleyecek"),
        new(3, "Motor etiketi", "Etiketteki değerleri, motorun bağlandığı yıldız/üçgen satırından gir"),
        new(4, "Bağlantılar", "Kumanda klemenslerine ne bağlanacak"),
        new(5, "Parametreler", "Panelden sırayla gir ya da RS-485 ile bağlanıp yaz"),
        new(6, "Devreye alma raporu", "Ayarlar ve bağlantılarla teslim belgesi"),
    ];

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(NextCommand), nameof(BackCommand))]
    public partial WizardStep? SelectedStep { get; set; }
    [ObservableProperty] public partial string VersionText { get; set; } = "";
    [ObservableProperty] public partial bool IsUpdateReady { get; set; }
    [ObservableProperty] public partial string UpdateText { get; set; } = "";
    [ObservableProperty] public partial string StateText { get; set; } = "Sürücü seçilmedi";
    [ObservableProperty] public partial string StateDetail { get; set; } = "1. adımdan başla";

    private void UpdateState()
    {
        StateText = Wizard.SelectedDrive?.ToString() ?? "Sürücü seçilmedi";
        StateDetail = Wizard.IsReady
            ? $"{Wizard.SelectedRecipe!.Name} · {Wizard.ProgressText}"
            : Wizard.Problems.Count > 0 ? Wizard.Problems[0].Text : "";
    }

    private bool CanGoNext() => SelectedStep is { } s && s.Number < Steps.Count;
    private bool CanGoBack() => SelectedStep is { Number: > 1 };

    [RelayCommand(CanExecute = nameof(CanGoNext))]
    private void Next() => SelectedStep = Steps[SelectedStep!.Number];

    [RelayCommand(CanExecute = nameof(CanGoBack))]
    private void Back() => SelectedStep = Steps[SelectedStep!.Number - 2];

    [RelayCommand]
    private void CopyList()
    {
        try
        {
            Clipboard.SetText(Wizard.ListAsText());
        }
        catch (System.Runtime.InteropServices.ExternalException ex)
        {
            // Pano başka programda açık kalmış olabilir
            _log.Warn($"Liste panoya kopyalanamadı: {ex.Message}");
            MessageBox.Show("Pano şu an başka bir programda. Tekrar dene.", "MyG Drive Assistant", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    [RelayCommand]
    private async Task SaveReportAsync()
    {
        if (Wizard.Plan is not { HasErrors: false } plan) return;
        var info = Wizard.ReportInfo;
        var name = $"{info.Machine} {plan.Drive.Series} {info.Date:yyyy-MM-dd}".Trim();
        var dialog = new SaveFileDialog
        {
            Title = "Devreye alma raporu",
            Filter = "PDF rapor (*.pdf)|*.pdf|HTML rapor (*.html)|*.html",
            FilterIndex = 1,
            FileName = string.Join("_", name.Split(Path.GetInvalidFileNameChars())) + ".pdf",
        };
        if (dialog.ShowDialog() != true) return;
        try
        {
            var html = SetupReport.ToHtml(plan, info, Wizard.DoneCodes, Wizard.VerifiedCodes, VersionText, Wizard.BadgeFor(plan.Drive));
            var target = dialog.FileName;
            if (string.Equals(Path.GetExtension(target), ".html", StringComparison.OrdinalIgnoreCase))
            {
                await File.WriteAllTextAsync(target, html);
            }
            else
            {
                target = Path.ChangeExtension(target, ".pdf");
                // Edge ayrı işlemde çalışır; arayüz iş parçacığı beklemez
                var result = await PdfExport.ExportAsync(html, target);
                target = result.Path;
                if (result.Message is not null)
                {
                    _log.Warn(result.Message);
                    MessageBox.Show(result.Message, "MyG Drive Assistant", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            _log.Success($"Rapor kaydedildi: {target}");
            Process.Start(new ProcessStartInfo(target) { UseShellExecute = true })?.Dispose();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.ComponentModel.Win32Exception)
        {
            _log.Error($"Rapor: {ex.Message}");
            MessageBox.Show($"Rapor kaydedilemedi ya da açılamadı:\n{ex.Message}", "MyG Drive Assistant", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private const string SetupFilter = "MyG sürücü ayarı (*.mygdrive)|*" + SetupFile.Extension;

    [RelayCommand]
    private async Task SaveSetupAsync()
    {
        if (Wizard.SelectedDrive is not { } drive || Wizard.SelectedSupply is null || Wizard.SelectedRecipe is null)
        {
            MessageBox.Show("Önce sürücü, besleme ve uygulamayı seç.", "MyG Drive Assistant", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var name = $"{drive.Series} {Wizard.Machine}".Trim();
        var dialog = new SaveFileDialog
        {
            Title = "Ayarı kaydet",
            Filter = SetupFilter,
            DefaultExt = SetupFile.Extension,
            FileName = string.Concat(name.Split(Path.GetInvalidFileNameChars())) + SetupFile.Extension,
        };
        if (dialog.ShowDialog() != true) return;
        try
        {
            await File.WriteAllTextAsync(dialog.FileName, Wizard.ToSetupFile().ToJson());
            _log.Success($"Ayar kaydedildi: {dialog.FileName}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _log.Error($"Ayar dosyası: {ex.Message}");
            MessageBox.Show($"Ayar kaydedilemedi:\n{ex.Message}", "MyG Drive Assistant", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    /// <summary>Yalnız ekranı doldurur; sürücüye hiçbir şey yazmaz.</summary>
    [RelayCommand]
    private async Task OpenSetupAsync()
    {
        var dialog = new OpenFileDialog { Title = "Ayar aç", Filter = SetupFilter };
        if (dialog.ShowDialog() != true) return;
        try
        {
            // Çok büyük dosya belleğe alınmadan reddedilir
            if (new FileInfo(dialog.FileName).Length > SetupFile.MaxBytes) throw new FormatException("Ayar dosyası 1 MB sınırını aşıyor.");
            Wizard.Apply(SetupFile.Parse(await File.ReadAllTextAsync(dialog.FileName)));
            _log.Success($"Ayar açıldı: {dialog.FileName}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or FormatException)
        {
            _log.Error($"Ayar dosyası: {ex.Message}");
            MessageBox.Show($"Ayar açılamadı:\n{ex.Message}", "MyG Drive Assistant", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    public Task InitializeAsync()
    {
        _log.Info($"MyG Drive Assistant {VersionText} açıldı.");
        _ = CheckForUpdatesCoreAsync(manual: false);
        return Link.RefreshPortsAsync();
    }

    public async Task ShutdownAsync()
    {
        await Link.CloseAsync();
        _updates.ApplyOnExit();
    }

    [RelayCommand]
    private Task CheckForUpdatesAsync() => CheckForUpdatesCoreAsync(manual: true);

    private async Task CheckForUpdatesCoreAsync(bool manual)
    {
        if (IsUpdateReady) return;
        UiHangDetector.Mark("güncelleme denetimi");
        if (await Task.Run(() => _updates.CheckAndDownloadAsync(manual)))
        {
            UpdateText = $"Yeni sürüm hazır: v{_updates.PendingVersion}";
            IsUpdateReady = true;
        }
    }

    [RelayCommand]
    private void RestartForUpdate() => _updates.ApplyAndRestart();

    [RelayCommand]
    private static void OpenDataFolder() =>
        Process.Start(new ProcessStartInfo(AppPaths.DataFolder) { UseShellExecute = true })?.Dispose();
}
