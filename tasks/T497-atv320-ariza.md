---
model: haiku
max_turns: 15
---
# Schneider ATV320 arıza kodları

Amaç: arıza tablosunu `logs/kilavuz/tablo/schneider-atv320_91.txt` dosyasına yazmak.

Olası sayfalar: 407, 408, 410, 411, 412, 413, 417, 419. Kesin yer: `python logs/kilavuz/tablo.py ara schneider-atv320 overcurrent`. Oku: `python logs/kilavuz/tablo.py sayfa schneider-atv320 <ilk> <son>`; her seferinde en çok 8 sayfa, toplam en çok 30.
```
| Kod | No | Ad | Nedenler | Çözümler | Sayfa |
| ocA | 1 | Hızlanmada aşırı akım | Yük ağır; Süre kısa | Süreyi uzat | 250 |
```
Kurallar
- Panelde görünen bütün arıza kodları yazılır, panel yazısı aynen. Liste 80'den uzunsa parça parça ekle.
- Aynı kod ve numara iki kez yazılmaz. Ad, neden ve çözüm Türkçe ve kısa. Numara yoksa `-`.
- Değer uydurulmaz; okunamayan hücre `-`, Not: `Kılavuzdan okunamadı`. Hücrede `|` yok, ondalık nokta.
- `src/` değişmez. Belge ve commit metninde yapay zekâ adı geçmez.

Bitince `python logs/kilavuz/tablo.py ozet schneider-atv320`: arıza tablosuyla ilgili HATA kalmasın.

## Verify
`git status --short`
