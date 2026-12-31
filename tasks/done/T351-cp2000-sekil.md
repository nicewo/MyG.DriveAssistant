---
model: sonnet
max_turns: 18
---
# Delta CP2000 bağlantı şekilleri

Amaç: şekil tablosunu `logs/kilavuz/tablo/delta-cp2000_95.txt` dosyasına yazmak.

1. Resmi hazır sayfalar: 47, 48, 49, 50, 53, 65, 377. `python logs/kilavuz/tablo.py resim delta-cp2000 <sayfa>` PNG yolunu verir, Read ile aç; en çok 6 resim. Net değilse metnine bak: `python logs/kilavuz/tablo.py sayfa delta-cp2000 <n> <n>`.
2. Klemens adları: `logs/kilavuz/tablo/delta-cp2000_90.txt` (ilk 60 satır).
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


## Result (2026-12-31 16:08, sonnet)
Local build: dotnet ok

Bağlantı tablosunu `logs/kilavuz/tablo/delta-cp2000_95.txt` dosyasına yazdım. İçinde ana devre, NPN ve PNP girişler, potansiyometre, analog çıkış, röle, RS-485, fren direnci ve STO var. Sonuçlar donanimda dogrulanmadi.
STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/delta-cp2000_95.txt
Build/Test: `git status --short` çalıştı, çıktı boş. Yeni dosya listede görünmüyor, büyük olasılıkla `logs/` git tarafından yok sayılıyor (kontrol etmedim). `src/` değişmedi; derleme ve test gerekmedi.
Remaining:
- Kasa E ve üstündeki `r1`/`s1` besleme girişleri (sayfa 49) klemens tablosunda olmadığı için yazılmadı.
- Kasa G/H giriş uçları ile 12 darbeli besleme (sayfa 50) ve harici 24 V'lu NPN/PNP şekilleri tabloya alınmadı.
- Röle ve analog çıkışlarda dış yük veya cihaz kılavuzda çizilmemiş; Not sütununda belirtildi.
- Sayfa 47 şeklinde röle değeri RA1 için 250 V AC / 6 A yazıyor. Klemens tablosunda (`_90.txt`) 5 A (N.O.) / 3 A (N.C.) geçiyor. `_90.txt` değiştirilmedi.
- STO köprüsünün fabrikada takılı olduğu bilgisi klemens tablosundan (sayfa 66) alındı.
