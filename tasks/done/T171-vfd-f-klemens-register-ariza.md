---
model: haiku
max_turns: 18
---
# Delta VFD-F klemens, register, arıza

Amaç: üç tabloyu `logs/kilavuz/tablo/delta-vfd-f_90.txt` dosyasına yazmak.

Yer bul: `python logs/kilavuz/tablo.py ara delta-vfd-f <kelime>` (sayfa listesi verir; ör. `control terminal`, `2103H`, `3000H`, `overcurrent`). Oku: `python logs/kilavuz/tablo.py sayfa delta-vfd-f <ilk> <son>`, toplam en çok 20 sayfa.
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

Bitince `python logs/kilavuz/tablo.py ozet delta-vfd-f`: bu tablolarla ilgili HATA kalmasın.

## Verify
`git status --short`


## Result (2026-12-30 19:43, sonnet)
Local build: dotnet ok

Üç tablo (klemens, register, arıza kodları) `logs/kilavuz/tablo/delta-vfd-f_90.txt` dosyasında. Önceki denemeden kalan dosyayı korudum, yalnız arıza tablosundaki eksikleri tamamladım.
- 108-113. sayfalardaki açıklamalardan 13 kodun neden ve çözüm hücrelerini doldurdum (09, 17, 20, 24, 26-34). Hata adları metne çıkmadığı için eşleştirmeyi açıklama metnine göre yaptım ve bunu dosyaya not düştüm.
- 13 (GFF) satırını düzelttim: donanım hatası metni yerine 112. sayfadaki toprak hatası açıklaması yazıldı.
- 06, 07, 08, 22 ve 23 kodlarının neden ve çözüm hücreleri `-` kaldı (`Kılavuzdan okunamadı`). 00, 19 ve 25'te de açıklama yok.
`ozet` çıktısı 0 hata veriyor. Kalan "şüpheli" (00-09 parametresi) ve eksik "Bağlantı şekilleri" bölümü bu üç tabloyla ilgili değil. `git status --short` boş döndü, `src/` değişmedi.
STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/delta-vfd-f_90.txt
Build/Test: `git status --short` (boş); `python logs/kilavuz/tablo.py ozet delta-vfd-f` (0 hata, 1 şüpheli); derleme çalıştırılmadı (kod değişmedi)
Remaining: 06, 07, 08, 22, 23 kodlarının neden/çözüm hücreleri okunamadı; açıklamayla yapılan eşleştirme kılavuzun görsel sayfalarından (108-113) kontrol edilmeli
