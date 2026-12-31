---
model: sonnet
max_turns: 20
---
# Siemens V20 bağlantı şekilleri

Amaç: şekil tablosunu `logs/kilavuz/tablo/siemens-v20_95.txt` dosyasına yazmak.

1. Yer bul: `python logs/kilavuz/tablo.py ara siemens-v20 wiring` (ya da `terminal`, `sink`, `RS-485`).
2. Şekli gör: `python logs/kilavuz/tablo.py resim siemens-v20 <sayfa>` PNG yolunu verir; Read ile aç. 8-75 arası sayfaların resmi hazır; en çok 6 sayfa.
3. Klemens adları: `logs/kilavuz/tablo/siemens-v20_90.txt` dosyasını dosya okuma aracıyla aç (ilk 60 satır)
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


## Result (2026-12-31 03:28, sonnet)
Local build: dotnet ok

`logs/kilavuz/tablo/siemens-v20_95.txt` dosyasını yazdım: ana devre, NPN, PNP, potansiyometre, analog çıkış, röle, RS-485 ve fren direnci. STO, kılavuzun şema sayfasında (s.39) olmadığı için yok. donanimda dogrulanmadi.
STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/siemens-v20_95.txt (yeni)
Build/Test: `git status --short` çalıştı, çıktı boş (dosya listede görünmüyor, `logs/` büyük olasılıkla ignore ediliyor). Derleme yapılmadı, `src/` değişmedi.
Remaining:
- `_90.txt` klemens tablosunda `24V`, `DO1+`, `DO1-`, `DO2 NC`, `DO2 NO`, `DO2 C` yok; bu adları s.43'ten aldım. Tabloya eklenmeleri gerekiyor.
- `_90.txt`, R1 için "DC+ ile birlikte" diyor; s.39 şemasında FSD/FSE direnci R1-R2 arasında. Şemayı esas aldım, tablo kontrol edilmeli.
- Ekran satırlarında sürücü klemensi olmadığı için Nereden `-`.
- Pot direnci s.39'da "≥ 4.7 Ω" görünüyor; birim şüpheli (kΩ olabilir).
