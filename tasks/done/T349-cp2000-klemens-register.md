---
model: sonnet
max_turns: 22
---
# Delta CP2000 klemens ve register

Amaç: iki tabloyu `logs/kilavuz/tablo/delta-cp2000_90.txt` dosyasına yazmak.

Yer bul: `python logs/kilavuz/tablo.py ara delta-cp2000 <kelime>` (sayfa listesi verir). Oku: `python logs/kilavuz/tablo.py sayfa delta-cp2000 <ilk> <son>`, toplam en çok 16 sayfa.
Olası klemens sayfaları: 48, 53, 172, 174, 222, 228, 236, 362. Olası register sayfaları: 328, 330, 332, 432, 441, 495, 510, 511.
```
| Ad | Bölüm | Açıklama | Sınır | Sayfa |
| MI1 | kumanda | Çok fonksiyonlu giriş 1 | 24 V DC | 30 |
| Bölüm | Adres | Ad | Erişim | Ölçek | Birim | Açıklama | Bitler | Sayfa |
| izleme | 2103H | Çıkış frekansı | R | 0.01 | Hz | - | - | 238 |
```
Kurallar
- Klemens bölümü: güç / kumanda / haberleşme; bütün klemensler yazılır.
- Bölüm: komut / izleme / arıza. Erişim R / W / RW. Bitler `0=...; 1=...`. Ölçek yalnız kılavuzda yazıyorsa. Çalıştırma komutu, frekans yazma, durum, çıkış frekansı, akım, gerilim, devir ve arıza kodu mutlaka olsun.
- Adres kılavuzda basıldığı gibi. Kılavuzda register listesi hiç yoksa o tabloyu yazma, sonuçta söyle; başka kaynaktan doldurma.
- Değer uydurulmaz; okunamayan hücre `-`, Not: `Kılavuzdan okunamadı`. Hücrede `|` yok, ondalık nokta.
- `src/` değişmez. Belge ve commit metninde yapay zekâ adı geçmez.

Bitince `python logs/kilavuz/tablo.py ozet delta-cp2000`: bu tablolarla ilgili HATA kalmasın.

## Verify
`git status --short`


## Result (2026-12-31 16:06, sonnet)
Local build: dotnet ok

Klemens ve register tabloları `logs/kilavuz/tablo/delta-cp2000_90.txt` dosyasına yazıldı. `ozet` çıktısında "Klemens tablosu" ve "Register adresleri" artık eksik görünmüyor, 0 hata var. Kalan eksikler ve tek şüpheli kayıt (06-00) bu iki tabloyla ilgili değil.
Dikkat edilmesi gerekenler:
- **Adresler:** Kılavuzun 332. sayfasında güç faktörü açısı, moment, devir gibi değerler `201AH`–`201FH` olarak basılı. BACnet tablosunda (sayfa 511) açı `210AH`, devir `210CH`. Muhtemelen baskı hatası. Adresleri basıldığı gibi bıraktım, açı ve devir satırlarına not düştüm. Sahada önce `210xH` adreslerini de dene (donanimda dogrulanmadi).
- **2002H:** Bit anlamları metinden çıkmadı, `Kılavuzdan okunamadı` yazdım.
- **Ölçek:** Frekans için kılavuzda ölçek yazmadığından `-` bıraktım (2001H, 2102H, 2103H).
- **Klemensler:** Liste 53, 65 ve 66. sayfalardan çıkarıldı. D ve üstü kasaların güç klemensi farkları ile genişletme kartı klemensleri ayrıca kontrol edilmedi.
STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/delta-cp2000_90.txt
Build/Test: `python logs/kilavuz/tablo.py ozet delta-cp2000` → 0 hata; `git status --short` → boş çıktı
Remaining: 2002H bit anlamları okunamadı; 201AH–201FH / 210xH adres çelişkisi donanimda dogrulanmadi; D+ kasa klemens farkları kontrol edilmedi
