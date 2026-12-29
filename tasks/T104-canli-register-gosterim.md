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
