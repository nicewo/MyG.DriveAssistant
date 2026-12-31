---
model: haiku
max_turns: 15
---
# Delta C2000 Plus arıza kodları

Amaç: arıza tablosunu `logs/kilavuz/tablo/delta-c2000-plus_91.txt` dosyasına yazmak.

Olası sayfalar: 394, 647, 814, 815, 816, 817, 818, 1101. Kesin yer: `python logs/kilavuz/tablo.py ara delta-c2000-plus overcurrent`. Oku: `python logs/kilavuz/tablo.py sayfa delta-c2000-plus <ilk> <son>`; her seferinde en çok 8 sayfa, toplam en çok 30.
```
| Kod | No | Ad | Nedenler | Çözümler | Sayfa |
| ocA | 1 | Hızlanmada aşırı akım | Yük ağır; Süre kısa | Süreyi uzat | 250 |
```
Kurallar
- Panelde görünen bütün arıza kodları yazılır, panel yazısı aynen. Liste 80'den uzunsa parça parça ekle.
- Aynı kod ve numara iki kez yazılmaz. Ad, neden ve çözüm Türkçe ve kısa. Numara yoksa `-`.
- Değer uydurulmaz; okunamayan hücre `-`, Not: `Kılavuzdan okunamadı`. Hücrede `|` yok, ondalık nokta.
- `src/` değişmez. Belge ve commit metninde yapay zekâ adı geçmez.

Bitince `python logs/kilavuz/tablo.py ozet delta-c2000-plus`: arıza tablosuyla ilgili HATA kalmasın.

## Verify
`git status --short`
