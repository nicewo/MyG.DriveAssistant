# MyG Drive Assistant — çalışma notları

- Kullanıcıyla **Türkçe** konuş. Teknik konuda gerçek bağlantı/parametre/protokol ayrıntısı ver; pratik ol.
- Commit'ler kullanıcının kimliğiyle: `Muhammed Yusuf GÜLTEKİN <58663093+nicewo@users.noreply.github.com>`. Commit/PR'lara **Claude/Anthropic atfı ekleme** (Co-Authored-By, "Generated with Claude Code" yok).
- Tasarım kararlarında önerdiğin seçeneği uygula, "X seçtim çünkü …, devam" de; soru sorup bekleme.
- En güncel .NET/paket sürümleri tercih edilir.
- Plan ve kararlar: `docs/CLAUDE_DEVELOPMENT_PLAN.md` — işe başlamadan oku, ilerledikçe güncelle. Güvenlik ilkeleri değiştirilemez.
- Yayın: `main`'e push → GitHub Actions derler, test eder, `src/` değiştiyse Velopack paketini Release olarak yayınlar (sürüm `0.1.<run>`); kurulu programlar otomatik güncellenir. Ayrıca elle derleyip yayınlama.
- Doğrulama: Linux'ta `dotnet build MyG.DriveAssistant.slnx` (EnableWindowsTargeting açık) ve `dotnet test --solution MyG.DriveAssistant.slnx`. WPF çalıştırılamaz; arayüz değişikliklerini kullanıcıya denet.
- Tasarım şablonu: koyu antrasit `#16191D`, kart `#1F2329`, elektrik mavisi `#2D9CFF`, turuncu `#FF8A1F`; stiller `App.xaml`'da (MyG Com Manager ile aynı).
- Modbus katmanı `src/MyG.DriveAssistant.Core/Modbus` (MyG Com Manager'dan): RTU/ASCII master, ScanPlan (otomatik algılama), ModbusBulk/Snapshot (toplu oku/yaz, CSV). Yeniden yazma, kullan.
- Sitede ürün kartı: nicewo/mygultekin-site `index.html` (MyG Com Manager kartı örnek alınır) — ilk kullanılabilir sürümde eklenecek.
