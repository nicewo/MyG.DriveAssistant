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


## Result (2026-12-30 13:45, haiku)
Local build: dotnet ok

- `runChange` kılavuz metninden doğrulanamadı: özet tablodaki çalışırken değiştirilebilirlik işareti metin çıkarımında kayboldu. Tüm yazılabilir parametrelerde `runChange: false` yazıldı ve `notes`'a "Çalışırken değiştirilebilirlik: Kılavuzdan okunamadı, sayfa N" eklendi. Bu, 05-07 grubundaki mevcut yaklaşımla aynı. Sayfa görüntüsüne bakılırsa düzeltilmeli.
- 08.25 "Read only" olarak salt okunur girildi. Panel metni çevrilmedi.
- 09.01 ve 09.08 notlarında KPC-CC01/PU06 ve 19200 bps, RTU, 8,N,2 kısıtları yazıldı.
- Bu grup için kendi üretici betiğim `_gen_vfd_el_08_09.py` eklendi; mevcut 05-07 betiğiyle aynı yapıda.
- Sayfa 105-110 (RTU/ASCII çerçeve biçimleri, sağlama toplamı) yalnızca önizleme olarak görüldü. Parametre tanımı içermediği için bu gruba etkisi yok; 111-113 tam okundu.
**Doğrulama**
- `python logs/kilavuz/kapsam.py denetle vfd-el 08 09`: beklenen 35, girilen 35, eksik 0
- `python logs/kilavuz/kapsam.py deger vfd-el 08 09`: şüpheli 0
- `dotnet build MyG.DriveAssistant.slnx -v q -nologo`: 0 uyarı, 0 hata
Files changed: logs/kilavuz/parca/vfd-el-08.json, logs/kilavuz/parca/vfd-el-09.json, logs/kilavuz/parca/_gen_vfd_el_08_09.py
Build/Test: `denetle vfd-el 08 09` → eksik 0; `deger vfd-el 08 09` → şüpheli 0; `dotnet build MyG.DriveAssistant.slnx -v q -nologo` → 0 hata
STATUS: SUCCESS
Files changed: logs/kilavuz/parca/vfd-el-08.json, logs/kilavuz/parca/vfd-el-09.json, logs/kilavuz/parca/_gen_vfd_el_08_09.py
Build/Test: denetle vfd-el 08 09 → eksik 0; deger vfd-el 08 09 → şüpheli 0; dotnet build MyG.DriveAssistant.slnx -v q -nologo → 0 hata, 0 uyarı
Remaining: runChange değerleri kılavuz görüntüsünden doğrulanmalı (donanımda değil, belge kontrolü). Yazılabilir parametrelerin hepsinde bu nedenle not var.
