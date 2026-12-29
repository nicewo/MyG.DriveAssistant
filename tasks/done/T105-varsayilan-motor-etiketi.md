---
model: sonnet
max_turns: 28
---
# Motor etiketine varsayılan değer (3/3)

Amaç: motor sayfası dolu gelsin; kullanıcı isterse değiştirsin, istemezse doğrudan geçsin.

## Dosyalar
- `src/MyG.DriveAssistant/ViewModels/WizardViewModel.cs`: motor alanları, `OnSelectedSupplyChanged`, `Rebuild`, `Apply(SetupFile)`
- `src/MyG.DriveAssistant/Views/WizardView.xaml`: satır ~253-274
- `src/MyG.DriveAssistant.Ui/Components/MotorStep.razor`
- `src/MyG.DriveAssistant.Core/Drives/SetupReport.cs`
- `tests/MyG.DriveAssistant.Core.Tests/WizardViewModelTests.cs`

## Yapılacak
- Varsayılan: 0,75 kW, 50 Hz, 1410 d/dk. Besleme sınıfının `MaxMotorVoltage` değeri 380 V ve üstüyse 400 V / 1,9 A (yıldız), altındaysa 230 V / 3,3 A (üçgen). Sınıf seçilmemişse 400 V.
- Kullanıcı motor alanlarından birini değiştirene kadar besleme sınıfı değişince varsayılan yenilenir; değiştirdikten sonra hiçbir alanın üstüne yazılmaz.
- `IsDefaultMotor`: beş alan da varsayılandaysa true. Ayar dosyasından gelen değerler kullanıcı değeri sayılır.
- `IsDefaultMotor` iken motor ve sonuç sayfasında, raporda sarı uyarı: "Varsayılan motor değerleri kullanılıyor (0,75 kW, 1,9 A). Motor farklıysa etiketten gir; akım ve termik koruma buna göre ayarlanır." İlerlemeyi engellemez, onay istemez.
- "Varsayılana dön" düğmesi. Alana dokununca metnin tamamı seçilsin ki yazınca eskisi silinsin.
- Etiket uyumsuzluğu denetimi (`MotorNameplate.Check`) aynen çalışır: gücü değiştirip akımı eski bırakan kişi uyarılmalı.

## Kabul
- Test: hiç dokunmadan plan `IsReady`; 230 V sınıfında 3,3 A; elle girilen değer besleme değişince korunur; 5,5 kW + 1,9 A uyarı ya da hata verir.

## Ortak kurallar
- Program register'lara yazmaz, start komutu vermez; bu ilke değişmez.
- `obj`, `bin` ve `Data` dosyalarının tamamı açılmaz; `grep -n` kullan.
- Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo` ve `dotnet test --solution MyG.DriveAssistant.slnx --no-build`


## Result (2026-12-30 00:31, sonnet)
Local build: dotnet ok

Motor sayfası artık varsayılan değerlerle dolu geliyor: 0,75 kW, 50 Hz, 1410 d/dk; besleme sınıfına göre 400 V / 1,9 A ya da 230 V / 3,3 A. Hiçbir alana dokunmadan plan hazır oluyor.
- **Uyarı:** Varsayılan değerler kullanıldığı sürece motor sayfasında, sonuç sayfasında ve raporda görünüyor; ilerlemeyi engellemiyor. Uygulamadaki mevcut uyarı rengini (turuncu/amber) kullandım. Raporda diğer "Warning" uyarıları da artık aynı renkte.
- **Ayar dosyası:** Dosyadan gelen değerler, varsayılanla aynı olsa bile kullanıcı değeri sayılıyor ve uyarı çıkmıyor. Yani hiç dokunmadan kaydedilen bir ayar tekrar açıldığında uyarı görünmez.
- **Elle denenmesi gereken:** WPF ve web arayüzünü çalıştırmadım. "Varsayılana dön" düğmesine ve alana tıklayınca metnin tamamının seçilmesine bakman gerekiyor.
STATUS: SUCCESS
Files changed: src/MyG.DriveAssistant/ViewModels/WizardViewModel.cs, src/MyG.DriveAssistant/Views/WizardView.xaml, src/MyG.DriveAssistant/Views/WizardView.xaml.cs, src/MyG.DriveAssistant.Ui/Components/MotorStep.razor, src/MyG.DriveAssistant.Ui/Pages/Wizard.razor, src/MyG.DriveAssistant.Core/Drives/SetupReport.cs, tests/MyG.DriveAssistant.Core.Tests/WizardViewModelTests.cs
Build/Test: `dotnet build MyG.DriveAssistant.slnx -v q -nologo`: 0 uyarı, 0 hata; `dotnet test --solution MyG.DriveAssistant.slnx --no-build`: 639/639 başarılı
Remaining: arayüz davranışı elle denenmedi (WPF ve web)
