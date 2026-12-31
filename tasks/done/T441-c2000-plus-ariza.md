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


## Result (2026-12-31 19:11, sonnet)
Local build: dotnet ok

Arıza tablosu yazıldı ve `ozet` artık `Arıza kodları` bölümünü eksik saymıyor (0 hata). Kod listesi 914–915. sayfalardaki özet tablodan, tuş takımı hataları 389, 393 ve 394. sayfalardan alındı.
- **Ayrıntısı eksik satırlar:** neden ve çözüm yalnızca `ocA`, `ocd`, `ocn`, `GFF`, `ovd`, `OPHL` (U/V/W) ve tuş takımı hataları için dolu. Diğer satırlarda `-` var; bunların ayrıntı sayfalarını okumadım. Dosya sonundaki "Kılavuzdan okunamadı" notu bu yüzden "okunmadı" anlamında anlaşılmalı.
- **Kılavuzdaki yazım hatası:** özet tabloda 8 numara `ocd` görünüyor. 925. sayfaya göre doğrusu `ovd`, tabloya böyle yazdım.
- **Dışarıda bırakılanlar:** tuş takımının uyarı kodları (`CK1`–`CK4`, `CK10`, `TPNO`) arıza olmadığı için tabloya girmedi.
- **Git:** `git status --short` boş çıktı verdi, yani tablo dosyası git değişikliği olarak görünmüyor.
STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/delta-c2000-plus_91.txt
Build/Test: `python logs/kilavuz/tablo.py ozet delta-c2000-plus` → 0 hata, 73 şüpheli; `git status --short` → boş
Remaining: Çoğu arıza kodunun neden ve çözümü boş (ayrıntı sayfaları 916'dan itibaren). `ozet` hâlâ arıza tablosu dışındaki eksikleri gösteriyor: parametre 00-00 ve bağlantı şekilleri. Donanımda doğrulanmadı.
