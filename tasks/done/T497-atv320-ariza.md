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


## Result (2026-12-31 23:05, haiku)
Local build: dotnet ok

Arıza tablosu yazıldı ve `ozet` kontrolü temiz geçti: "Arıza kodları" artık eksik bölüm listesinde yok, HATA sayısı 0.
- **Kapsam:** 407–419 sayfaları okundu (13 sayfa, 30 sınırının altında). 49 kod yazıldı. Sayfa 409, 414–416 ve 418 de aynı arıza bölümünde olduğu için listeye alındı.
- **Kod sütunu:** Kılavuzdaki köşeli parantez metni alındı, harf aralarındaki boşluklar kaldırıldı (örn. `d l F` → `dlF`), büyük/küçük harf korundu. Panelde gerçekte nasıl göründüğü donanımda doğrulanmadı.
- **No sütunu:** Kılavuzda numara verilmediği için tüm satırlarda `-`.
- **Çelişkili kılavuz satırı:** SCF1 ve SCF3 için kılavuz hem "anahtarlama frekansını azalt" hem "artır" diyor. Çözüm sütununda iki yönü de yazdım ve bunu belirttim.
- **Git durumu:** `git status --short` boş çıktı. Dosya `logs/` altında olduğu için muhtemelen git tarafından yok sayılıyor; commit yapılmadı.
Not: `ozet` çıktısındaki kalan "şüpheli" ve "eksik bölüm" satırları arıza tablosuyla ilgili değil, onlara dokunulmadı.
STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/schneider-atv320_91.txt
Build/Test: `python logs/kilavuz/tablo.py ara schneider-atv320 overcurrent`, `sayfa schneider-atv320 407 411`, `sayfa schneider-atv320 412 419`, `ozet schneider-atv320` (0 HATA, "Arıza kodları" eksik listesinde yok), `git status --short` (boş çıktı)
Remaining: Panel kod yazımının (büyük/küçük harf, boşluk) gerçek cihazda doğrulanması gerekiyor (donanımda doğrulanmadı). SCF1/SCF3 anahtarlama frekansı önerisi kılavuzda çelişkili.
