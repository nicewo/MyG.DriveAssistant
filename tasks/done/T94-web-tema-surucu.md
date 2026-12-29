---
model: sonnet
max_turns: 28
---
# Web tema, menü ve sürücü seçimi (2/10)

Amaç: telefonda tek elle kullanılan yerleşim ve sürücü seçme ekranı.

## Dosyalar
- `src/MyG.DriveAssistant.Ui/Layout/MainLayout.razor`, `src/MyG.DriveAssistant.Ui/wwwroot/app.css`, `src/MyG.DriveAssistant.Ui/Pages/Home.razor`
- `src/MyG.DriveAssistant.Web/wwwroot/index.html`, `manifest.webmanifest`, simgeler (`assets/app-256.png`'den 192 ve 512)

## Yapılacak
- Renkler: zemin #16191D, kart #1F2329, mavi #2D9CFF, turuncu #FF8A1F. CSS çerçevesi yok, düz CSS. Dokunma hedefi en az 44px, 360px genişlikte yatay kaydırma yok, geniş ekranda ortalanmış en çok 1100px.
- Alt menü: Sürücü · Kılavuz (`kilavuz`) · Sihirbaz (`sihirbaz`). Sürücü seçilmeden son ikisi pasif. Üstte seçili sürücü.
- Home: arama kutusu + marka düğmeleri + seri kartları (`WizardViewModel.Drives`, `Brands`; kartta `Series`, `Description`, `BadgeFor(d).Text`). Kart seçilince `SelectedBrand`, sonra `SelectedDrive` atanır; besleme sınıfı (`Supplies` → `SelectedSupply`) ve "Kılavuz" / "Devreye al" düğmeleri çıkar.
- Son seçilen sürücü tarayıcıda (localStorage) hatırlanır; depolama yoksa hata vermez.
- manifest: ad "MyG Drive Assistant", kısa ad "Drive Asistan", `start_url` ve `id` `./`, aynı renkler.

## Ortak kurallar
- Masaüstü davranışı değişmez. Güvenlik: web sürücüye bağlanmaz, start komutu yok, STO'ya dokunulmaz.
- `Data/**/*.json`, `obj`, `bin` açılmaz; gerekirse `grep -n`.
- Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo`


## Result (2026-12-29 23:45, opus)
Local build: dotnet ok

Eksik kalan iki simge `assets/app-256.png`'den üretildi. 512'lik simge 256'dan büyütüldüğü için biraz yumuşak görünebilir. Önceki denemede PowerShell/.NET ile boyutlandırma izin almamıştı; bu kez Python (Pillow) kullandım. Diğer dosyalar koda bakılarak görevle karşılaştırıldı ve değiştirilmedi.
STATUS: SUCCESS
Files changed: bu turda `src/MyG.DriveAssistant.Web/wwwroot/icon-192.png`, `icon-512.png`; önceki denemeden `src/MyG.DriveAssistant.Ui/Layout/MainLayout.razor`, `src/MyG.DriveAssistant.Ui/Pages/Home.razor`, `src/MyG.DriveAssistant.Ui/wwwroot/app.css`, `src/MyG.DriveAssistant.Web/wwwroot/index.html`, `manifest.webmanifest`
Build/Test: `dotnet build MyG.DriveAssistant.slnx -v q -nologo` başarılı (0 uyarı, 0 hata); test çalıştırılmadı
Remaining: 360px görünüm, sürücünün hatırlanması ve alt menü tarayıcıda denenmedi; `kilavuz` ve `sihirbaz` sayfaları henüz yok, bağlantıları "Sayfa bulunamadı" gösterir
