---
model: sonnet
max_turns: 20
---
# Ayar dosyası: masaüstü (9/10)

Amaç: masaüstü programı da `.mygdrive` dosyasını kaydedip açsın.

## Dosyalar
- `src/MyG.DriveAssistant/ViewModels/MainViewModel.cs`: iki komut
- `src/MyG.DriveAssistant/Views/WizardView.xaml`: iki düğme (rapor düğmelerini `grep -n "Rapor"` ile bul)

## Yapılacak
- "Ayarı kaydet" ve "Ayar aç": `SaveFileDialog` / `OpenFileDialog`, süzgeç `*.mygdrive`; `WizardViewModel.ToSetupFile()`, `Apply()` ve `SetupFile.Parse()` / `ToJson()` hazır.
- "Ayar aç" ilk adımda da görünür. Kaydetme UTF-8, varsayılan ad seri + makine adı (dosya adında geçersiz karakterler atılır).
- Dosya hatası programın mevcut mesaj yöntemiyle gösterilir, program kapanmaz.
- Sürücüye bağlıyken "Ayar aç" sürücüye hiçbir şey yazmaz.

## Ortak kurallar
- Masaüstü davranışı değişmez. Güvenlik: web sürücüye bağlanmaz, start komutu yok, STO'ya dokunulmaz.
- `Data/**/*.json`, `obj`, `bin` açılmaz; gerekirse `grep -n`.
- Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo` ve `dotnet test --solution MyG.DriveAssistant.slnx --no-build`


## Result (2026-12-29 23:55, sonnet)
Local build: dotnet ok

Masaüstü programı artık `.mygdrive` dosyasını kaydedip açabiliyor. Derleme ve testler geçti; arayüzü çalıştırıp denemedim.
- **Düğmeler:** "Ayar aç" hem 1. adımın başında hem rapor adımında. "Ayarı kaydet" rapor adımında.
- **Kaydetme:** dosya UTF-8 yazılıyor, varsayılan ad seri + makine adı. Sürücü, besleme ve uygulama seçili değilse uyarı çıkıyor.
- **Hatalar:** bozuk, çok büyük veya okunamayan dosyada mesaj kutusu çıkıyor ve program açık kalıyor.
- **Sürücüye yazma:** "Ayar aç" yalnız ekranı dolduruyor. Dosyadaki seri farklıysa mevcut davranış gereği bağlantı kesiliyor.
STATUS: SUCCESS
Files changed: `src/MyG.DriveAssistant/ViewModels/MainViewModel.cs`, `src/MyG.DriveAssistant/Views/WizardView.xaml`
Build/Test: `dotnet build MyG.DriveAssistant.slnx -v q -nologo`: 0 uyarı, 0 hata. `dotnet test --solution MyG.DriveAssistant.slnx --no-build`: 630/630 başarılı
Remaining:
- Arayüz elle denenmedi; sürücüyle davranış donanimda dogrulanmadi.
- Koddan çıkardığım, denemediğim bir köşe durum: sürücüye bağlanıp karşılaştırdıktan sonra aynı serinin dosyası açılırsa, "doğrulandı" görünen ama dosyada işaretli olmayan satır işaretsiz kalabilir. `WizardViewModel.Apply` görev dosyaları dışında olduğu için değiştirmedim.
