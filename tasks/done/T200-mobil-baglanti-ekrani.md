---
model: sonnet
max_turns: 28
---
# Sonuç adımında sürücüye bağlan (6/7)

Amaç: telefonda bul → yedekle ve karşılaştır → yaz → doğrula → geri al.

## Dosyalar
- `src/MyG.DriveAssistant.Ui/Components/LinkPanel.razor` (yeni)
- `src/MyG.DriveAssistant.Ui/Components/ResultStep.razor`: panel parametre listesinin (`Wizard.Rows`) üstüne konur
- `src/MyG.DriveAssistant.Ui/wwwroot/app.css`
- `src/MyG.DriveAssistant/ViewModels/DriveLinkViewModel.cs`: özellik ve komutlar (satır 72-90, 120-310), yalnız bak

## Yapılacak
- Panel `IServiceProvider.GetService<DriveLinkViewModel>()` ile alınır; kayıt yoksa (web) hiçbir şey çizilmez.
- Yeni mantık yazma; `[RelayCommand]` komutlarını çağır, düğmeler `CanExecute` ile açılıp kapanır, `PropertyChanged` / `CanExecuteChanged` dinlenir ve `Dispose`'da bırakılır.
- Sıra: çevirici seçimi + Yenile, Bağlan / Vazgeç / Bağlantıyı kes, `Status`, "Yedekle ve karşılaştır", `BackupText`, `Messages`, `WriteText` düğmesi, Geri al, Yedekten yükle, `LineText` + hat ayarı değiştir, `PanelText`, "Bu seri çalıştı".
- `IsSafe` onay kutusu: masaüstündeki metin (`grep -n "IsSafe" src/MyG.DriveAssistant/Views/WizardView.xaml`) aynen; işaretlenmeden yazma kapalı.
- `UnverifiedWarning` turuncu, `IsSimulated` iken belirgin "Simülasyon" etiketi. `IsSupported` false ise neden yazılır.
- Parametre satırlarında sürücüdeki değer ve durum masaüstündeki gibi görünür. Düğme yüksekliği en az 44 px.

## Kabul
- Web'de panel görünmez.

## Ortak kurallar
- `Data/**/*.json`, `obj`, `bin` açılmaz; gerekirse `grep -n`. Güvenlik: start komutu hiçbir yerde yazılmaz, STO parametresine dokunulmaz.
- Belge ve commit metninde yapay zekâ adı geçmez. Donanım gerektiren sonuç "donanımda doğrulanmadı" diye yazılır.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo` && dotnet build src/MyG.DriveAssistant.Mobile/MyG.DriveAssistant.Mobile.csproj -v q -nologo


## Result (2026-12-30 21:04, sonnet)
Local build: dotnet ok

The panel is built and both builds pass, but I haven't run it on a phone or with a drive (donanımda doğrulanmadı). The panel is only drawn when `DriveLinkViewModel` is registered, so it shouldn't appear on the web; I didn't check that in a running browser.
Two choices that differ slightly from the task wording or the desktop:
- The connect button says "Bul ve bağlan" rather than "Bağlan", because the view model's error message refers to it by that name.
- The "Bu seri çalıştı" explanation says "bu cihazda" instead of "bu bilgisayarda". The log message coming from the view model still says "bilgisayarda".
STATUS: SUCCESS
Files changed: `src/MyG.DriveAssistant.Ui/Components/LinkPanel.razor` (new), `src/MyG.DriveAssistant.Ui/Components/ResultStep.razor`, `src/MyG.DriveAssistant.Ui/wwwroot/app.css`
Build/Test: `dotnet build MyG.DriveAssistant.slnx -v q -nologo` passed (no output). `dotnet build src/MyG.DriveAssistant.Mobile/MyG.DriveAssistant.Mobile.csproj -v q -nologo` passed with 0 warnings and 0 errors. Tests not run.
Remaining: The find, back up, write, verify and undo flow on a phone with a drive or in simulation has not been tried (donanımda doğrulanmadı).
