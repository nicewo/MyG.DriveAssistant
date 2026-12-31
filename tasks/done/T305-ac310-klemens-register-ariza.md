---
model: haiku
max_turns: 28
---
# Veichi AC310 klemens, register, arıza

Amaç: üç tabloyu `logs/kilavuz/tablo/veichi-ac310_90.txt` dosyasına yazmak.

Yer bul: `python logs/kilavuz/tablo.py ara veichi-ac310 <kelime>` (sayfa listesi verir; ör. `control terminal`, `2103H`, `3000H`, `overcurrent`). Oku: `python logs/kilavuz/tablo.py sayfa veichi-ac310 <ilk> <son>`, toplam en çok 20 sayfa.
```
| Ad | Bölüm | Açıklama | Sınır | Sayfa |
| MI1 | kumanda | Çok fonksiyonlu giriş 1 | 24 V DC | 30 |
| Bölüm | Adres | Ad | Erişim | Ölçek | Birim | Açıklama | Bitler | Sayfa |
| izleme | 2103H | Çıkış frekansı | R | 0.01 | Hz | - | - | 238 |
| Kod | No | Ad | Nedenler | Çözümler | Sayfa |
| ocA | 1 | Hızlanmada aşırı akım | Yük ağır; Süre kısa | Süreyi uzat | 250 |
```
Kurallar
- Klemens bölümü: güç / kumanda / haberleşme. Register bölümü: komut / izleme / arıza; erişim R / W / RW; bitler `0=...; 1=...`. Ölçek yalnız kılavuzda yazıyorsa.
- Üç tablonun bütün satırları yazılır. Ad ve açıklama Türkçe; panel yazısı aynen.
- Değer uydurulmaz; okunamayan hücre `-`, Not: `Kılavuzdan okunamadı`. Hücre içinde `|` yok, ondalık nokta.
- `src/` değişmez. Belgede ve commit metninde yapay zekâ adı geçmez.

Bitince `python logs/kilavuz/tablo.py ozet veichi-ac310`: bu tablolarla ilgili HATA kalmasın.

## Verify
`git status --short`


## Result (2026-12-31 04:07, sonnet)
Local build: dotnet ok

Üç tablo `logs/kilavuz/tablo/veichi-ac310_90.txt` dosyasında tamamlandı ve `ozet` 0 hata veriyor.
- **Arıza tablosu:** Nedenler ve Çözümler, `tablo.py` 72–84. sayfalarından Türkçe olarak dolduruldu. `E. ou4`, `FA1–FA8`, `FrA` ve uyarı kodları (128–163) da eklendi. `E. iAE1–3` satırlarına kılavuzdaki ortak `E. iAE` açıklaması yazıldı.
- **Boş kalan hücreler:** Uyarı satırları ile `oL4`, `PG06`, `PG12`, `PG13`, `BuS5`, `BuS6` gibi ayrıntısı okunan sayfalarda bulunmayan kodlarda neden ve çözüm `-`. Tablonun altındaki Not bunu belirtiyor.
- **Sayfa sütunu:** Arıza tablosunda artık `tablo.py` sayfa numarası var. Ayrıntısı bulunmayan bazı satırlarda `-` kaldı.
- **Klemens ve register:** Önceki denemedeki tablolar aynen korundu.
`src/` değişmedi ve commit yapılmadı. `ozet`'in bildirdiği eksik parametreler ve "Bağlantı şekilleri" bölümü bu görevin kapsamında değil.
STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/veichi-ac310_90.txt
Build/Test: `python logs/kilavuz/tablo.py ozet veichi-ac310` → 0 hata; `git status --short` → çıktı boş
Remaining: Uyarı kodlarının ve ayrıntısı bulunmayan birkaç arıza kodunun neden/çözümü `-` (20 sayfa sınırı; uyarı açıklamaları 85. sayfadan sonra olabilir, doğrulanmadı). Klemens tablosunda okunamayan sınır değerleri `-`.
