---
model: sonnet
max_turns: 30
---
# Web sürümü iskeleti (1/10)

Amaç: bağlantısız web sürümü için iki yeni proje; sonra aynı ekranlar mobilde de kullanılacak.

## Dosyalar
- `src/MyG.DriveAssistant.Ui/`: yeni Razor sınıf kitaplığı (net10.0), ekranlar burada
- `src/MyG.DriveAssistant.Web/`: yeni Blazor WebAssembly PWA (net10.0), yalnız kabuk
- `Directory.Packages.props`, `MyG.DriveAssistant.slnx`: ekle

## Yapılacak
- Web'i `dotnet new blazorwasm --pwa -f net10.0` ile üret, örnek sayfaları ve bootstrap'i sil. Paket sürümleri merkezi dosyada, 10.0.x'in en yenisi.
- Ui, Core'a başvurur; `src/MyG.DriveAssistant/ViewModels/WizardViewModel.cs` ve `ManualViewModel.cs` dosyalarını `<Compile Include=... Link=...>` ile ekler (test projesindeki gibi; WPF kullanmazlar). `CommunityToolkit.Mvvm` gerekir.
- Web, Ui'ye başvurur. `Program.cs` singleton kaydı: `DriveCatalog.LoadEmbedded()`, `ManualCatalog.LoadEmbedded(catalog)`, `new WizardViewModel(catalog)`, `new ManualViewModel(wizard, manuals)`.
- JSON yansımayla okunuyor: Web csproj'a `<TrimmerRootAssembly Include="MyG.DriveAssistant.Core" />` ekle.
- `Router` Ui derlemesindeki sayfaları bulsun. `/` sayfası şimdilik marka ve seri sayısını yazsın.
- `index.html`: `lang="tr"`, `<base href="/" />` (şablondaki biçimiyle kalsın, yayın adımı bunu değiştirecek). Uygulama içi bağlantılar göreli olsun, `/` ile başlamasın.

## Kabul
- `dotnet publish src/MyG.DriveAssistant.Web -c Release -o logs/web` hatasız.

## Ortak kurallar
- Masaüstü davranışı değişmez. Güvenlik: web sürücüye bağlanmaz, start komutu yok, STO'ya dokunulmaz.
- `Data/**/*.json`, `obj`, `bin` açılmaz; gerekirse `grep -n`.
- Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo` ve `dotnet publish src/MyG.DriveAssistant.Web -c Release -o logs/web`


## Result (2026-12-29 23:43, sonnet)
Local build: dotnet ok

`src/MyG.DriveAssistant.Ui` ve `src/MyG.DriveAssistant.Web` projeleri eklendi; build ve publish hatasız. Masaüstü koduna dokunmadım. Uygulamayı tarayıcıda açıp denemedim.
Şablonun başlık, manifest adı ve hata çubuğu metinlerini de Türkçeleştirdim.
STATUS: SUCCESS
Files changed: `Directory.Packages.props`, `MyG.DriveAssistant.slnx`, `src/MyG.DriveAssistant.Ui/` (yeni: csproj, `_Imports.razor`, `Layout/MainLayout.razor`, `Pages/Home.razor`, `Pages/NotFound.razor`), `src/MyG.DriveAssistant.Web/` (yeni: Blazor WASM PWA kabuğu)
Build/Test: `dotnet build MyG.DriveAssistant.slnx -v q -nologo` başarılı (0 uyarı, 0 hata); `dotnet publish src/MyG.DriveAssistant.Web -c Release -o logs/web -v q -nologo` hatasız; test çalıştırılmadı (Verify kapsamında değil)
Remaining: Tarayıcıda doğrulanmadı. `CLAUDE.md`'ye göre `src/` değişikliği `main`'e push edilince, yalnız web değişmiş olsa da masaüstü sürümü yayınlanır; yayın adımında (T95) bu dikkate alınabilir.
