---
model: sonnet
max_turns: 28
---
# Anlık izleme register'ları: gösterim (2/3)

Amaç: PLC programcısı akım, frekans ve devir adreslerini sonuç sayfasında ilk bakışta görsün.

## Dosyalar
- `src/MyG.DriveAssistant.Core/Drives/SetupPlan.cs`: `Registers` (satır ~32)
- `src/MyG.DriveAssistant.Core/Drives/SetupReport.cs`: satır ~69
- `src/MyG.DriveAssistant/Views/WizardView.xaml`: satır ~458 (`Wizard.HasRegisters`)
- `src/MyG.DriveAssistant.Ui/Components/ResultStep.razor`: `Plan.Registers` tablosu
- testler

## Yapılacak
- `SetupPlan.LiveRegisters`: `Kind` dolu olanlar, sıra frekans, akım, devir. `OtherRegisters`: kalanlar. İkisi de `Registers`'ın süzgeçlerine uyar.
- `SetupPlan.SpeedHint` (string?): plan register gösteriyorsa, `MotorSpeed` yoksa ve motor hızı ile frekansı > 0 ise: "Devir register'ı yok. Yaklaşık devir = çıkış frekansı (Hz) × 28,2 (motor etiketi 1410 d/dk, 50 Hz)". Katsayı = hız / frekans, 1 ondalık, Türkçe virgül. Aksi hâlde null.
- Web, masaüstü ve raporda önce "Anlık izleme (oku)" başlığı: ad, adres hex ve ondalık (`2104H · 8452`), ölçek açıklaması; altında `SpeedHint`; sonra diğer register'lar.
- Web'de adrese dokununca ondalık adres panoya kopyalanır.
- Not satırı: "FC03 ile okunur. Cevap kaymış geliyorsa PLC'nin adresi 1 eksik ya da fazla isteyip istemediğine bak."

## Kabul
- Test: MS300'de üç satır doğru sırada ve `SpeedHint` null; VFD-E'de iki satır ve katsayı doğru; register göstermeyen tarifte ikisi de boş.

## Ortak kurallar
- Program register'lara yazmaz, start komutu vermez; bu ilke değişmez.
- `obj`, `bin` ve `Data` dosyalarının tamamı açılmaz; `grep -n` kullan.
- Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo` ve `dotnet test --solution MyG.DriveAssistant.slnx --no-build`


## Result (2026-12-30 00:30, sonnet)
Local build: dotnet ok

Sonuç sayfasında artık önce "Anlık izleme (oku)" bölümü geliyor: frekans, akım ve devir adresleri hex ve ondalık gösteriliyor. Bu web, masaüstü ve raporda aynı. Devir register'ı olmayan sürücüde yaklaşık devir ipucu çıkıyor, web'de adrese dokununca ondalık adres kopyalanıyor. Arayüz çalıştırılmadı; WPF ve web görünümünü gözle kontrol et.
- "Diğer register'lar" tablosunda da adres artık `2000H · 8192` biçiminde. Eski `0x2000` biçimini arayan rapor testini buna göre güncelledim.
- Sütun sırası web ve raporda Ad, Adres, Açıklama oldu.
STATUS: SUCCESS
Files changed: src/MyG.DriveAssistant.Core/Drives/SetupPlan.cs, src/MyG.DriveAssistant.Core/Drives/DriveProfile.cs, src/MyG.DriveAssistant.Core/Drives/SetupReport.cs, src/MyG.DriveAssistant/Views/WizardView.xaml, src/MyG.DriveAssistant.Ui/Components/ResultStep.razor, src/MyG.DriveAssistant.Ui/wwwroot/app.css, tests/MyG.DriveAssistant.Core.Tests/DriveCatalogTests.cs, tests/MyG.DriveAssistant.Core.Tests/WizardViewModelTests.cs
Build/Test: `dotnet build MyG.DriveAssistant.slnx -v q -nologo` 0 uyarı, 0 hata; `dotnet test --solution MyG.DriveAssistant.slnx --no-build` 634/634 başarılı
Remaining: WPF ve web görünümü gözle kontrol edilmedi; PLC tarafında adres kayması donanimda dogrulanmadi
