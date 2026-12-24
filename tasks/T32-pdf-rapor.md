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
