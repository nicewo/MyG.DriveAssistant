---
model: sonnet
max_turns: 22
---
# Siemens G120 CU240E-2 klemens ve register

Amaç: iki tabloyu `logs/kilavuz/tablo/siemens-g120-cu240e2_90.txt` dosyasına yazmak.

Yer bul: `python logs/kilavuz/tablo.py ara siemens-g120-cu240e2-isletme <kelime>` (sayfa listesi verir). Oku: `python logs/kilavuz/tablo.py sayfa siemens-g120-cu240e2-isletme <ilk> <son>`, toplam en çok 16 sayfa.
Olası klemens sayfaları: 7, 39, 47, 56, 66, 94, 124, 301. Olası register sayfaları: 142, 143, 144, 145, 146, 147, 148.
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
- Bu tabloların sayfa numaraları `siemens-g120-cu240e2-isletme` belgesinindir; dosyanın başına ekle: `| Başlık | Revizyon | Adresleme |` ve `| Siemens G120 CU240E-2 | - | Klemens, register ve şekil sayfaları işletme / hızlı kılavuzdandır. |`
- Değer uydurulmaz; okunamayan hücre `-`, Not: `Kılavuzdan okunamadı`. Hücrede `|` yok, ondalık nokta.
- `src/` değişmez. Belge ve commit metninde yapay zekâ adı geçmez.

Bitince `python logs/kilavuz/tablo.py ozet siemens-g120-cu240e2`: bu tablolarla ilgili HATA kalmasın.

## Verify
`git status --short`


## Result (2027-01-01 13:25, sonnet)
Local build: dotnet ok

İki tablo `logs/kilavuz/tablo/siemens-g120-cu240e2_90.txt` dosyasına yazıldı: klemens tablosu (güç, kumanda, haberleşme) ve 40100–40522 Modbus register tablosu.
- **Ölçek:** kılavuz "scaling factor" basıyor (ham = gerçek × katsayı). Dosyadaki biçime uyması için çarpana çevirdim (100 → 0.01, 10 → 0.1, 1000 → 0.001, 0.0001 → 10000). 24 satır değişti.
- **Özet kontrolü:** 5 HATA (p0500, p1802, p1803) ve 2 şüpheli kayıt (p2020, p2021) parametre tablosuna ait. Bu iki tabloyla ilgili HATA yok.
- **RS485 konnektörü:** kontak numaraları metin çıkarımında bozuk geldiği için yazılmadı, notu satırda duruyor. Bütün klemenslerin yazılması kuralı bu konnektörün kontakları için karşılanmadı.
- **Klemens listesi:** s. 45 ve 47'deki çizim metni bozuk çıkıyor. Numara ve adları okunabilen kısımdan aldım, klemens şemasıyla bir kez gözle karşılaştırın.
- **40402 / 40403:** kılavuz ikisine de "Index 2" basmış. Adları basıldığı gibi bıraktım.
- **Belge sürümü:** register adresleri FW 4.4 (01/2011) kılavuzundan, donanimda dogrulanmadi.
STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/siemens-g120-cu240e2_90.txt
Build/Test: `python logs/kilavuz/tablo.py ozet siemens-g120-cu240e2` → bu tablolarda HATA yok (parametre tablosunda 5 HATA duruyor); `git status --short` → çıktı boş
Remaining: RS485 konnektör kontakları okunamadı; klemens adları şemayla gözle kontrol edilmeli
