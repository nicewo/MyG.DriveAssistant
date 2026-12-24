# PDF rapor
model: sonnet
max_turns: 30

Rapor şimdi yalnız HTML (`src/MyG.DriveAssistant/ViewModels/MainViewModel.cs` satır ~94, `Core/Drives/SetupReport.cs`). Kaydet penceresine PDF seçeneği ekle ve varsayılan yap.
- `Services/PdfExport.cs`: HTML'i geçici dosyaya yazar, Windows'taki Microsoft Edge ile basar: `msedge.exe --headless=new --disable-gpu --no-first-run --user-data-dir=<geçici klasör> --no-pdf-header-footer --print-to-pdf="<hedef>" "file:///<geçici>"`. Edge yolu: Program Files (x86) ve Program Files altında `Microsoft\Edge\Application\msedge.exe`.
- 30 sn zaman aşımı; Edge yoksa ya da PDF oluşmazsa HTML kaydedilir ve kullanıcıya söylenir. Geçici dosyalar silinir. Arayüz donmaz.
- Rapor CSS'inde `@page` A4 kenar boşlukları ve tablo/şema sayfa bölünmesi (`break-inside: avoid`) ayarlansın.
- Edge yolunu bulma ve argüman oluşturma test edilir.
- README ve planda "PDF rapor" maddesini tamamlandı yap.

## Ortak kurallar
- Arayüz metinleri Türkçe, mevcut tema ve stil kaynakları kullanılır. Yeni NuGet paketi yalnız görev açıkça isterse.
- Kayıtlı ayar ve dosya biçimleri geriye uyumlu kalır (yeni alanlar isteğe bağlı).
- Yeni mantık arayüzden ayrı bir sınıfta olur ve test edilir.
- Kullanıcıya görünen yeni özellik README'ye 1-2 satırla eklenir. Uydurma teknik veri (register, sipariş no, arıza kodu) yazılmaz.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo` ve `dotnet test --solution MyG.DriveAssistant.slnx --no-build`


## Result (2026-12-24 21:41, sonnet)
Local build: dotnet ok

Kaydet penceresi artık PDF'i varsayılan seçenek olarak sunuyor. HTML ikinci seçenek olarak duruyor. Derleme ve 569 testin hepsi geçti. Gerçek Edge ile PDF basımı denenmedi, donanimda dogrulanmadi.
- **PDF üretimi:** Edge'i `msedge.exe --headless=new …` argümanlarıyla ayrı işlemde çalıştırıyor, bu yüzden arayüz donmuyor. Zaman aşımı 30 sn. Edge yoksa, süre dolarsa ya da PDF oluşmazsa HTML kaydediliyor ve kullanıcıya mesaj çıkıyor. Geçici dosyalar siliniyor.
- **Konum farkı:** `PdfExport` görevdeki gibi `Services/` altında değil, `Core/Drives/PdfExport.cs` içinde. Test projesi yalnız Core'a referans veriyor; Edge yolu bulma ve argüman oluşturma ancak böyle test edilebildi.
- **Rapor CSS'i:** `@page` A4 kenar boşlukları ayarlandı. Yazdırmada gövde kenar boşluğu sıfırlandı, böylece kenar boşluğu iki kez uygulanmıyor. Şema ve imza tablosu sayfa arasında bölünmüyor.
- **README ve plan:** README'de PDF cümlesi güncellendi, "henüz yok" maddesi silindi. Plandaki "PDF rapor" maddesi tamamlandı olarak işaretlendi.
STATUS: SUCCESS
Files changed: src/MyG.DriveAssistant.Core/Drives/PdfExport.cs (yeni), src/MyG.DriveAssistant.Core/Drives/SetupReport.cs, src/MyG.DriveAssistant/ViewModels/MainViewModel.cs, tests/MyG.DriveAssistant.Core.Tests/PdfExportTests.cs (yeni), README.md, docs/CLAUDE_DEVELOPMENT_PLAN.md
Build/Test: `dotnet build MyG.DriveAssistant.slnx -v q -nologo` başarılı; `dotnet test --solution MyG.DriveAssistant.slnx --no-build` 569/569 başarılı
Remaining: gerçek Edge ile PDF basımı denenmedi (donanimda dogrulanmadi)
