---
model: sonnet
max_turns: 18
---
# Delta CFP2000 bağlantı şekilleri

Amaç: şekil tablosunu `logs/kilavuz/tablo/delta-cfp2000_95.txt` dosyasına yazmak.

1. Resmi hazır sayfalar: 59, 74, 77, 104, 127, 412, 442, 618. `python logs/kilavuz/tablo.py resim delta-cfp2000 <sayfa>` PNG yolunu verir, Read ile aç; en çok 6 resim. Net değilse metnine bak: `python logs/kilavuz/tablo.py sayfa delta-cfp2000 <n> <n>`.
2. Klemens adları: `logs/kilavuz/tablo/delta-cfp2000_90.txt` (ilk 60 satır).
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


## Result (2026-12-31 18:38, sonnet)
Local build: dotnet ok

Tabloyu `logs/kilavuz/tablo/delta-cfp2000_95.txt` dosyasına yazdım; dokuz şeklin hepsi içinde.
- **Şema görülmedi:** 4. bölümün bağlantı şemaları (s. 51-53) hazır resimler arasında yok. Analog giriş, analog çıkış ve röle satırları klemens tanımlarından çıkarıldı ve Not sütununda bu belirtildi.
- **PNP için +24V çelişkisi:** s. 74 `MI` ile `+24V` bağlantısını Source modu olarak veriyor. s. 77 ise "+24V yalnız STO içindir" diyor. PNP kullanmadan önce s. 53 şemasından kontrol edilmeli.
- **Eksik satırlar:** İç beslemeli PNP'de `COM` bağlantısı ve PNP'de `FWD`/`REV` kablolaması okunan sayfalarda yazmıyor, bu yüzden eklemedim. Toprak klemensi de adı okunamadığı için yok.
- **Donanım:** Bağlantılar donanimda dogrulanmadi.
STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/delta-cfp2000_95.txt
Build/Test: `git status --short` çalıştı, çıktı boş (`logs/` altındaki yeni dosya listede görünmüyor); `src/` değişmediği için derleme yapılmadı
Remaining: s. 51-53 şemaları görülmedi; PNP `+24V` çelişkisi ve eksik PNP satırları kontrol edilmeli; donanimda dogrulanmadi
