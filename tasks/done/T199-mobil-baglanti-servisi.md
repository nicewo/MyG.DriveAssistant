---
model: sonnet
max_turns: 22
---
# Android: sürücü bağlantı servisi (5/7)

Amaç: ortak `DriveLinkViewModel` Android'de USB üzerinden çalışsın.

## Dosyalar
- `src/MyG.DriveAssistant.Mobile/Services/AndroidDriveLinkHost.cs` (yeni), `MauiProgram.cs`
- `src/MyG.DriveAssistant.Ui/MyG.DriveAssistant.Ui.csproj`: `..\MyG.DriveAssistant\ViewModels\DriveLinkViewModel.cs` diğer iki görünüm modeli gibi `Compile Include ... Link` ile eklenir
- `src/MyG.DriveAssistant/Services/DriveLinkHost.cs`: örnek, yalnız bak
- `src/MyG.DriveAssistant.Mobile/Services/UsbSerialSession.cs`, `UsbPortCatalog.cs`: hazır, kullan

## Yapılacak
- `AndroidDriveLinkHost : IDriveLinkHost`. `OpenAsync`: `ModbusMaster { Ascii = combo.Protocol == ScanProtocol.Ascii, SkipEcho = true }`, `DataReceived` → `master.Feed`, `Faulted` → `MainThread` üzerinde `lost(reason)`, dönüş `new DriveLine(combo, master, session.WriteAsync, session.DisposeAsync)`.
- `ConfirmAsync`: `DisplayAlert` benzeri iki düğmeli pencere ("Yaz" / "Vazgeç"); uzun fark listesi kaydırılabilir olmalı, sığmıyorsa ayrı modal sayfa. Pencere kapatılırsa sonuç `false`.
- `SaveBackup`: `AppDataDirectory/yedek`, masaüstüyle aynı dosya adı, .json + .csv. `OpenBackupAsync`: önce bu klasördeki yedeklerin listesi, "Başka dosya" ile `FilePicker`.
- `Log`: `AppDataDirectory/gunluk.txt`, en çok 1 MB.
- `DriveLinkViewModel` tekil servis olarak yalnız Mobile'da kaydedilir. Web'e KAYDEDİLMEZ.
- Bağlıyken ekran açık kalır (`DeviceDisplay.KeepScreenOn`).

## Ortak kurallar
- `Data/**/*.json`, `obj`, `bin` açılmaz; gerekirse `grep -n`. Güvenlik: start komutu hiçbir yerde yazılmaz, STO parametresine dokunulmaz.
- Belge ve commit metninde yapay zekâ adı geçmez. Donanım gerektiren sonuç "donanımda doğrulanmadı" diye yazılır.

## Verify
`dotnet build src/MyG.DriveAssistant.Mobile/MyG.DriveAssistant.Mobile.csproj -v q -nologo`


## Result (2026-12-30 21:02, sonnet)
Local build: dotnet ok

STATUS: SUCCESS
Files changed: `src/MyG.DriveAssistant.Mobile/Services/AndroidDriveLinkHost.cs` (yeni), `src/MyG.DriveAssistant.Mobile/MauiProgram.cs`, `src/MyG.DriveAssistant.Ui/MyG.DriveAssistant.Ui.csproj`
Build/Test: `dotnet build src/MyG.DriveAssistant.Mobile/MyG.DriveAssistant.Mobile.csproj -v q -nologo` başarılı (0 uyarı, 0 hata); test çalıştırılmadı
Remaining: USB bağlantısı, onay ve yedek pencereleri, ekranın açık kalması donanimda dogrulanmadi
