---
model: sonnet
max_turns: 20
---
# Web güncelleme uyarısı ve belge (10/10)

Amaç: telefonda eski sürüm takılı kalmasın; web sürümü belgelensin.

## Dosyalar
- `src/MyG.DriveAssistant.Web/wwwroot/index.html`, `service-worker.published.js`
- `src/MyG.DriveAssistant.Ui/Layout/MainLayout.razor`
- `tests/web-smoke/smoke.mjs`
- `README.md`, `docs/CLAUDE_DEVELOPMENT_PLAN.md` ("## Durum" bölümü)

## Yapılacak
- Yeni sürüm inince altta "Yeni sürüm hazır · Yenile" şeridi; kendiliğinden yenilenmez, girilen değerler kaybolmasın.
- Menüde sürüm numarası ve "Ana ekrana ekle" (`beforeinstallprompt` varsa).
- smoke.mjs'e ekle: Delta MS300 seç → kılavuzda arama sonuç verir → sihirbazda tarif + motor (1,5 kW, 400 V, 3,5 A, 50 Hz, 1420 d/dk) → sonuçta parametre satırı ve svg görünür; 360px genişlikte yatay taşma yok; ilk açılıştan sonra ağ kapalıyken sayfa yine açılır.
- README: web sürümünün adresi https://nicewo.github.io/MyG.DriveAssistant/ , ne yaptığı, sürücüye bağlanmadığı, telefona kurma. Plan: Core / Ui / Web yapısı, sıradaki iş MAUI Blazor Hybrid Android + USB-OTG.

## Ortak kurallar
- Masaüstü davranışı değişmez. Güvenlik: web sürücüye bağlanmaz, start komutu yok, STO'ya dokunulmaz.
- `Data/**/*.json`, `obj`, `bin` açılmaz; gerekirse `grep -n`.
- Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo` ve `node --check tests/web-smoke/smoke.mjs`


## Result (2026-12-29 23:56, sonnet)
Local build: dotnet ok

Güncelleme şeridi, menüdeki sürüm numarası ve "Ana ekrana ekle" düğmesi, genişletilen web denetimi ve belge eklendi.
- Listede olmayan `.github/workflows/web.yml` dosyasına tek satır ekledim. Publish artık `-p:Version=0.1.<run>` alıyor; yoksa menüde hep `0.1.0` görünürdü.
- `smoke.mjs` yalnız söz dizimi denetiminden geçti, tarayıcıda çalıştırmadım. İlk gerçek çalışması CI'da olacak.
- "Yenile"ye basınca sayfa baştan açılır ve girilen değerler sıfırlanır. Kendiliğinden yenileme yok; README bunu yazıyor.
STATUS: SUCCESS
Files changed: src/MyG.DriveAssistant.Web/wwwroot/index.html, src/MyG.DriveAssistant.Web/wwwroot/service-worker.published.js, src/MyG.DriveAssistant.Web/wwwroot/css/app.css, src/MyG.DriveAssistant.Ui/Layout/MainLayout.razor, src/MyG.DriveAssistant.Ui/wwwroot/app.css, tests/web-smoke/smoke.mjs, .github/workflows/web.yml, README.md, docs/CLAUDE_DEVELOPMENT_PLAN.md
Build/Test: `dotnet build MyG.DriveAssistant.slnx -v q -nologo` başarılı (0 uyarı, 0 hata); `node --check tests/web-smoke/smoke.mjs` başarılı; smoke testi çalıştırılmadı
Remaining: smoke testi CI'da doğrulanacak; güncelleme şeridi ve ana ekrana kurma gerçek telefonda denenmedi
