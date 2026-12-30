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

        // Web ile aynı: sürücüye erişen hiçbir servis kaydedilmez
        builder.Services.AddSingleton(_ => DriveCatalog.LoadEmbedded());
        builder.Services.AddSingleton(sp => ManualCatalog.LoadEmbedded(sp.GetRequiredService<DriveCatalog>()));
        builder.Services.AddSingleton(sp => new WizardViewModel(
            sp.GetRequiredService<DriveCatalog>(),
            new VerificationStore(Path.Combine(FileSystem.AppDataDirectory, VerificationStore.FileName)))
        { MotorFrequency = "" });
        builder.Services.AddSingleton(sp => new ManualViewModel(
            sp.GetRequiredService<WizardViewModel>(), sp.GetRequiredService<ManualCatalog>()));

        builder.Services.AddSingleton<MyG.DriveAssistant.Ui.Services.IFileActions, Services.AndroidFileActions>();

        return builder.Build();
    }
}
