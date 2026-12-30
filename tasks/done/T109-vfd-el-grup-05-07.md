---
model: haiku
max_turns: 15
---
# VFD-EL parametre grupları 05-07 (4/8)

Amaç: bu gruptaki BÜTÜN parametreleri kılavuzdan veri dosyasına geçirmek.

## Dosyalar
- Özet tablo: sayfa 42-45. Ayrıntılı anlatım: sayfa 86-95.
- Okuma: `python logs/kilavuz/kapsam.py sayfa vfd-el <ilk> <son>`, bir seferde 5-6 sayfa. Her sayfa BİR kez okunur.
- Çıktı: her grup ayrı `logs/kilavuz/parca/vfd-el-<GG>.json`

## Biçim (bir dosya = bir grup)
`{"code":"00","name":"...","description":"...","parameters":[{"code":"00.02","name":"...","range":"0-10","default":"0","unit":"Hz","runChange":false,"readOnly":false,"options":[{"value":"0","text":"..."}],"description":"...","notes":[],"page":31}]}`
`unit`, `options`, `notes` yoksa yazılmaz. `page` özet tablodaki PDF sayfasıdır (komutun yazdığı numara).

## Yapılacak
- Metinde satırlar kayıktır: kod, adının ve seçeneklerinin dikey ORTASINDA durur. Belirsizse ayrıntılı bölüme bak.
- Seçeneklerin hepsi yazılır, "vb." yok. Aynı listeyi paylaşan parametrelerde liste hepsine yazılır (python betiğiyle).
- Çalışırken değişen parametrede `runChange: true`. Ayrılmış kod "Ayrılmış" adıyla girilir.
- Yalnız kılavuzda görülen yazılır. Okunamayan değer UYDURULMAZ: `notes`'a "Kılavuzdan okunamadı, sayfa N".
- Açıklama kendi Türkçe cümlemizle, 1-2 kısa cümle; kılavuz cümlesi çevrilip kopyalanmaz. Kod, sayı, birim, klemens ve panel yazısı aynen kalır.
- Yalnız `logs/kilavuz/parca/` altına yazılır; `src/` değişmez. Belgede ve commit metninde yapay zekâ adı geçmez.

## Kabul
- `python logs/kilavuz/kapsam.py denetle vfd-el 05 07`: eksik 0.
- `python logs/kilavuz/kapsam.py deger vfd-el 05 07`: her şüpheli satır kılavuzdan düzeltildi ya da `notes`'ta açıklandı.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo`


## Result (2026-12-30 13:44, haiku)
Local build: dotnet ok

Kararlar:
- Çalışırken değiştirilebilirlik bu sayfalarda okunamadı. Grup 04 ile aynı kalıpla `runChange: false` yazıldı ve her satıra "Çalışırken değiştirilebilirlik: Kılavuzdan okunamadı, sayfa N" notu eklendi. Bu yüzden `notes` çoğu satırda dolu.
- Sadece okunabilen değerler yazıldı. Yazılmayan değer yok.
- 06.08-06.12 hata kayıtları (`readOnly: true`) için 0-40 hata listesi tek listeden üretildi. Kılavuzdaki ayrılmış kodlar `Ayrılmış` seçeneği olarak girildi.
- Birimler kılavuzdaki gibi bırakıldı (`sec`, `Min.`, `Day`, `2 msec`). Açıklamalar kendi Türkçe cümlelerimiz.
Üretici betik: `logs/kilavuz/parca/_gen_vfd_el_05_07.py`
Dosyalar:
- `logs/kilavuz/parca/vfd-el-05.json`
- `logs/kilavuz/parca/vfd-el-06.json`
- `logs/kilavuz/parca/vfd-el-07.json`
- `logs/kilavuz/parca/_gen_vfd_el_05_07.py`
STATUS: SUCCESS
Files changed: logs/kilavuz/parca/vfd-el-05.json, logs/kilavuz/parca/vfd-el-06.json, logs/kilavuz/parca/vfd-el-07.json, logs/kilavuz/parca/_gen_vfd_el_05_07.py
Build/Test: `python logs/kilavuz/kapsam.py denetle vfd-el 05 07` → eksik 0; `python logs/kilavuz/kapsam.py deger vfd-el 05 07` → 2 şüpheli, ikisi notes'ta açıklı; `dotnet build MyG.DriveAssistant.slnx -v q -nologo` → 0 uyarı, 0 hata.
Remaining: Çalışırken değiştirilebilirlik (`runChange`) bilgisi kılavuzun bu bölümünde yok; tüm satırlar `false` ve not ile işaretli. Kılavuz sayfalarında doğrulanmadı, gerekirse ilgili PDF sayfasından kontrol edilmeli. Donanımda doğrulanmadı.
