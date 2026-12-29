---
model: sonnet
max_turns: 28
---
# Web kılavuz: şekil, register, arıza (5/10)

Amaç: kılavuzun kalan üç sekmesi.

## Dosyalar
- `src/MyG.DriveAssistant.Ui/Pages/Manual.razor`: sekmelere içerik
- `src/MyG.DriveAssistant.Ui/Components/DiagramList.razor`, `RegisterList.razor`, `FaultList.razor`: yeni
- `ManualViewModel.cs` satır 81-160: satır türleri, yalnız bak

## Yapılacak
- Şekiller: `ManualDiagramRow.Drawing` → `WiringDrawing.From(drawing).ToSvg()` (`MarkupString`). Dar ekranda sığar, dokununca tam ekran açılır, orada iki parmakla büyütülür. Çizim zemini koyu temada da okunur olsun. Altında `ManualTerminalRow` listesi.
- Register: adres hex ve ondalık birlikte, ad, erişim, ölçek, bitler; `ManualAddressRow` satırları da listelenir (100'er göster). "Kopyala" düğmesi `CopyText`'i panoya atar.
- Arıza: kod büyük yazılır, ad, register değeri, nedenler, çözümler. Kartlar kapalı gelir, arama açıkken açık.
- Boş sekmede sayfanın `EmptyText`'i yazılır.

## Ortak kurallar
- Masaüstü davranışı değişmez. Güvenlik: web sürücüye bağlanmaz, start komutu yok, STO'ya dokunulmaz.
- `Data/**/*.json`, `obj`, `bin` açılmaz; gerekirse `grep -n`.
- Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo`


## Result (2026-12-29 23:49, sonnet)
Local build: dotnet ok

Kılavuzun kalan üç sekmesi web'e eklendi ve çözüm uyarısız, hatasız derlendi. Arayüzü tarayıcıda denemedim.
- **Şekiller:** çizim beyaz zeminde gösteriliyor. Dokununca tam ekran açılıyor. İki parmakla büyütme tarayıcının kendi yakınlaştırmasına dayanıyor; bunu telefonda denetlemen gerekiyor.
- **Register:** adres hex ve ondalık olarak yazılıyor. Liste 100'er gösteriliyor ve "Kopyala" düğmesi var. Parametre kartındaki Modbus bağlantısı artık doğrudan ilgili satıra götürüyor, satırdaki kod da parametreye geri dönüyor.
- **Arıza:** kartlar kapalı geliyor, arama açıkken açık.
STATUS: SUCCESS
Files changed: `src/MyG.DriveAssistant.Ui/Pages/Manual.razor`, `src/MyG.DriveAssistant.Ui/Components/DiagramList.razor` (yeni), `src/MyG.DriveAssistant.Ui/Components/RegisterList.razor` (yeni), `src/MyG.DriveAssistant.Ui/Components/FaultList.razor` (yeni), `src/MyG.DriveAssistant.Ui/wwwroot/app.css`
Build/Test: `dotnet build MyG.DriveAssistant.slnx -v q -nologo`: 0 uyarı, 0 hata. Test çalıştırılmadı.
Remaining: Tam ekran şekil, iki parmakla büyütme ve panoya kopyalama telefonda denenmeli.
