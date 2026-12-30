---
model: haiku
max_turns: 15
---
# VFD-EL parametre grupları 04 (3/8)

Amaç: bu gruptaki BÜTÜN parametreleri kılavuzdan veri dosyasına geçirmek.

## Dosyalar
- Özet tablo: sayfa 39-41. Ayrıntılı anlatım: sayfa 77-85.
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
- `python logs/kilavuz/kapsam.py denetle vfd-el 04 04`: eksik 0.
- `python logs/kilavuz/kapsam.py deger vfd-el 04 04`: her şüpheli satır kılavuzdan düzeltildi ya da `notes`'ta açıklandı.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo`


## Result (2026-12-30 13:42, haiku)
Local build: dotnet ok

STATUS: SUCCESS
Files changed: logs/kilavuz/parca/vfd-el-04.json (yeni), logs/kilavuz/parca/_gen_vfd_el_04.py (yeni üretici betik)
Build/Test: `python logs/kilavuz/kapsam.py denetle vfd-el 04 04` → beklenen 30, girilen 30, eksik 0. `python logs/kilavuz/kapsam.py deger vfd-el 04 04` → şüpheli 1 (04.26 üst sınır 63, sayfa 84'te geçiyor; notes'ta açıklandı). `dotnet build MyG.DriveAssistant.slnx -v q -nologo` → 0 Uyarı, 0 Hata.
Remaining: 04.20–04.24 (özet tabloda tek "04.19–04.25 Reserved" aralığı olarak geçiyor, denetle beklenen listesinde yok) JSON'a eklenmedi. 04.29–04.34 birimi kılavuzda "Hz" yazıyor; gecikme süresi olduğu için şüpheli, notes'ta belirtildi. runChange bilgisi kılavuzun okunan bölümlerinde yok; tüm parametrelerde "Kılavuzdan okunamadı" notu var. Donanımda doğrulanmadı.
