model: sonnet
max_turns: 25

# Kılavuz ekranı: arayüz denetimini düzelt, şekil boşluğunu kaldır

1. `src/MyG.DriveAssistant/Services/SmokeTest.cs`, `ManualFlow` sonu: `window.ManualHost.ClearValue(...)` ve `window.ManualHost.SetBinding(...)` satırları yerine tek satır: `window.ManualHost.DataContext = vm.Manual;`. Eski hâlinde denetim bir an `MainViewModel`'e bağlanıp 25 bağlama hatası veriyor, çıkış kodu 1 oluyor ve GitHub'daki yayın duruyor. Bu çözüm denendi: çıkış kodu 0.
2. Bağlantı şekilleri sayfasında başlık ile çizim arasında ~60 px boşluk var: başlık ekranda ayrıca yazıldığı hâlde `WiringDrawing.From(ManualDiagram)` çizimin içinde ona yer ayırıyor. Çizim ilk satırdan başlasın; notlar da ekranda ayrıca yazılıyorsa çizimde yer kaplamasın. `From(SetupPlan)` çıktısı değişmez.
3. İlgili testleri güncelle.

## Ortak kurallar
- Başka davranış değiştirme. Yeni NuGet paketi eklenmez.
- Hiçbir belgede veya commit metninde Claude/Anthropic adı geçmez.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo` ve `dotnet test --solution MyG.DriveAssistant.slnx --no-build`


## Result (2026-12-28 18:07, sonnet)
Local build: dotnet ok

`tasks/T49` düzeltmeleri yapıldı. Derleme komutu onay istediği için build ve test çalıştırılmadı.
- `SmokeTest.cs`: iki satır yerine `window.ManualHost.DataContext = vm.Manual;` kondu.
- `WiringDrawing.Manual.cs`: ekran başlığı ve notları zaten boşaltıp gönderiyor. Başlık boşken çizim artık yer ayırmıyor, ilk satır y=16'da (önce 76). Notlar boşken zaten yer kaplamıyordu. `From(SetupPlan)` değişmedi.
- `ManualTests.cs`: başlıksız ve notsuz çizim için bir test eklendi.
STATUS: SUCCESS
Files changed: src/MyG.DriveAssistant/Services/SmokeTest.cs, src/MyG.DriveAssistant.Core/Drives/WiringDrawing.Manual.cs, tests/MyG.DriveAssistant.Core.Tests/ManualTests.cs
Build/Test: not run (`dotnet build MyG.DriveAssistant.slnx -v q -nologo` onay gerektirdi)
Remaining: build, test ve arayüz denetimi çalıştırılmalı; şekil sayfasındaki boşluk ekranda gözle kontrol edilmedi
