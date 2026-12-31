---
model: haiku
max_turns: 15
---
# LS M100 klemens tablosu (1/3)

Amaç: `logs/kilavuz/tablo/ls-m100_90.txt` dosyasına klemens tablosunu yazmak.

Oku: `python logs/kilavuz/tablo.py sayfa ls-m100 35 40` (güç klemensleri s.35, kumanda s.37-40).
```
| Ad | Bölüm | Açıklama | Sınır | Sayfa |
| P1 | kumanda | Çok fonksiyonlu giriş 1 | - | 38 |
```
Bölüm: güç / kumanda / haberleşme. Her klemens ayrı satır (`R/T` → R ve T). Bütün satırlar yazılır; sınır yalnız sayfada yazıyorsa.

## Kurallar
- Değer uydurulmaz; okunamayan hücre `-`. Hücre içinde `|` yok, ondalık nokta. Ad ve açıklama Türkçe, panel yazısı aynen.
- Sayfa sütununa `##### sayfa N` başlığındaki N yazılır. Başka sayfa okuma.
- `src/` değişmez. Belgede ve commit metninde yapay zekâ adı geçmez.

Bitince `python logs/kilavuz/tablo.py ozet ls-m100`: yazdığın tabloyla ilgili HATA kalmasın.

## Verify
`git status --short`
