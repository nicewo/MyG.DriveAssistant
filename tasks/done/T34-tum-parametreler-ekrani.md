model: opus
max_turns: 80

# "Tüm parametreler" düğmesi ve kılavuz ekranı

Kullanıcının isteği: sihirbazın her sayfasında, altta Geri / İleri'nin yanında "Tüm parametreler" düğmesi olsun. Basınca seçili sürücünün kılavuzundaki bütün parametreler, kılavuz okur gibi ama bizim tasarımımızla görünsün. Veri T33'teki `ManualCatalog`'dan gelir.

## Düğme
- `Views/WizardView.xaml` alt çubuğu: Geri solda, İleri sağda kalır, "Tüm parametreler" aralarında. Altı adımın hepsinde aynı yerde.
- Sürücü seçili değilken pasif, ipucu: "Önce sürücü seç". Kısayol F1.

## Ekran
- Pencerenin içinde, sihirbazın üstünü tamamen kaplayan görünüm (ayrı pencere değil). "Kapat" ya da Esc ile kullanıcı kaldığı adıma, girdiği hiçbir değer kaybolmadan döner. Esc önce doluysa aramayı temizler.
- Üst: marka + seri, kılavuz adı/revizyonu, parametre sayısı, arama kutusu (açılınca odak burada).
- Sol: grup listesi (kod, ad, sayı). Tıklayınca o gruba gider; sağ taraf kaydıkça etkin grup işaretlenir.
- Sağ: gruplar başlıklarıyla arka arkaya, baştan sona kesintisiz okunur. Her parametre: kod (Mono), ad, fabrika değeri, aralık + birim, Modbus adresi, "çalışırken değişir / durdurarak değişir" işareti, altında açıklama, seçenekler (değer – anlam tablosu), notlar, varsa model kısıtı ve kılavuz sayfası. Hiçbir metin "…" ile kesilmez, gerektiğinde alt satıra geçer. Boş alanın satırı hiç çizilmez.
- Teknisyen için: seçili tarifin değiştirdiği parametrelerde turuncu "Bu kurulumda: <değer>" işareti ve "Yalnız bu kurulumdakiler" süzgeci. Plan hazır değilse ikisi de görünmez.
- Adres, kod ve açıklama seçilip kopyalanabilsin (salt okunur metin); parametre başına ayrı düğme koyma.
- Durum satırı: tam liste değilse üstte turuncu tek satır: `BasicOnly` → "Bu serinin tam listesi henüz eklenmedi; yalnız kurulumda kullanılan parametreler görünüyor.", `Partial` → eksik bölümler yazılır. Eksik liste asla tam gibi gösterilmez.
- Arama sonucu yoksa ne arandığını söyleyen kısa metin ve "Aramayı temizle".
- Bu ekran salt okunurdur: sürücüye yazmaz, bağlantıya dokunmaz.

## Sayfalar
Ekranın üstünde sekmeler vardır; her konu AYRI sayfadır:
1. **Parametreler** (yukarıda anlatılan, açılışta gelen sayfa)
2. **Bağlantı şekilleri**: `diagrams` sırayla, başlık + çizim + notlar + kılavuz sayfası; altında bütün klemenslerin tablosu (ad, açıklama, gerilim/akım). Çizimler `WiringView` ile, sihirbazdaki çizimlerle aynı görünümde. Şekil verisi yoksa bu sayfada yalnız klemens tablosu ve "Bu serinin bağlantı şekilleri henüz eklenmedi" yazar.
3. **Register adresleri**: üstte `addressing` açıklaması; komut, izleme ve arıza register'ları (adres hex ve ondalık, ad, oku/yaz, ölçek, birim, bit anlamları). Altında adresi olan bütün parametrelerin adres listesi (adres, kod, ad). PLC programlayan kişi satırları seçip kopyalayabilsin.
4. **Arıza kodları**: kod, ad, olası nedenler, ne yapılacağı. Veri yoksa sekme hiç görünmez.
- Arama kutusu ortaktır ve açık sayfada arar; öbür sayfalardaki sonuç sayısı sekme adının yanında görünür. "2103" ve "2103H" aynı register'ı bulur.
- Sayfa değişince kaydırma yeri korunur. Sol gruplar yalnız Parametreler sayfasındadır.
- Parametredeki adrese tıklayınca Register sayfasında o satıra, oradaki koda tıklayınca parametreye gider.

## Tasarım ve hız
- `App.xaml`'daki renk ve stiller kullanılır (koyu antrasit, elektrik mavisi, turuncu). Yeni renk ekleme.
- 1000+ parametrede açılış ve kaydırma takılmamalı: düz liste + sanallaştırma (`VirtualizingStackPanel`, Recycling, Pixel kaydırma). Aramada kısa gecikme (~150 ms).
- En küçük pencere boyutunda ve %150 ölçekte alt çubuk ve üst satır taşmamalı.

## Kod ve test
- Mantık ayrı `ViewModels/ManualViewModel.cs`; `WizardViewModel` yalnız seçili sürücüyü ve planı verir. Görünüm `Views/ManualView.xaml`.
- Testler: sayfa geçişi, sayfaya göre arama ve sonuç sayıları, verisi olmayan sayfanın davranışı, sürücü yokken pasif, açınca seçili sürücünün listesi, sürücü değişince yenilenmesi, arama, kurulum süzgeci, kapatınca adımın ve girilen değerlerin korunması.
- `Services/SmokeTest.cs`: bu ekranın görüntüsünü de alsın (dört sayfa ve arama yapılmış hâl).
- README'ye 1-2 satır ekle.

## Ortak kurallar
- Arayüz metinleri Türkçe. Yeni NuGet paketi eklenmez. Parametre verisi uydurulmaz.
- Hiçbir belgede veya commit metninde Claude/Anthropic adı geçmez.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo` ve `dotnet test --solution MyG.DriveAssistant.slnx --no-build`


## Result (2026-12-28 17:53, opus)
Local build: dotnet ok

Files changed:
- **New:** `src/MyG.DriveAssistant/ViewModels/ManualViewModel.cs`, `Views/ManualView.xaml` and `ManualView.xaml.cs`, `Services/SmokeManual.cs` (made-up "Deneme X1" data, used only by `--smoke` and tests), `tests/MyG.DriveAssistant.Core.Tests/ManualViewModelTests.cs`
- **Changed:** `Core/Drives/ManualSearch.cs`, `MainWindow.xaml`, `Services/SmokeTest.cs`, `ViewModels/MainViewModel.cs`, `Views/WiringView.cs`, `Views/WizardView.xaml`, the test `.csproj`, `README.md`, `docs/CLAUDE_DEVELOPMENT_PLAN.md`
- `tasks/T35` to `T45` showed up as untracked files during the session; I did not create them.
Build/Test:
- `dotnet build MyG.DriveAssistant.slnx -v q -nologo`: 0 warnings, 0 errors
- `dotnet test --solution MyG.DriveAssistant.slnx --no-build`: 618/618 passed
- `MyG.DriveAssistant.exe --smoke <folder>`: not run, because the command needed approval
Remaining:
- **The new screen has never been opened.** These are checked only by build and view-model tests, so run `--smoke` or look at them by hand:
  - layout, including the minimum window size and 150% scaling
  - scrolling speed with 1000+ parameters, and the group/address jumps
  - F1/Esc, focus and Ctrl+C row copy
- **Step kept on close:** only the smoke run checks this. The unit tests cover the entered values and the plan.
- **No real series has full manual data yet.** Every drive currently shows the basic list with the orange notice, and the "Arıza kodları" tab stays hidden.
