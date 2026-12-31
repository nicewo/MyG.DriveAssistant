---
model: haiku
max_turns: 15
---
# LS iG5A arıza kodları

Amaç: arıza tablosunu `logs/kilavuz/tablo/ls-ig5a_91.txt` dosyasına yazmak.

Olası sayfalar: 24, 125, 155, 167, 169, 170, 171, 187. Kesin yer: `python logs/kilavuz/tablo.py ara ls-ig5a overcurrent`. Oku: `python logs/kilavuz/tablo.py sayfa ls-ig5a <ilk> <son>`; her seferinde en çok 8 sayfa, toplam en çok 30.
```
| Kod | No | Ad | Nedenler | Çözümler | Sayfa |
| ocA | 1 | Hızlanmada aşırı akım | Yük ağır; Süre kısa | Süreyi uzat | 250 |
```
Kurallar
- Panelde görünen bütün arıza kodları yazılır, panel yazısı aynen. Liste 80'den uzunsa parça parça ekle.
- Aynı kod ve numara iki kez yazılmaz. Ad, neden ve çözüm Türkçe ve kısa. Numara yoksa `-`.
- Değer uydurulmaz; okunamayan hücre `-`, Not: `Kılavuzdan okunamadı`. Hücrede `|` yok, ondalık nokta.
- `src/` değişmez. Belge ve commit metninde yapay zekâ adı geçmez.

Bitince `python logs/kilavuz/tablo.py ozet ls-ig5a`: arıza tablosuyla ilgili HATA kalmasın.

## Verify
`git status --short`
