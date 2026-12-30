---
model: sonnet
max_turns: 30
---
# Android uygulaması iskeleti (2/7)

Amaç: web ekranlarını açan MAUI Blazor Hybrid uygulaması.

## Dosyalar
- `src/MyG.DriveAssistant.Mobile/` (yeni): csproj, `MauiProgram.cs`, `App`, `MainPage`, `wwwroot/index.html`, `Platforms/Android`
- `src/MyG.DriveAssistant.Web/Program.cs`, `App.razor`, `wwwroot/index.html`, `wwwroot/css/app.css`: örnek, yalnız bak
- `Directory.Packages.props`: gereken MAUI paketleri
- `.github/workflows/build.yml`: "Release gerekli mi?" adımındaki `(Web|Ui)` süzgeci → `(Web|Ui|Mobile)`

## Yapılacak
- Hedef yalnız `net11.0-android` (PC'de SDK 11.0.101, `android` ve `maui-windows` iş yükü kurulu; Android SDK `C:\Program Files (x86)\Android\android-sdk`, platform 37.0). En düşük Android 8.0 (API 26). İş yükü kurma; eksik kalırsa NuGet paketleriyle (`UseMaui`, `Microsoft.AspNetCore.Components.WebView.Maui`) çöz, olmuyorsa nedenini yazıp dur.
- Kimlik `com.mygtech.driveassistant`, ad "MyG Drive Assistant", simge `assets/app-256.png`, açılış ve durum çubuğu rengi `#16191D`.
- Yönlendirici Web `App.razor` ile aynı: `MainLayout` derlemesi. Servisler Web `Program.cs` ile aynı; `WizardViewModel` için `VerificationStore` yolu `FileSystem.AppDataDirectory`.
- index.html'de service worker, manifest ve kurulum betiği yok; `blazor.webview.js`. Menüler sistem çubuklarının altında kalmaz.
- Android geri tuşu WebView geçmişinde geri gider; geçmiş yoksa uygulama arka plana alınır.
- Proje `MyG.DriveAssistant.slnx`'e EKLENMEZ (CI'da Android iş yükü yok). `TreatWarningsAsErrors` bu projede kapatılabilir.

## Kabul
- Debug APK üretilir.

## Ortak kurallar
- `Data/**/*.json`, `obj`, `bin` açılmaz; gerekirse `grep -n`. Güvenlik: start komutu hiçbir yerde yazılmaz, STO parametresine dokunulmaz.
- Belge ve commit metninde yapay zekâ adı geçmez. Donanım gerektiren sonuç "donanımda doğrulanmadı" diye yazılır.

## Verify
`dotnet build src/MyG.DriveAssistant.Mobile/MyG.DriveAssistant.Mobile.csproj -v q -nologo`


## Result (2026-12-30 20:55, sonnet)
Local build: dotnet ok

Android uygulaması iskeleti `src/MyG.DriveAssistant.Mobile/` altında hazır ve Debug APK üretildi (`com.mygtech.driveassistant-Signed.apk`). Proje çözüme eklenmedi. Cihazda çalıştırmadığım için açılış, geri tuşu ve sistem çubuğu boşlukları donanımda doğrulanmadı.
STATUS: SUCCESS
Files changed: src/MyG.DriveAssistant.Mobile/ (yeni: csproj, MauiProgram.cs, App.cs, MainPage.cs, Routes.razor, _Imports.razor, wwwroot/index.html, Platforms/Android/{AndroidManifest.xml, MainActivity.cs, MainApplication.cs, Resources/values/colors.xml}), Directory.Packages.props, .github/workflows/build.yml
Build/Test: `dotnet build src/MyG.DriveAssistant.Mobile/MyG.DriveAssistant.Mobile.csproj -v q -nologo` başarılı (0 uyarı, 0 hata); test çalıştırılmadı
Remaining: APK cihazda denenmedi (donanımda doğrulanmadı)
