---
model: sonnet
max_turns: 28
---
# GitHub Pages'e otomatik yayın (3/10)

Amaç: main'e her gönderimde web sürümü https://nicewo.github.io/MyG.DriveAssistant/ adresinde yenilensin. Pages ayarı repoda "GitHub Actions" olarak hazır; gizli anahtar gerekmez.

## Dosyalar
- `.github/workflows/web.yml`: yeni
- `tests/web-smoke/smoke.mjs`: yeni
- `.github/workflows/build.yml`: yalnız "Release gerekli mi?" adımındaki `app=$(git diff ...)` satırı

## Yapılacak
- web.yml: `push` main + `workflow_dispatch`; paths: `src/MyG.DriveAssistant.Core/**`, `.Ui/**`, `.Web/**`, `src/MyG.DriveAssistant/ViewModels/**`, `Directory.*.props`, `tests/web-smoke/**`, kendisi. `permissions: contents: read, pages: write, id-token: write`; concurrency `pages`. ubuntu-latest, setup-dotnet `global-json-file`.
- `<base href>` değerini YAYINDAN ÖNCE kaynak `src/MyG.DriveAssistant.Web/wwwroot/index.html` içinde `/MyG.DriveAssistant/` yap (sonra değiştirilirse service worker bütünlük özeti bozulur). Değişmediyse adım hata versin.
- publish → `wwwroot/index.html`'i `404.html` olarak kopyala, `.nojekyll` ekle.
- Yayından önce denetim: çıktıyı `/MyG.DriveAssistant/` yolunda yerel sun, Playwright (chromium) ile aç; ana sayfada seri kartı görünmeli, konsolda hata olmamalı. Başarısızsa yayınlanmaz.
- Sonra `upload-pages-artifact` + `deploy-pages` (güncel ana sürümler).
- build.yml: `src/MyG.DriveAssistant.Web/` ve `src/MyG.DriveAssistant.Ui/` değişiklikleri masaüstü Release'i çıkarmasın (`grep -vE`).

## Ortak kurallar
- Masaüstü davranışı değişmez. Güvenlik: web sürücüye bağlanmaz, start komutu yok, STO'ya dokunulmaz.
- `Data/**/*.json`, `obj`, `bin` açılmaz; gerekirse `grep -n`.
- Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo` ve `node --check tests/web-smoke/smoke.mjs`


## Result (2026-12-29 23:46, sonnet)
Local build: dotnet ok

İşler yazıldı. Tarayıcı denetimi (`smoke.mjs`) henüz hiç çalıştırılmadı; ilk gerçek sınaması GitHub Actions'taki ilk koşu olacak.
Görevdeki dosya listesine eklediklerim:
- **`index.html`:** olmayan `MyG.DriveAssistant.Web.styles.css` bağlantısını sildim. Yerel publish çıktısında bu dosya yok; kalsaydı 404 verir ve denetim her seferinde yayını durdururdu.
- **Service worker:** `web.yml`, `base href` ile birlikte `service-worker.published.js` içindeki `base` değerini de yayından önce `/MyG.DriveAssistant/` yapıyor. Kaynak dosyada `"/"` olarak kalıyor.
STATUS: SUCCESS
Files changed: `.github/workflows/web.yml` (yeni), `tests/web-smoke/smoke.mjs` (yeni), `.github/workflows/build.yml`, `src/MyG.DriveAssistant.Web/wwwroot/index.html`
Build/Test: `dotnet build MyG.DriveAssistant.slnx -v q -nologo`: başarılı (0 uyarı, 0 hata). `node --check tests/web-smoke/smoke.mjs`: başarılı. Yerel Web publish başarılı. Testler, Playwright denetimi ve workflow çalıştırılmadı.
Remaining: Action sürümleri (`checkout@v6`, `setup-dotnet@v5`, `setup-node@v6`, `upload-pages-artifact@v5`, `deploy-pages@v5`) internetten doğrulanamadı (`gh` ve WebFetch izni yoktu), ezbere yazıldı. İlk Actions koşusu kontrol edilmeli.
