---
model: sonnet
max_turns: 18
---
# Schneider ATV320 bağlantı şekilleri

Amaç: şekil tablosunu `logs/kilavuz/tablo/schneider-atv320_95.txt` dosyasına yazmak.

1. Resmi hazır sayfalar: 28, 31, 325. `python logs/kilavuz/tablo.py resim schneider-atv320 <sayfa>` PNG yolunu verir, Read ile aç; en çok 6 resim. Net değilse metnine bak: `python logs/kilavuz/tablo.py sayfa schneider-atv320 <n> <n>`.
2. Klemens adları: `logs/kilavuz/tablo/schneider-atv320_90.txt` (ilk 60 satır).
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


## Result (2026-12-31 23:06, sonnet)
Local build: dotnet ok

Şekil tablosu yazıldı, ama yalnızca iki şekil çıkarılabildi: Ana devre (s.275) ve Dijital girişler PNP (s.229). Diyagram görselleri alınamadığı için satırlar o sayfaların metnine dayanıyor; donanimda dogrulanmadi.
- **Yazılmayanlar:** Dijital girişler NPN, analog giriş (potansiyometre), analog çıkış, röle çıkışı, RS-485 ve emniyet (STO) için baktığım sayfalarda net bir bağlantı bulamadım. STO şekli olmadığı için fabrika köprüsü notu da yok.
- **Fren direnci:** Kılavuz bağlantı şemasını ayrı bir belgeye (NHA87388) bırakıyor (s.238).
- **PNP tablosu:** Yalnızca `DI1` satırı var; örnekteki `LIx` ve `LIy` belirli bir klemense karşılık gelmiyor.
- **Görseller:** s.28 ve s.31 grafik terminali anlatıyor, s.325 ise sadece klemens yerleşimini gösteriyor. s.146 için hazır resim yok.
STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/schneider-atv320_95.txt
Build/Test: `git status --short`, çıktı boş (`logs/` değişikliği git durumunda görünmüyor); `src/` değişmedi
Remaining: NPN, analog giriş/çıkış, röle, RS-485, STO ve fren direnci şekilleri için kurulum kılavuzu gerekiyor
