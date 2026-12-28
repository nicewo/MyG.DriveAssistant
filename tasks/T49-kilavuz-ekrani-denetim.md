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
