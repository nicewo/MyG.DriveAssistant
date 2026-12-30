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
