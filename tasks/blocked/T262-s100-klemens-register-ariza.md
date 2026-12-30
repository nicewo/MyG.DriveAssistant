---
model: haiku
max_turns: 28
---
# LS S100 klemens, register, arıza

Amaç: üç tabloyu `logs/kilavuz/tablo/ls-s100_90.txt` dosyasına yazmak.

Yer bul: `python logs/kilavuz/tablo.py ara ls-s100 <kelime>` (sayfa listesi verir; ör. `control terminal`, `2103H`, `3000H`, `overcurrent`). Oku: `python logs/kilavuz/tablo.py sayfa ls-s100 <ilk> <son>`, toplam en çok 20 sayfa.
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

Bitince `python logs/kilavuz/tablo.py ozet ls-s100`: bu tablolarla ilgili HATA kalmasın.

## Verify
`git status --short`


## BLOCKED (2026-12-31 02:40)
Klemens ve arıza tabloları tamamlandı, ama register tablosu boş kaldı: elimizdeki kılavuzda bu bilgi yok.
- **Klemens:** Eksik olan güç klemenslerini sayfa 43–44'ten ekledim. `24` ucunu `güç` yerine `kumanda` bölümüne aldım.
- **Arıza:** Neden ve çözümleri sayfa 199–200'den doldurdum. `nmh`, `ext`, `bx`, `hwt`, `pid`, `xbr` ve `sfa/sfb` için 5.2 bölümünde çözüm verilmediğinden `-` bıraktım; `No` sütunu kılavuzda yok.
- **Register:** İçindekiler sayfasında (sayfa 7) RS-485 haberleşme bölümü görünmüyor. `0h` aramasında çıkan sayfalarda da komut/izleme/arıza adres tablosu bulamadım. Uydurma satır eklemedim. Tablo için LS S100'ün RS-485 haberleşme bölümünü içeren tam kılavuzu ya da haberleşme kılavuzu gerekiyor.
STATUS: BLOCKED
Files changed: logs/kilavuz/tablo/ls-s100_90.txt
Build/Test: `python logs/kilavuz/tablo.py ozet ls-s100` → 0 hata, 51 şüpheli (gösterilenler parametre tablolarına ait), eksik bölüm: `Bağlantı şekilleri`, `Register adresleri`; `git status --short` → boş
Remaining: Register tablosu için haberleşme bölümünü içeren kılavuz gerekli; `Bağlantı şekilleri` bu görevin kapsamında değil.
