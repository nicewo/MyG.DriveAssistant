---
model: sonnet
max_turns: 18
---
# Danfoss FC 51 bağlantı şekilleri

Amaç: şekil tablosunu `logs/kilavuz/tablo/danfoss-fc51_95.txt` dosyasına yazmak.

1. Resmi hazır sayfalar: 12, 15, 18, 28. `python logs/kilavuz/tablo.py resim danfoss-fc51-isletme <sayfa>` PNG yolunu verir, Read ile aç; en çok 6 resim. Net değilse metnine bak: `python logs/kilavuz/tablo.py sayfa danfoss-fc51-isletme <n> <n>`.
2. Klemens adları: `logs/kilavuz/tablo/danfoss-fc51_90.txt` (ilk 60 satır).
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


## BLOCKED (2026-12-31 22:00)
Şekil tablosunu yalnızca kısmen yazdım: Ana devre, RS-485 ve Fren direnci var. Dijital girişler (NPN/PNP), analog giriş, analog çıkış ve röle çıkışı eksik.
- **Neden eksik:** Bu bağlantıların şemaları kılavuzun 13. ve 14. sayfalarında (Illustration 1.5 ve 1.6). Bu sayfaların hazır resmi yok, metinlerinde de yalnızca şekil başlığı ve notlar var. PDF'ten `pdftoppm` ile resim üretmeyi denedim, komut onay istediği için çalışmadı. Görünmeyen bağlantıyı yazmadım.
- **Emniyet (STO):** Baktığım sayfalarda STO'ya rastlamadım, bu yüzden satır eklemedim. Kılavuzun tamamını taramadım.
- **Ana devre:** Kılavuzun baktığım sayfalarında şalter veya kontaktör görmediğim için eklemedim.
- **Gereken:** 13. ve 14. sayfaların PNG'leri `logs/kilavuz/resim/` altına `danfoss-fc51-isletme-13.png` ve `-14.png` adıyla üretilmeli, ya da `pdftoppm` komutuna izin verilmeli. PDF: `D:\Github\_kilavuz-aktar\pdf\danfoss-fc51-isletme.pdf`.
STATUS: BLOCKED
Files changed: logs/kilavuz/tablo/danfoss-fc51_95.txt (yeni, kısmi; `git status` çıktısında görünmüyor)
Build/Test: `git status --short` çalıştı, çıktı boş; derleme/test yok (`src/` değişmedi). Bağlantılar donanimda dogrulanmadi.
Remaining: 13. ve 14. sayfa resimleri gerekli; Dijital girişler NPN/PNP, Analog giriş, Analog çıkış ve Röle çıkışı satırları yazılmadı


## Yerine
T638-fc51-e700-cu240e2-programa
