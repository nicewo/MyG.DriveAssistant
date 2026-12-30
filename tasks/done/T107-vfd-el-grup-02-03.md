---
model: haiku
max_turns: 15
---
# VFD-EL parametre grupları 02-03 (2/8)

Amaç: bu gruptaki BÜTÜN parametreleri kılavuzdan veri dosyasına geçirmek.

## Dosyalar
- Özet tablo: sayfa 35-38. Ayrıntılı anlatım: sayfa 66-76.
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
- `python logs/kilavuz/kapsam.py denetle vfd-el 02 03`: eksik 0.
- `python logs/kilavuz/kapsam.py deger vfd-el 02 03`: her şüpheli satır kılavuzdan düzeltildi ya da `notes`'ta açıklandı.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo`


## Result (2026-12-30 13:40, sonnet)
Local build: dotnet ok

Grup 02 ve 03 verisi önceki denemede tamamlanmıştı; kontroller geçtiği için dosyalarda değişiklik yapmadım. Tek açık konu `runChange`: metin dökümünde "çalışırken ayarlanabilir" işareti görünmüyor ve depoda kılavuz PDF'ini bulamadım. Bu yüzden değer `false` bırakılmış ve ilgili parametrelerin `notes` alanına "Kılavuzdan okunamadı" yazılmış (ayrılmış kodlarda bu not yok).
STATUS: SUCCESS
Files changed: logs/kilavuz/parca/vfd-el-02.json, logs/kilavuz/parca/vfd-el-03.json (önceki denemede üretildi; bu oturumda değişiklik yok)
Build/Test:
- `kapsam.py denetle vfd-el 02 03`: beklenen 35, girilen 35, eksik 0
- `kapsam.py deger vfd-el 02 03`: şüpheli 0
- `dotnet build MyG.DriveAssistant.slnx -v q -nologo`: başarılı, 0 uyarı, 0 hata
- Test çalıştırılmadı (görevde yalnız build istenmiş, `src/` değişmedi)
Remaining:
- Grup 02-03'te `runChange` değerleri doğrulanmadı. PDF'in 35-38. sayfalarındaki işaretlere gözle bakılıp düzeltilmeli. Grup 00-01 dosyalarında da hiçbir parametre `true` değil, aynı kontrol onlara da gerekli.
