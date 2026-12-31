---
model: haiku
max_turns: 15
---
# Mitsubishi FR-E700 arıza kodları

Amaç: arıza tablosunu `logs/kilavuz/tablo/mitsubishi-fr-e700_91.txt` dosyasına yazmak.

Olası sayfalar: 532, 535, 536, 538, 541, 544, 545, 546. Kesin yer: `python logs/kilavuz/tablo.py ara mitsubishi-fr-e700 overcurrent`. Oku: `python logs/kilavuz/tablo.py sayfa mitsubishi-fr-e700 <ilk> <son>`; her seferinde en çok 8 sayfa, toplam en çok 30.
```
| Kod | No | Ad | Nedenler | Çözümler | Sayfa |
| ocA | 1 | Hızlanmada aşırı akım | Yük ağır; Süre kısa | Süreyi uzat | 250 |
```
Kurallar
- Panelde görünen bütün arıza kodları yazılır, panel yazısı aynen. Liste 80'den uzunsa parça parça ekle.
- Aynı kod ve numara iki kez yazılmaz. Ad, neden ve çözüm Türkçe ve kısa. Numara yoksa `-`.
- Değer uydurulmaz; okunamayan hücre `-`, Not: `Kılavuzdan okunamadı`. Hücrede `|` yok, ondalık nokta.
- `src/` değişmez. Belge ve commit metninde yapay zekâ adı geçmez.

Bitince `python logs/kilavuz/tablo.py ozet mitsubishi-fr-e700`: arıza tablosuyla ilgili HATA kalmasın.

## Verify
`git status --short`
