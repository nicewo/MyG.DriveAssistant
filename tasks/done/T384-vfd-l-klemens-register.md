---
model: sonnet
max_turns: 22
---
# Delta VFD-L klemens ve register

Amaç: iki tabloyu `logs/kilavuz/tablo/delta-vfd-l_90.txt` dosyasına yazmak.

Yer bul: `python logs/kilavuz/tablo.py ara delta-vfd-l <kelime>` (sayfa listesi verir). Oku: `python logs/kilavuz/tablo.py sayfa delta-vfd-l <ilk> <son>`, toplam en çok 16 sayfa.
Olası klemens sayfaları: 13, 15, 28, 31, 38, 39, 45, 80. Olası register sayfaları: 62, 63, 65, 66, 67.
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

Bitince `python logs/kilavuz/tablo.py ozet delta-vfd-l`: bu tablolarla ilgili HATA kalmasın.

## Verify
`git status --short`


## Result (2026-12-31 17:03, sonnet)
Local build: dotnet ok

Klemens ve register tablolarını `logs/kilavuz/tablo/delta-vfd-l_90.txt` dosyasına yazdım. `ozet` sonucu 0 hata, 0 şüpheli.
Kontrol etmeniz gerekenler (donanimda dogrulanmadi):
- **Devir register'ı yok:** kılavuzun adres listesi `210AH`'da bitiyor ve devir (rpm) adresi içermiyor. Başka kaynaktan doldurmadım.
- **Frekans yazma:** `2001H` için kılavuzda ölçek yazmadığından hücre `-` kaldı.
- **`+10V` sınırı çelişkili:** klemens tablosunda 20 mA, bağlantı şemasında en çok 10 mA yazıyor. İkisini de belirttim.
- **Röle gerilimi:** klemens tablosunda 24 V DC, bağlantı şemasında 28 V DC geçiyor. Tablodaki 24 V DC değerini kullandım.
- **Giriş adları:** klemens tablosu `MI0–MI3`, şema ve parametre bölümü `M0–M3` diyor. Ad olarak `M0–M3` kullandım, `MI` karşılığını açıklamaya ekledim.
- **Parametre adresleri:** genel `ggnnH` parametre adresi satırını tabloya almadım.
STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/delta-vfd-l_90.txt
Build/Test: `python logs/kilavuz/tablo.py ozet delta-vfd-l` → 0 hata, 0 şüpheli; `git status --short` → çıktı boş; build çalıştırılmadı (`src/` değişmedi)
Remaining: `ozet` hâlâ eksik bölümler bildiriyor (bağlantı şekilleri, arıza kodları ve 8 parametre: 5-10, 5-13, 5-16, 5-27, 5-32, 5-35, 5-36, 5-40); bunlar bu görevin kapsamı dışında.
