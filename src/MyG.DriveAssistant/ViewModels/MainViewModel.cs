using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MyG.DriveAssistant.Services;

namespace MyG.DriveAssistant.ViewModels;

/// <summary>Sihirbaz adımı (sol menü).</summary>
public sealed record WizardStep(int Number, string Title, string Description);

public sealed partial class MainViewModel : ObservableObject
{
    private readonly AppLog _log;
    private readonly UpdateService _updates;

    public MainViewModel(AppLog log, UpdateService updates)
    {
        _log = log;
        _updates = updates;
        VersionText = $"v{_updates.CurrentVersion}";
        SelectedStep = Steps[0];
    }

    public IReadOnlyList<WizardStep> Steps { get; } =
    [
        new(1, "Sürücü", "Marka / model seç ya da RS485 üzerinden otomatik bul"),
        new(2, "Uygulama", "Ne çalıştıracaksın: 2 telli start + pot hız, sabit hızlar, PID pompa, Modbus kontrol…"),
        new(3, "Motor etiketi", "Güç, gerilim, akım, frekans, devir: motor parametreleri buradan hesaplanır"),
        new(4, "Bağlantı şeması", "Klemens bağlantıları ve kontrol devresi, uygulamaya göre çizilir"),
        new(5, "Parametreler", "Yedekle → farkı gör → yaz → geri oku ve doğrula; ya da panelden girilecek liste"),
        new(6, "Devreye alma raporu", "Yapılan ayarlar, şema ve yedekle teslim belgesi (PDF)"),
    ];

    [ObservableProperty] public partial WizardStep? SelectedStep { get; set; }
    [ObservableProperty] public partial string VersionText { get; set; } = "";
    [ObservableProperty] public partial bool IsUpdateReady { get; set; }
    [ObservableProperty] public partial string UpdateText { get; set; } = "";
    [ObservableProperty] public partial string StateText { get; set; } = "Sürücü seçilmedi";
    [ObservableProperty] public partial string StateDetail { get; set; } = "1. adımdan başla";

    public Task InitializeAsync()
    {
        _log.Info($"MyG Drive Assistant {VersionText} açıldı.");
        _ = CheckForUpdatesCoreAsync(manual: false);
        return Task.CompletedTask;
    }

    public Task ShutdownAsync()
    {
        _updates.ApplyOnExit();
        return Task.CompletedTask;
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
