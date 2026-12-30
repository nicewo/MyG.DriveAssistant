---
model: haiku
max_turns: 15
---
# VFD-EL parametre grupları 00-01 (1/8)

Amaç: bu gruptaki BÜTÜN parametreleri kılavuzdan veri dosyasına geçirmek.

## Dosyalar
- Özet tablo: sayfa 31-34. Ayrıntılı anlatım: sayfa 55-65.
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
- `python logs/kilavuz/kapsam.py denetle vfd-el 00 01`: eksik 0.
- `python logs/kilavuz/kapsam.py deger vfd-el 00 01`: her şüpheli satır kılavuzdan düzeltildi ya da `notes`'ta açıklandı.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo`


## Result (2026-12-30 13:37, haiku)
Local build: dotnet ok

STATUS: SUCCESS
Files changed: logs/kilavuz/parca/vfd-el-00.json, logs/kilavuz/parca/vfd-el-01.json, logs/kilavuz/parca/_vfdel_0001.py (üretici betik)
Build/Test: `python -I logs/kilavuz/kapsam.py denetle vfd-el 00 01` → beklenen 51, girilen 51, eksik 0. `python -I logs/kilavuz/kapsam.py deger vfd-el 00 01` → 9 şüpheli satır (00.05 aralığı "0. 1" boşluklu yazılmış; 01.20–01.27 aralık üst sınırı 599.00, ayrıntılı sayfa 63'te); hepsi `notes` içinde açıklandı. `dotnet build MyG.DriveAssistant.slnx -v q -nologo` → başarılı, 0 uyarı, 0 hata.
Remaining: Çalışırken değiştirilebilirlik işareti (özet tablodaki ":" sembolü) çıkarılan metinde yok. Yazılabilir parametrelerin hepsinde `runChange: false` konuldu ve her birine "Çalışırken değiştirilebilirlik: Kılavuzdan okunamadı, sayfa N" notu eklendi. Kesin değer için PDF'te sembole bakmak gerekir. Özet tablo ile ayrıntılı bölüm arasındaki farklar (00.02 seçenek 10, 00.03 seçenek 2) notlarda belirtildi.
