---
model: haiku
max_turns: 18
---
# Fuji FRENIC-Mini C2 parametreleri, sayfa 212-214 (4/5)

Amaç: bu sayfalardaki yaklaşık 41 parametrenin hepsini tabloya geçirmek.

1. Oku (bir kez): `python logs/kilavuz/tablo.py sayfa fuji-frenic-mini-c2 212 214`
2. Yaz: `logs/kilavuz/tablo/fuji-frenic-mini-c2_104.txt`
```
| Grup | Ad | Açıklama |
| 01 | Temel parametreler | - |
| Grup | Kod | Ad | Sınır | Fabrika | Birim | Çalışırken | Seçenekler | Açıklama | Not | Adres | Sayfa |
| 01 | 01-12 | Hızlanma süresi 1 | 0.00-600.00 | 10.00 | s | evet | - | 0'dan en yüksek frekansa çıkış süresi. | - | - | 141 |
```
3. Denetle: `python logs/kilavuz/tablo.py kontrol fuji-frenic-mini-c2 212 214`; eksik, HATA ve SUPHELI satırları düzelt. En çok 2 tur; kılavuzda gerçekten öyleyse bırak.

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


## Result (2026-12-30 23:25, haiku)
Local build: dotnet ok

STATUS: SUCCESS
Files changed: `logs/kilavuz/tablo/fuji-frenic-mini-c2_104.txt` (new; `logs/` is not shown by `git status`, so it is probably git-ignored; `src/` untouched)
Build/Test: `python logs/kilavuz/tablo.py sayfa fuji-frenic-mini-c2 212 214` read the pages. `python logs/kilavuz/tablo.py kontrol fuji-frenic-mini-c2 212 214` first reported P99 missing because its row had 11 columns instead of 12. I fixed that row and re-ran: "beklenen 41, eksik 0", no HATA or SUPHELI lines. `git status --short` printed nothing.
Remaining:
- Fabrika values that the manual gives only as "Fuji standart motor anma değeri" are written as `-` with that text in Not (P03, P06, P07, P08, P12). P02 has no note of its own and is not covered by this rule.
- H13 Fabrika refers to "Table A", which is not on pages 212-214, so it is `-` with Not `Kılavuzdan okunamadı`.
- H42, H43, H44, H47 and H48 are indicator-only parameters and are marked `okunur`. The manual says Change-when-running Y for them, so this is my reading.
- P99 Fabrika is 0 (E shipping destination). The manual's U value of 1 is in Not.
- Some Not entries that were not in the source text were added by me: ROM 0500/0800 notes for PMSM and H27, and the 200 V/400 V voltage-class ranges for P63 and H15.
