---
model: sonnet
max_turns: 25
---
# Lisans ve üçüncü taraf bildirimleri

Amaç: repoda ve kurulan uygulamada lisans durumu açık ve tutarlı olsun.
- Lisans: **GPL-3.0-or-later**. Metin hazır: `tasks/ref/GPL-3.0.txt`. OKUMA ve yeniden yazma; şu komutla köke taşı: `node -e "require('fs').renameSync('tasks/ref/GPL-3.0.txt','LICENSE')"` (node yoksa `python -c "import os;os.replace('tasks/ref/GPL-3.0.txt','LICENSE')"`).
- README "Lisans" bölümü: GPL-3.0-or-later, telif satırı, `LICENSE` ve `THIRD-PARTY-NOTICES.md` bağlantısı. Lisans seçilmediğini söyleyen eski metin varsa kaldır.
- `THIRD-PARTY-NOTICES.md`: kurulumla dağıtılan paketlerin adı, sürümü, lisansı, bağlantısı. Dosya varsa yalnız eksikleri tamamla. Sürümleri `Directory.Packages.props` / `.csproj` dosyalarından al; test paketleri yazılmaz.
- Bilinen lisanslar (bunları kullan, araştırma yapma): .NET Runtime / WPF / System.* / Microsoft.Data.Sqlite / DocumentFormat.OpenXml / CommunityToolkit.Mvvm / Velopack / QRCoder / PDFsharp-MigraDoc / ClosedXML = MIT; HidSharp / PdfPig / ZXing.Net / Serilog / SQLitePCLRaw = Apache-2.0; SQLite = public domain; Dirkster.AvalonDock = Ms-PL. Listede olmayan bir paketin lisansını UYDURMA: tabloya "doğrulanmadı" yaz ve Remaining'de bildir.
- Lisans dosyası ve `THIRD-PARTY-NOTICES.md` ana uygulama projesinin publish çıktısına kopyalansın (`<None Include=... CopyToPublishDirectory="PreserveNewest" Link=... />`).
- Uygulamada Hakkında penceresi veya sürüm yazan bir ayar alanı varsa oraya tek satır lisans bilgisi ekle; yoksa yeni ekran yapma.

## Ortak kurallar
- Arayüz metinleri Türkçe; mevcut stil kullanılır. Yeni NuGet paketi eklenmez.
- Telif satırı: `© 2026 Muhammed Yusuf Gültekin (MYG TECH)`. Üçüncü taraf telif/lisans bildirimleri silinmez, değiştirilmez.
- Hiçbir belgede veya commit metninde Claude/Anthropic adı geçmez.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo`


## Result (2026-12-24 22:53, sonnet)
Local build: dotnet ok

STATUS: SUCCESS
Files changed: LICENSE (taşındı: tasks/ref/GPL-3.0.txt → LICENSE), README.md (Lisans bölümü), THIRD-PARTY-NOTICES.md (yeni), src/MyG.DriveAssistant/MyG.DriveAssistant.csproj (LICENSE ve bildirim dosyası için publish kopyası), src/MyG.DriveAssistant/MainWindow.xaml (başlık altındaki satıra "GPL-3.0-or-later")
Build/Test: `dotnet build MyG.DriveAssistant.slnx -v q -nologo` başarılı, 0 uyarı, 0 hata. Test çalıştırılmadı. Arayüz değişikliği (başlık satırı) WPF'de görülmedi, kullanıcı denetlemeli.
Remaining: Listede olmayan paket yok. README'de eski "lisans seçilmedi" metni yoktu. THIRD-PARTY-NOTICES.md'ye .NET Runtime, System.IO.Ports, System.Management, CommunityToolkit.Mvvm ve Velopack yazıldı. System.IO.Ports ile System.Management lisansı (MIT) görev listesindeki "System.*" maddesine dayanıyor, ayrıca doğrulanmadı.
