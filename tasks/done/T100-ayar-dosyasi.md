---
model: sonnet
max_turns: 28
---
# Ayar dosyası: çekirdek ve web (8/10)

Amaç: ofiste hazırlanan devreye alma, pano başında telefonda açılabilsin. Web ve masaüstü aynı dosyayı kullanır.

## Dosyalar
- `src/MyG.DriveAssistant.Core/Drives/SetupFile.cs`: yeni
- `src/MyG.DriveAssistant/ViewModels/WizardViewModel.cs`: iki yeni yöntem
- `tests/MyG.DriveAssistant.Core.Tests/SetupFileTests.cs`: yeni
- `src/MyG.DriveAssistant.Ui/Components/ResultStep.razor`, `src/MyG.DriveAssistant.Ui/Pages/Home.razor`: düğmeler

## Yapılacak
- `SetupFile` kaydı: `schema` (1), `driveId`, `supplyId`, `recipeId`, motor alanları ve girişler (metin), müşteri/makine/seri no/teknisyen, işaretli satırlar (kod + değer). `Parse(string)` / `ToJson()`. Uzantı `.mygdrive`, en çok 1 MB.
- `WizardViewModel.ToSetupFile()` ve `Apply(SetupFile)`. Plan dosyadan okunmaz, her zaman yeniden hesaplanır. İşaret yalnız kod ve değer aynıysa geri gelir. "Sürücüde doğrulandı" bilgisi dosyaya yazılmaz.
- Bilinmeyen sürücü/tarif/şema ya da bozuk dosya: anlaşılır Türkçe hata, mevcut ekran bozulmaz.
- Web: Sonuç'ta "Ayarı kaydet" (paylaş/indir), ana sayfada "Ayar dosyası aç".

## Kabul
- Testler: gidiş-dönüş, bozuk dosya, bilinmeyen seri, değeri değişen satırın işaretinin düşmesi.

## Ortak kurallar
- Masaüstü davranışı değişmez. Güvenlik: web sürücüye bağlanmaz, start komutu yok, STO'ya dokunulmaz.
- `Data/**/*.json`, `obj`, `bin` açılmaz; gerekirse `grep -n`.
- Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo` ve `dotnet test --solution MyG.DriveAssistant.slnx --no-build`


## Result (2026-12-29 23:54, sonnet)
Local build: dotnet ok

Web'de Sonuç adımına "Ayarı kaydet", ana sayfaya "Ayar dosyası aç" düğmesi eklendi. Derleme uyarısız ve hatasız, 630 testin tamamı geçti. Arayüz ve telefonda paylaşma, indirme, dosya seçme akışı tarayıcıda denenmedi; yayından sonra telefonda denemen gerekiyor.
- Telefon `.mygdrive` dosyasını paylaşmaya izin vermezse dosya indirilir.
- Dosyadaki seçim ya da evet/hayır değeri o sürücüde geçersizse de hata verilir ve ekran değişmez.
STATUS: SUCCESS
Files changed: `src/MyG.DriveAssistant.Core/Drives/SetupFile.cs` (yeni), `src/MyG.DriveAssistant/ViewModels/WizardViewModel.cs`, `tests/MyG.DriveAssistant.Core.Tests/SetupFileTests.cs` (yeni), `src/MyG.DriveAssistant.Ui/Components/ResultStep.razor`, `src/MyG.DriveAssistant.Ui/Pages/Home.razor`, `src/MyG.DriveAssistant.Ui/wwwroot/app.js` (`shareFile` artık dosya türünü de alıyor)
Build/Test: `dotnet build MyG.DriveAssistant.slnx -v q -nologo` başarılı (0 uyarı, 0 hata); `dotnet test --solution MyG.DriveAssistant.slnx --no-build` 630/630 başarılı
Remaining: Web arayüzü tarayıcıda ve telefonda denenmedi
