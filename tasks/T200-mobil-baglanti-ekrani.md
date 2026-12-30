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
