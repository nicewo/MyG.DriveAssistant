---
model: sonnet
max_turns: 22
---
# Android: rapor ve ayar dosyası paylaşma (3/7)

Amaç: WebView'de çalışmayan indirme / paylaşma / yazdırma Android'in kendi penceresiyle olsun.

## Dosyalar
- `src/MyG.DriveAssistant.Ui/wwwroot/app.js`: `shareFile(name, content, type)` ("shared" / "downloaded" / "cancelled" döner), `printHtml`, `copyText`: yalnız bak
- `src/MyG.DriveAssistant.Ui/Components/ResultStep.razor`: bu işlevleri çağıran yerler (`grep -n InvokeAsync`)
- `src/MyG.DriveAssistant.Ui/Services/IFileActions.cs` (yeni)
- `src/MyG.DriveAssistant.Mobile/Services/AndroidFileActions.cs` (yeni), `MauiProgram.cs`

## Yapılacak
- `IFileActions`: `Task<string> ShareAsync(string name, string content, string type)` ve `Task<bool> PrintAsync(string html)`. ResultStep bunu `IServiceProvider.GetService<IFileActions>()` ile ister; kayıt yoksa (web) bugünkü JS yolu aynen çalışır.
- Android: dosya `CacheDirectory`'ye UTF-8 yazılır, `Share.Default.RequestAsync(ShareFileRequest)`; yazdırma `PrintManager` + geçici `Android.Webkit.WebView` (PDF kaydetme de buradan olur).
- "Ayar dosyası aç" (Home.razor, `InputFile`) WebView'de dosya seçici açmalı; açmıyorsa `BlazorWebView` tarafında çöz.

## Kabul
- Web derlemesi ve davranışı değişmez.

## Ortak kurallar
- `Data/**/*.json`, `obj`, `bin` açılmaz; gerekirse `grep -n`. Güvenlik: start komutu hiçbir yerde yazılmaz, STO parametresine dokunulmaz.
- Belge ve commit metninde yapay zekâ adı geçmez. Donanım gerektiren sonuç "donanımda doğrulanmadı" diye yazılır.

## Verify
`dotnet build src/MyG.DriveAssistant.Mobile/MyG.DriveAssistant.Mobile.csproj -v q -nologo`


## Result (2026-12-30 20:57, sonnet)
Local build: dotnet ok

Android'de rapor ve ayar dosyası paylaşma ile yazdırma artık Android'in kendi pencereleriyle yapılıyor. Mobil derleme başarılı; gerçek cihazda denenmedi (donanımda doğrulanmadı).
- **Paylaşma:** Android paylaşım penceresi iptali bildirmediği için, pencere vazgeçilip kapatılsa da durum satırında "paylaşıldı" yazar.
- **Dosya açma:** "Ayar dosyası aç" için mobilde `accept="*/*"` kullandım. Android seçicisi listedeki ilk türü MIME sayıyor ve `.mygdrive` dosyaları seçilemeyebilirdi. Web'deki filtre aynı kaldı.
STATUS: SUCCESS
Files changed: src/MyG.DriveAssistant.Ui/Services/IFileActions.cs (yeni), src/MyG.DriveAssistant.Mobile/Services/AndroidFileActions.cs (yeni), src/MyG.DriveAssistant.Mobile/MauiProgram.cs, src/MyG.DriveAssistant.Ui/Components/ResultStep.razor, src/MyG.DriveAssistant.Ui/Pages/Home.razor
Build/Test: `dotnet build src/MyG.DriveAssistant.Mobile/MyG.DriveAssistant.Mobile.csproj -v q -nologo` başarılı, 0 uyarı, 0 hata; test çalıştırılmadı
Remaining: paylaşma, yazdırma/PDF kaydetme ve dosya seçici cihazda denenmeli (donanımda doğrulanmadı)
