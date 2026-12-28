---
model: sonnet
max_turns: 60
---
# VFD-E kılavuz verisi: parametre grupları 00–04

VFD-E kılavuzunun metni `logs/kilavuz/vfd-e.txt` içinde. Parametre özet tablosu sayfa 57-92. Bu tablodan grup 00–04 arasındaki BÜTÜN parametreleri gir.
- Sayfaları oku: `python logs/kilavuz/kapsam.py sayfa vfd-e 57 61` (en çok 5 sayfa birden).
- Her grubu ayrı dosyaya yaz: `logs/kilavuz/parca/vfd-e-<grup>.json`. Bir dosya = bir `ManualGroup` nesnesi (`code`, `name`, `description`, `parameters`); alanlar için `src/MyG.DriveAssistant.Core/Drives/DriveManual.cs`. Bir grubu bitirince kaydet, sonra sıradakine geç.
- `address` YAZMA, betik koddan hesaplar. `range` ve `default` kılavuzdaki değer; gerilim sınıfına ya da modele göre değişiyorsa hepsi yazılır. Çalışırken değişen parametrede (tablodaki işaret) `runChange: true`, öbürlerinde false.
- Seçeneklerin hepsi `options`'a girer; hiçbiri "vb." diye kısaltılmaz. Aynı seçenek listesini paylaşan parametrelerde (çok fonksiyonlu girişler gibi) liste her parametrede tekrar yazılır; bunun için kısa bir python betiği kullanabilirsin.
- Metin tablosunda satırlar kayık olabilir: kod, adının ve seçeneklerinin dikey ortasında durur. Belirsizse aynı parametrenin ayrıntılı anlatım sayfasına bak (dosyada kodu ara).
- `description` her parametrede dolu olur: ne işe yaradığı, ne zaman değiştirildiği, hangi parametreyle birlikte çalıştığı (1-3 cümle). Kaynak ayrıntılı anlatım bölümü, yaklaşık sayfa 98-245. Orada formül, sınır, uyarı varsa `notes`'a girer. Ayrıntılı bölümde de anlatılmayan parametrede addan çıkan tek cümle yeter.
- Kontrol: `python logs/kilavuz/kapsam.py denetle vfd-e 00 04` eksik 0 olana kadar. "TABLODA BULUNAMADI" çıkan kod kılavuzda gerçekten varsa kalır, yoksa silinir. Kılavuzda ayrılmış (reserved) olan kod da "Ayrılmış" adıyla girilir.
- En son: `python logs/kilavuz/kapsam.py birlestir vfd-e`. Bu, `Data/manuals/delta/vfd-e.json` dosyasını üretir; o dosya elle düzenlenmez.

## Ortak kurallar
- Yalnız kılavuzda görülen yazılır. Okunamayan ya da belirsiz değer UYDURULMAZ: `notes`'a "Kılavuzdan okunamadı, sayfa N" yazılır.
- Açıklamalar kendi Türkçe cümlelerimizle kısa ve teknik yazılır; kılavuz cümleleri çevrilip kopyalanmaz. Kod, sayı, birim, klemens ve panel yazıları aynen kalır.
- `logs/` git'e girmez; kılavuz metnini `logs/` dışına kopyalama. `src/**/*.cs` ve profil dosyaları değişmez.
- `page` PDF sayfa numarasıdır (`sayfa` komutunun yazdığı numara).
- Hiçbir belgede veya commit metninde Claude/Anthropic adı geçmez.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo` ve `dotnet test --solution MyG.DriveAssistant.slnx --no-build`


## BLOCKED (2026-12-28 18:33)
STATUS: BLOCKED
Files changed: `src/MyG.DriveAssistant.Core/Data/manuals/delta/vfd-e.json` (yeni, `birlestir` üretti); git'e girmeyenler: `logs/kilavuz/parca/vfd-e-00.json` … `vfd-e-04.json`, `_vfde.py`, `_vfde_00.py` … `_vfde_04.py`
Build/Test: `dotnet build MyG.DriveAssistant.slnx -v q -nologo` → 0 uyarı, 0 hata; `dotnet test --solution MyG.DriveAssistant.slnx --no-build` → 619/619 başarılı. `kapsam.py denetle vfd-e 00 04` → 122/122, eksik 0
Remaining:
- **`runChange` eksik (kabul ölçütü karşılanmadı):** Tablodaki "çalışırken değiştirilebilir" işareti bir grafik ve metin dökümüne geçmemiş. PDF'i `curl` ile indirme ve sayfa okuma aracıyla açma için izin verilmedi.
  - Salt okunur ve ayrılmış parametrelerde `false` yazdım. Diğerlerinde alan boş, her birinde "Kılavuzdan okunamadı, sayfa N" anlamında not var.
  - Tamamlamak için PDF'i `logs/kilavuz/` altına koyun ya da indirme izni verin. Adres: `https://files.deltaacdrives.com/Delta-VFD-E-Series-Users-Manual.pdf`. Ardından `_vfde.py` içindeki tek yer güncellenip betikler yeniden çalıştırılır.
- **Kılavuzdaki çelişkiler:** 00.03 seçenek 2 ve 3 ile 02.05 seçenek 2, özet tablo ile ayrıntılı anlatımda farklı. Ayrıntılı anlatımı esas alıp notlara yazdım. 03.05 gösterim örneği ve 04.26 sayı örneği de tutarsız ya da okunamıyor, notlarda belirtildi.
- **VFD*E*C farkları:** Sayfa 4-174 ve sonrasındaki fabrika değeri ve seçenek farklarını ilgili parametrelere "VFD*E*C" ibaresiyle ekledim.
- **Kalan kapsam:** `vfd-e.json` şu an `complete: false`. Grup 05–13, klemens tablosu, bağlantı şekilleri, register adresleri ve arıza kodları sonraki görevlerde.
- Parametre değerleri donanimda dogrulanmadi.


## Result (2026-12-28 23:08, sonnet)
Local build: dotnet ok

STATUS: SUCCESS
Files changed: `src/MyG.DriveAssistant.Core/Data/manuals/delta/vfd-e.json` (yalnız grup 00–04'te `runChange` ve ilgili notlar); git'e girmeyenler: `logs/kilavuz/parca/_vfde.py`, `vfd-e-00.json` … `vfd-e-04.json`
Build/Test: `dotnet build MyG.DriveAssistant.slnx -v q -nologo` → 0 uyarı, 0 hata; `dotnet test --solution MyG.DriveAssistant.slnx --no-build` → 619/619 başarılı; `kapsam.py denetle vfd-e 00 04` → 122/122, eksik 0
Remaining:
- **`runChange` tamamlandı (00–04):** 23 parametre `true`, diğerleri `false`, boş alan kalmadı. PDF gerekmiyor: işaret metin dökümünde görünmeyen bir glif (`U+F07E`, lejant sayfa 57) olarak duruyormuş.
- **01.16 çelişkisi:** Ayrıntılı anlatımda (sayfa 110) işaretli, özet tabloda (sayfa 59) işaretsiz. Ayrıntılı anlatımı esas alıp `true` yazdım ve nota ekledim.
- **Grup 05–13'te aynı eksik var (görev kapsamı dışı, dokunmadım):** 178 parametrede `runChange` boş. Aynı yöntemle kapatılabilir; ayrı bir görev açılmalı.
- **Önceki kılavuz çelişkileri duruyor:** 00.03 seçenek 2 ve 3, 02.05 seçenek 2 ve 04.26 sayı örneği parametre notlarında belirtili.
- Parametre değerleri donanimda dogrulanmadi.
