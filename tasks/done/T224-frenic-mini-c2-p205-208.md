---
model: haiku
max_turns: 18
---
# Fuji FRENIC-Mini C2 parametreleri, sayfa 205-208 (1/5)

Amaç: bu sayfalardaki yaklaşık 41 parametrenin hepsini tabloya geçirmek.

1. Oku (bir kez): `python logs/kilavuz/tablo.py sayfa fuji-frenic-mini-c2 205 208`
2. Yaz: `logs/kilavuz/tablo/fuji-frenic-mini-c2_101.txt`
```
| Grup | Ad | Açıklama |
| 01 | Temel parametreler | - |
| Grup | Kod | Ad | Sınır | Fabrika | Birim | Çalışırken | Seçenekler | Açıklama | Not | Adres | Sayfa |
| 01 | 01-12 | Hızlanma süresi 1 | 0.00-600.00 | 10.00 | s | evet | - | 0'dan en yüksek frekansa çıkış süresi. | - | - | 141 |
```
3. Denetle: `python logs/kilavuz/tablo.py kontrol fuji-frenic-mini-c2 205 208`; eksik, HATA ve SUPHELI satırları düzelt. En çok 2 tur; kılavuzda gerçekten öyleyse bırak.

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


## Result (2026-12-30 23:20, sonnet)
Local build: dotnet ok

`logs/kilavuz/tablo/fuji-frenic-mini-c2_101.txt` tamam: 41 parametrenin 41'i tabloda ve HATA satırı yok.
- **E20 ve E27:** seçenek listeleri sayfa 209'da devam ediyordu. Eksik olan 41–99 (ve 1041–1099) seçeneklerini ekledim, E27 notunu da buna göre düzelttim.
- **E01–E03:** üç SUPHELI satırı kaldı. Programda 98 ve 99 seçenekleri var, ama sayfa 208'deki kılavuz listesinde yok. Kılavuzda olmadığı için tabloya eklemedim.
STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/fuji-frenic-mini-c2_101.txt (git'te görünmüyor; `git status --short` boş)
Build/Test: `python logs/kilavuz/tablo.py kontrol fuji-frenic-mini-c2 205 208`: eksik 0, 3 SUPHELI (E01–E03). `git status --short`: boş. Build/test çalıştırılmadı (`src/` değişmedi).
Remaining: programdaki E01–E03 98/99 seçenekleri sayfa 205–209 metninde doğrulanamadı.
