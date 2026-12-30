using MyG.DriveAssistant.Core.Drives;
using MyG.DriveAssistant.ViewModels;

namespace MyG.DriveAssistant.Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();
        builder.Services.AddMauiBlazorWebView();
#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
#endif

        // Ortak servisler (Web ile aynı)
        builder.Services.AddSingleton(_ => DriveCatalog.LoadEmbedded());
        builder.Services.AddSingleton(sp => ManualCatalog.LoadEmbedded(sp.GetRequiredService<DriveCatalog>()));
        builder.Services.AddSingleton(sp => new WizardViewModel(
            sp.GetRequiredService<DriveCatalog>(),
            new VerificationStore(Path.Combine(FileSystem.AppDataDirectory, VerificationStore.FileName)))
        { MotorFrequency = "" });
        builder.Services.AddSingleton(sp => new ManualViewModel(
            sp.GetRequiredService<WizardViewModel>(), sp.GetRequiredService<ManualCatalog>()));

        builder.Services.AddSingleton<MyG.DriveAssistant.Ui.Services.IFileActions, Services.AndroidFileActions>();

        // Sürücüye erişim yalnız mobilde; Web'e kaydedilmez
        builder.Services.AddSingleton<IDriveLinkHost, Services.AndroidDriveLinkHost>();
        builder.Services.AddSingleton(sp =>
        {
            var link = new DriveLinkViewModel(sp.GetRequiredService<WizardViewModel>(),
                sp.GetRequiredService<IDriveLinkHost>(), AppInfo.Current.VersionString);
            // Bağlıyken ekran açık kalır
            link.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(DriveLinkViewModel.IsConnected))
                    MainThread.BeginInvokeOnMainThread(() => DeviceDisplay.Current.KeepScreenOn = link.IsConnected);
            };
            return link;
        });

        return builder.Build();
    }
}
