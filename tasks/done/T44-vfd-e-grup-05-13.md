model: sonnet
max_turns: 60

# VFD-E kılavuz verisi: parametre grupları 05–13

VFD-E kılavuzunun metni `logs/kilavuz/vfd-e.txt` içinde. Parametre özet tablosu sayfa 57-92. Bu tablodan grup 05–13 arasındaki BÜTÜN parametreleri gir.
- Sayfaları oku: `python logs/kilavuz/kapsam.py sayfa vfd-e 57 61` (en çok 5 sayfa birden).
- Her grubu ayrı dosyaya yaz: `logs/kilavuz/parca/vfd-e-<grup>.json`. Bir dosya = bir `ManualGroup` nesnesi (`code`, `name`, `description`, `parameters`); alanlar için `src/MyG.DriveAssistant.Core/Drives/DriveManual.cs`. Bir grubu bitirince kaydet, sonra sıradakine geç.
- `address` YAZMA, betik koddan hesaplar. `range` ve `default` kılavuzdaki değer; gerilim sınıfına ya da modele göre değişiyorsa hepsi yazılır. Çalışırken değişen parametrede (tablodaki işaret) `runChange: true`, öbürlerinde false.
- Seçeneklerin hepsi `options`'a girer; hiçbiri "vb." diye kısaltılmaz. Aynı seçenek listesini paylaşan parametrelerde (çok fonksiyonlu girişler gibi) liste her parametrede tekrar yazılır; bunun için kısa bir python betiği kullanabilirsin.
- Metin tablosunda satırlar kayık olabilir: kod, adının ve seçeneklerinin dikey ortasında durur. Belirsizse aynı parametrenin ayrıntılı anlatım sayfasına bak (dosyada kodu ara).
- `description` her parametrede dolu olur: ne işe yaradığı, ne zaman değiştirildiği, hangi parametreyle birlikte çalıştığı (1-3 cümle). Kaynak ayrıntılı anlatım bölümü, yaklaşık sayfa 98-245. Orada formül, sınır, uyarı varsa `notes`'a girer. Ayrıntılı bölümde de anlatılmayan parametrede addan çıkan tek cümle yeter.
- Kontrol: `python logs/kilavuz/kapsam.py denetle vfd-e 05 13` eksik 0 olana kadar. "TABLODA BULUNAMADI" çıkan kod kılavuzda gerçekten varsa kalır, yoksa silinir. Kılavuzda ayrılmış (reserved) olan kod da "Ayrılmış" adıyla girilir.
- En son: `python logs/kilavuz/kapsam.py birlestir vfd-e`. Bu, `Data/manuals/delta/vfd-e.json` dosyasını üretir; o dosya elle düzenlenmez.

## Ortak kurallar
- Yalnız kılavuzda görülen yazılır. Okunamayan ya da belirsiz değer UYDURULMAZ: `notes`'a "Kılavuzdan okunamadı, sayfa N" yazılır.
- Açıklamalar kendi Türkçe cümlelerimizle kısa ve teknik yazılır; kılavuz cümleleri çevrilip kopyalanmaz. Kod, sayı, birim, klemens ve panel yazıları aynen kalır.
- `logs/` git'e girmez; kılavuz metnini `logs/` dışına kopyalama. `src/**/*.cs` ve profil dosyaları değişmez.
- `page` PDF sayfa numarasıdır (`sayfa` komutunun yazdığı numara).
- Hiçbir belgede veya commit metninde Claude/Anthropic adı geçmez.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo` ve `dotnet test --solution MyG.DriveAssistant.slnx --no-build`


## Result (2026-12-28 18:37, sonnet)
Local build: dotnet ok

VFD-E grup 05–13 girildi: 187 parametrenin tamamı var, eksik kod yok. Veriler kılavuz metninden alındı, donanimda dogrulanmadi.
- **Çalışırken değiştirme işareti:** Tablodaki işaret kılavuz metninden okunamıyor. Grup 00–04'teki yöntemi seçtim, çünkü değer uydurmak istemedim: yazılabilir parametrelerde `runChange` boş bırakıldı ve `notes`'a "okunamadı, sayfa N" yazıldı. Salt okunur ve ayrılmış parametrelerde `false`.
- **Kılavuz içi çelişkiler:** İlgili parametrelerin `notes` alanına yazıldı (06.15, 07.19/07.26/07.33, 07.31, 08.22 ve arıza kodu 31).
- **VFD\*E\*C CANopen parametreleri:** 09.20–09.27 yalnız sayfa 238'deki ek tabloda var (09.12–09.19 orada ayrılmış görünüyor). Görev sayfa 57–92 tablosunu istediği için girmedim.
STATUS: SUCCESS
Files changed: src/MyG.DriveAssistant.Core/Data/manuals/delta/vfd-e.json (betikle üretildi); git dışı: logs/kilavuz/parca/vfd-e-05..13.json ve _vfde_05..13.py
Build/Test: `python logs/kilavuz/kapsam.py denetle vfd-e 05 13` → eksik 0; `dotnet build MyG.DriveAssistant.slnx -v q -nologo` → 0 uyarı, 0 hata; `dotnet test --solution MyG.DriveAssistant.slnx --no-build` → 619/619 başarılı
Remaining: `runChange` işareti PDF'ten gözle kontrol edilmeli; CANopen 09.20–09.27 girilmedi; vfd-e.json'da klemens tablosu, bağlantı şekilleri, register adresleri ve arıza kodları hâlâ eksik (bu görevin kapsamı dışında)
