---
model: haiku
max_turns: 15
---
# VFD-EL parametre grupları 10 (6/8)

Amaç: bu gruptaki BÜTÜN parametreleri kılavuzdan veri dosyasına geçirmek.

## Dosyalar
- Özet tablo: sayfa 48-50. Ayrıntılı anlatım: sayfa 114-121.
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
- `python logs/kilavuz/kapsam.py denetle vfd-el 10 10`: eksik 0.
- `python logs/kilavuz/kapsam.py deger vfd-el 10 10`: her şüpheli satır kılavuzdan düzeltildi ya da `notes`'ta açıklandı.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo`


## Result (2026-12-30 13:48, haiku)
Local build: dotnet ok

Grup 10'un 44 parametresi `logs/kilavuz/parca/vfd-el-10.json` dosyasına yazıldı. Kılavuz sayfa 48-50 özet tablosu ve sayfa 114-121 ayrıntı bölümü kullanıldı.
Kılavuzdaki çelişkiler `notes` alanında belirtildi:
- **10.23**: özet tablo 0-9999, ayrıntı 1-9999 diyor. Ayrıntı esas alındı.
- **10.44**: özet tablo fabrika değerini 0, ayrıntı 1 diyor. Ayrıntı esas alındı.
- **10.36**: "her pompada aynı olmalı" cümlesi kimliklerle çeliştiği için şüpheli bırakıldı.
- **10.41**: metinde "Pr01.41" yazıyor, Pr.10.41 olarak okundu.
Seçim kararları:
- Ayrılmış kodlar yalnız kontrol listesindeki 10.27, 10.34, 10.46 ve 10.48 olarak girildi. 10.28-10.33 ve 10.47 kılavuzda yalnız aralık olarak geçtiği için eklenmedi.
- Metin, grup üretici betiği `logs/kilavuz/parca/_gen_vfd_el_10.py` ile yazıldı. Betik de aynı klasörde duruyor.
- Çalışırken değişen parametreler (10.02, 10.03, 10.04) `runChange: true` olarak işaretlendi.
STATUS: SUCCESS
Files changed: logs/kilavuz/parca/vfd-el-10.json, logs/kilavuz/parca/_gen_vfd_el_10.py
Build/Test: `python logs/kilavuz/kapsam.py denetle vfd-el 10 10` → beklenen 44, girilen 44, eksik 0. `python logs/kilavuz/kapsam.py deger vfd-el 10 10` → şüpheli 0. `dotnet build MyG.DriveAssistant.slnx -v q -nologo` → 0 uyarı, 0 hata.
Remaining: 10.28-10.33 ve 10.47 ayrılmış kodları ayrı girilmedi (kılavuz yalnız aralık veriyor). Kılavuz doğrulaması yalnız PDF metni üzerinden yapıldı; donanımda doğrulanmadı.
