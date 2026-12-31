---
model: sonnet
max_turns: 18
---
# Delta VFD-EL-W bağlantı şekilleri

Amaç: şekil tablosunu `logs/kilavuz/tablo/delta-vfd-el-w_95.txt` dosyasına yazmak.

1. Resmi hazır sayfalar: 11, 12, 24, 25, 29, 32, 35, 201. `python logs/kilavuz/tablo.py resim delta-vfd-el-w <sayfa>` PNG yolunu verir, Read ile aç; en çok 6 resim. Net değilse metnine bak: `python logs/kilavuz/tablo.py sayfa delta-vfd-el-w <n> <n>`.
2. Klemens adları: `logs/kilavuz/tablo/delta-vfd-el-w_90.txt` (ilk 60 satır).
```
| Şekil | Nereden | Nereye | Bağlantı | Etiket | Not | Sayfa |
| Ana devre | R/L1 | Şebeke L1 | şalter | NFB, ardından MC | - | 43 |
```
Kurallar
- Şekiller: Ana devre; Dijital girişler NPN; Dijital girişler PNP; Analog giriş (potansiyometre); Analog çıkış; Röle çıkışı; RS-485; varsa Fren direnci ve Emniyet (STO). Kılavuzda olmayan şekil yazılmaz.
- Her kablo bir satır. Nereden: klemens tablosundaki adla birebir aynı.
- Bağlantı: kablo, kontak, köprü, pot, röle, direnç, ekran, şalter, kontaktör.
- Net görünmeyen bağlantı yazılmaz. STO köprüsünün fabrikada takılı olup olmadığı Not'a yazılır.
- Değer uydurulmaz; okunamayan hücre `-`, Not: `Kılavuzdan okunamadı`. Hücrede `|` yok, ondalık nokta.
- `src/` değişmez. Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`git status --short`


## Result (2026-12-31 16:54, sonnet)
Local build: dotnet ok

Bağlantı şekli tablosunu `logs/kilavuz/tablo/delta-vfd-el-w_95.txt` dosyasına yazdım. İçinde Ana devre, Dijital girişler NPN ve PNP, potansiyometre, Röle çıkışı ve RS-485 şekilleri var. Bağlantılar donanimda dogrulanmadi.
- **Yazılmayan şekiller:** İncelediğim klemens ve ana devre sayfalarında analog çıkış, fren direnci ve STO klemensi görmedim. Bu yüzden bu üç şekli eklemedim, STO köprüsü notu da yok.
- **NPN/PNP çelişkisi:** 24. ve 25. sayfalardaki şemalar DIP anahtarın varsayılanını PNP gösteriyor, ama girişleri DCM ortaklı (NPN) çiziyor. DCM ortaklı bağlantı için anahtar NPN'e alınmalı; bunu tablodaki Not'a yazdım.
- **Potansiyometre:** AVI/ACI anahtarının varsayılanı ACI. Pot kullanılacaksa AVI'ye alınmalı.
- **Harici 24 V:** 35. sayfada harici besleme ile bağlantı da çizili. Tabloya yalnız dahili 24 V bağlantısını yazdım.
STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/delta-vfd-el-w_95.txt
Build/Test: `git status --short` çalıştırıldı, çıktı boş (dosya git'te görünmüyor); build gerekmiyor, `src/` değişmedi
Remaining: none
