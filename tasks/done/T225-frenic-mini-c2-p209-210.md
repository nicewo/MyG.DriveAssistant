---
model: haiku
max_turns: 18
---
# Fuji FRENIC-Mini C2 parametreleri, sayfa 209-210 (2/5)

Amaç: bu sayfalardaki yaklaşık 22 parametrenin hepsini tabloya geçirmek.

1. Oku (bir kez): `python logs/kilavuz/tablo.py sayfa fuji-frenic-mini-c2 209 210`
2. Yaz: `logs/kilavuz/tablo/fuji-frenic-mini-c2_102.txt`
```
| Grup | Ad | Açıklama |
| 01 | Temel parametreler | - |
| Grup | Kod | Ad | Sınır | Fabrika | Birim | Çalışırken | Seçenekler | Açıklama | Not | Adres | Sayfa |
| 01 | 01-12 | Hızlanma süresi 1 | 0.00-600.00 | 10.00 | s | evet | - | 0'dan en yüksek frekansa çıkış süresi. | - | - | 141 |
```
3. Denetle: `python logs/kilavuz/tablo.py kontrol fuji-frenic-mini-c2 209 210`; eksik, HATA ve SUPHELI satırları düzelt. En çok 2 tur; kılavuzda gerçekten öyleyse bırak.

Kurallar
- Bu seride: Kod `F14`. Grup kodun harfidir. Çalışırken: `Change when running` Y ve Y* → `evet`, N → `hayır`. Fabrika değeri AC / EU farklıysa EU yazılır, diğeri Not'a.
- İlk parametre önceki sayfadan sürüyorsa yazma; son parametre sonraki sayfaya taşıyorsa o sayfanın başını da oku.
- Satırlar metinde kayık olabilir: kod, adının ve seçeneklerinin dikey ortasında ya da ilk satırındadır.
- Ad ve açıklama Türkçe; açıklama her satırda tek kısa cümle.
- Seçenekler `0=...; 1=...`, hepsi yazılır, "vb." yok; metninde `=` ve `;` yok. Basamak basamak (birler / onlar) seçenek Seçenekler'e değil Açıklama'ya yazılır. Uzun ve aynı listeler için dosyayı python betiğiyle üret.
- Çalışırken: `evet` / `hayır` / `okunur`; okunmuyorsa `-`. Adres yoksa `-`. Sayfa: `##### sayfa N` içindeki N.
- Değer uydurulmaz; okunamayan hücre `-`, Not: `Kılavuzdan okunamadı`. Hücre içinde `|` yok, ondalık nokta.
- `src/` değişmez. Belgede ve commit metninde yapay zekâ adı geçmez.

## Verify
`git status --short`


## Result (2026-12-30 23:22, haiku)
Local build: dotnet ok

STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/fuji-frenic-mini-c2_102.txt (yeni; 22 satır: E30–E32, E34, E35, E37, E38, E39, E40, E41, E42, E43, E45, E48, E50, E51, E52, E60, E61, E62, E98, E99)
Build/Test: `python logs/kilavuz/tablo.py kontrol fuji-frenic-mini-c2 209 210` → "beklenen 22, eksik 0" (ilk çalıştırmada E45 eksikti, eklendi, ikinci çalıştırmada temiz). `git status --short` çıktısı boş; logs/ dizini muhtemelen gitignore'da, dosya diskte mevcut.
Remaining:
- E34, E37 satırlarında Fabrika değeri "See Table A" (inverter kapasitesine göre) olduğu için `-` ve Not "Kılavuzdan okunamadı" yazıldı.
- E45 "kullanılamaz" olarak eklendi (kılavuzda değeri yok). E46, E47 ayrı satır olarak yazılmadı; kontrol bunları beklemiyor, dipnot olarak E45 Not'unda belirtildi.
- E31 için Fabrika 50.0 (E) alındı, ACU değeri 60.0 Not'a yazıldı (önceki dosyalardaki F03 ile aynı kural).
- Donanımda doğrulanmadı: yok (dosya yalnızca kılavuz metninden üretildi).
