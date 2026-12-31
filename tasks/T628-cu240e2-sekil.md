---
model: sonnet
max_turns: 18
---
# Siemens G120 CU240E-2 bağlantı şekilleri

Amaç: şekil tablosunu `logs/kilavuz/tablo/siemens-g120-cu240e2_95.txt` dosyasına yazmak.

1. Resmi hazır sayfalar: 7, 39, 47, 124, 177. `python logs/kilavuz/tablo.py resim siemens-g120-cu240e2-isletme <sayfa>` PNG yolunu verir, Read ile aç; en çok 6 resim. Net değilse metnine bak: `python logs/kilavuz/tablo.py sayfa siemens-g120-cu240e2-isletme <n> <n>`.
2. Klemens adları: `logs/kilavuz/tablo/siemens-g120-cu240e2_90.txt` (ilk 60 satır).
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
