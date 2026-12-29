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
