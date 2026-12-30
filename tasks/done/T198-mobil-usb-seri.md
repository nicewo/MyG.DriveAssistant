---
model: sonnet
max_turns: 30
---
# Android: USB-OTG RS485 dönüştürücü (4/7)

Amaç: USB seri çeviriciyi açıp bayt gönderip alan katman.

## Dosyalar
- `src/MyG.DriveAssistant.Mobile/Services/UsbSerialSession.cs`, `UsbPortCatalog.cs` (yeni)
- `src/MyG.DriveAssistant.Mobile/Platforms/Android/AndroidManifest.xml`, `Resources/xml/device_filter.xml`
- `src/MyG.DriveAssistant/Services/SerialSession.cs`: davranış örneği (`DataReceived`, `Faulted`, `WriteAsync`, `DisposeAsync`), yalnız bak

## Yapılacak
- NuGet `UsbSerialForAndroid` 2.0.1 (mik3y sürücüsünün .NET uyarlaması). Önce paketin parite, stop biti ve CH340 / FTDI / CP210x / PL2303 / CDC desteğini doğrula; `net11.0-android` ile derlenmiyorsa `UsbSerialForAndroid.Net` 1.0.6'yı dene, seçimin nedenini Result'a yaz.
- Manifest: `android.hardware.usb.host` (required=false), USB takılınca açılma filtresi (yukarıdaki yongaların VID'leri).
- `UsbPortCatalog.GetPortsAsync()`: bağlı çeviriciler, "CH340 (1A86:7523)" biçiminde ad. Android 14+ için izin isteği `PendingIntent` açık (explicit) ve doğru mutable bayrağıyla; izin reddi okunur hata verir.
- `UsbSerialSession.OpenAsync(port, baud, databit, parite, stopbit)`: DTR ve RTS açık, sürekli arka plan okuma, `DataReceived(byte[])`, çevirici çıkınca `Faulted(string)` bir kez, `WriteAsync(byte[])` sıralı ve zaman aşımlı, `DisposeAsync` kilitlenmez. FTDI latency timer 1-2 ms yapılabiliyorsa yapılır.
- Kapatıp farklı hızla hemen yeniden açma çalışmalı (otomatik tarama her denemede yeniden açar).

## Ortak kurallar
- `Data/**/*.json`, `obj`, `bin` açılmaz; gerekirse `grep -n`. Güvenlik: start komutu hiçbir yerde yazılmaz, STO parametresine dokunulmaz.
- Belge ve commit metninde yapay zekâ adı geçmez. Donanım gerektiren sonuç "donanımda doğrulanmadı" diye yazılır.

## Verify
`dotnet build src/MyG.DriveAssistant.Mobile/MyG.DriveAssistant.Mobile.csproj -v q -nologo`

## Result
- `UsbSerialForAndroid` 2.0.1 seçildi: paketin `net10.0-android36.0` derlemesi `net11.0-android` ile 0 uyarı / 0 hata derleniyor; `UsbSerialForAndroid.Net` denenmedi.
- Pakette CH340, FTDI, CP210x, PL2303, CDC sürücü sınıfları ve parite (None/Odd/Even) ile stop biti (1/1.5/2) parametreleri var. Sürücülerin bu parametreleri yongaya gerçekten uyguladığı (özellikle CH340 parite) kaynaktan incelenemedi; donanımda doğrulanmadı.
- FTDI latency timer pakette yok; kontrol transferiyle 2 ms yazılıyor (donanımda doğrulanmadı).
- USB takılma filtresi `MainActivity` öznitelikleriyle tanımlandı (manifestteki etkinliği MAUI üretiyor).
- İzin, açma, okuma/yazma, çıkarma ve hızlı yeniden açma: donanımda doğrulanmadı.


## Result (2026-12-30 21:01, sonnet)
Local build: dotnet ok

Android tarafında USB-OTG RS485 katmanı yazıldı ve derlendi (0 uyarı, 0 hata). Telefonla ve çeviriciyle donanımda doğrulanmadı; CH340 gibi yongalarda paritenin gerçekten uygulandığı da incelenemedi.
STATUS: SUCCESS
Files changed:
- `Directory.Packages.props`
- `src/MyG.DriveAssistant.Mobile/MyG.DriveAssistant.Mobile.csproj`
- `src/MyG.DriveAssistant.Mobile/Services/UsbPortCatalog.cs` (yeni)
- `src/MyG.DriveAssistant.Mobile/Services/UsbSerialSession.cs` (yeni)
- `src/MyG.DriveAssistant.Mobile/Platforms/Android/AndroidManifest.xml`
- `src/MyG.DriveAssistant.Mobile/Platforms/Android/MainActivity.cs`
- `src/MyG.DriveAssistant.Mobile/Platforms/Android/Resources/xml/device_filter.xml` (yeni)
- `tasks/T198-mobil-usb-seri.md` (Result bölümü)
Build/Test: `dotnet build src/MyG.DriveAssistant.Mobile/MyG.DriveAssistant.Mobile.csproj -v q -nologo`: başarılı, 0 uyarı, 0 hata. Test çalıştırılmadı.
Remaining: İzin, açma, okuma/yazma, çıkarma, hızlı yeniden açma, parite/stop biti ve FTDI latency ayarı donanımda doğrulanmadı.
