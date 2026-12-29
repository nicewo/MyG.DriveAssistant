---
model: sonnet
max_turns: 30
---
# Web sihirbaz: sonuç ve rapor (7/10)

Amaç: pano başında parametreleri tek tek girip işaretlemek, bağlantı şemasını görmek, raporu göndermek.

## Dosyalar
- `src/MyG.DriveAssistant.Ui/Components/ResultStep.razor`: yeni; `src/MyG.DriveAssistant.Ui/Pages/Wizard.razor`: 3. adıma koy
- `src/MyG.DriveAssistant.Ui/wwwroot/app.js`: dosya indirme / paylaşma / pano

## Yapılacak
- `IsReady` değilse yalnız `Problems` görünür; parametre ve şema gösterilmez.
- `Advice` uyarıları en üstte, kapatılamaz. Profilin `EntrySteps` ve `FactoryReset` bilgisi açılır bölümde.
- Parametreler (`Rows`): kod, ad, değer (`Item.ValueText`) büyük, anlam, fabrika değeri; `Item.Parameter.EnterFirst` ve `PanelOnly` belirtilir. Satıra dokununca `IsDone`. `ProgressText` yapışkan görünür. Sıra değiştirilmez.
- Şema: `WiringDrawing.From(Plan).ToSvg()`. `HasRegisters` ise `Plan.Registers` tablosu.
- Rapor: `Customer`, `Machine`, `DriveSerial`, `Technician`; `SetupReport.ToHtml(Plan, ReportInfo, DoneCodes, VerifiedCodes, sürüm, SelectedDriveBadge)`. "Paylaş" `navigator.share` ile dosya gönderir, desteklenmiyorsa indirir. "Yazdır / PDF" raporu yeni pencerede yazdırır.
- "Listeyi kopyala": `ListAsText()`.
- Ekran kapanmasın: destek varsa Wake Lock, yalnız bu adımda.

## Ortak kurallar
- Masaüstü davranışı değişmez. Güvenlik: web sürücüye bağlanmaz, start komutu yok, STO'ya dokunulmaz.
- `Data/**/*.json`, `obj`, `bin` açılmaz; gerekirse `grep -n`.
- Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo`
