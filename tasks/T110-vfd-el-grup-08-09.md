---
model: haiku
max_turns: 15
---
# VFD-EL parametre grupları 08-09 (5/8)

Amaç: bu gruptaki BÜTÜN parametreleri kılavuzdan veri dosyasına geçirmek.

## Dosyalar
- Özet tablo: sayfa 46-47. Ayrıntılı anlatım: sayfa 96-113.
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
- `python logs/kilavuz/kapsam.py denetle vfd-el 08 09`: eksik 0.
- `python logs/kilavuz/kapsam.py deger vfd-el 08 09`: her şüpheli satır kılavuzdan düzeltildi ya da `notes`'ta açıklandı.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo`
