using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MyG.DriveAssistant.Core.Drives;
using MyG.DriveAssistant.ViewModels;
using MyG.DriveAssistant.Web;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Bağlantısız sürüm: sürücüye erişen hiçbir servis kaydedilmez
builder.Services.AddSingleton(_ => DriveCatalog.LoadEmbedded());
builder.Services.AddSingleton(sp => ManualCatalog.LoadEmbedded(sp.GetRequiredService<DriveCatalog>()));
// Web'de motor alanlarının hepsi boş başlar (frekans dahil)
builder.Services.AddSingleton(sp => new WizardViewModel(sp.GetRequiredService<DriveCatalog>()) { MotorFrequency = "" });
builder.Services.AddSingleton(sp => new ManualViewModel(
    sp.GetRequiredService<WizardViewModel>(), sp.GetRequiredService<ManualCatalog>()));

await builder.Build().RunAsync();
