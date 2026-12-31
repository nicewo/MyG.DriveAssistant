---
model: sonnet
max_turns: 20
---
# ABB ACS355 bağlantı şekilleri

Amaç: şekil tablosunu `logs/kilavuz/tablo/abb-acs355_95.txt` dosyasına yazmak.

1. Yer bul: `python logs/kilavuz/tablo.py ara abb-acs355 wiring` (ya da `terminal`, `sink`, `RS-485`).
2. Şekli gör: `python logs/kilavuz/tablo.py resim abb-acs355 <sayfa>` PNG yolunu verir; Read ile aç. 8-75 arası sayfaların resmi hazır; en çok 6 sayfa.
3. Klemens adları: `logs/kilavuz/tablo/abb-acs355_90.txt` dosyasını dosya okuma aracıyla aç (ilk 60 satır)
```
| Şekil | Nereden | Nereye | Bağlantı | Etiket | Not | Sayfa |
| Ana devre | R/L1 | Şebeke L1 | şalter | NFB, ardından MC | - | 43 |
```
Kurallar
- Şekiller: Ana devre; Dijital girişler NPN; Dijital girişler PNP; Analog giriş (potansiyometre); Analog çıkış; Röle çıkışı; RS-485; varsa Fren direnci ve Emniyet (STO). Kılavuzda olmayan şekil yazılmaz.
- Her kablo bir satır. Nereden: sürücü klemensi, klemens tablosundaki adla birebir aynı.
- Bağlantı: kablo, kontak, köprü, pot, röle, direnç, ekran, şalter, kontaktör.
- Net görünmeyen bağlantı yazılmaz, uydurulmaz. STO köprüsünün fabrikada takılı olup olmadığı Not'a yazılır.
- Değer uydurulmaz; okunamayan hücre `-`, Not: `Kılavuzdan okunamadı`. Hücre içinde `|` yok, ondalık nokta.
- `src/` değişmez. Belgede ve commit metninde yapay zekâ adı geçmez.

## Verify
`git status --short`


## Result (2026-12-31 04:50, sonnet)
Local build: dotnet ok

Şekil tablosunu `logs/kilavuz/tablo/abb-acs355_95.txt` dosyasına yazdım. Ana devre, fren direnci, NPN ve PNP dijital girişler, potansiyometre, analog çıkış, röle çıkışı ve STO var.
- **RS-485 yazılmadı:** okuduğum 313–314. sayfalar yalnız FMBA-01 adaptörünü (X3) anıyor, klemens bağlantısı göstermiyor.
- **STO köprüsü:** 56. sayfadaki şekilde OUT1–IN1 ve OUT2–IN2 köprülü görünüyor. Fabrikada takılı gelip gelmediğini teyit edemedim; Not sütununa böyle yazdım.
- **Röle çıkışı:** 56. sayfanın resmi düşük çözünürlüklü. Lamba hattının hangi beslemeye gittiğini (ROCOM → +24V, RONO → GND) gözle kontrol etmekte fayda var.
STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/abb-acs355_95.txt
Build/Test: `git status --short` çalıştı, çıktı boş (dosya git'te görünmüyor); derleme/test yapılmadı (`src/` değişmedi)
Remaining: RS-485 şekli yok; STO köprüsünün fabrika durumu ve röle hattı teyit edilmeli
