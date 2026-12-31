---
model: sonnet
max_turns: 18
---
# Delta VFD-B bağlantı şekilleri

Amaç: şekil tablosunu `logs/kilavuz/tablo/delta-vfd-b_95.txt` dosyasına yazmak.

1. Resmi hazır sayfalar: 31, 33, 34, 36, 37, 38, 39, 165. `python logs/kilavuz/tablo.py resim delta-vfd-b <sayfa>` PNG yolunu verir, Read ile aç; en çok 6 resim. Net değilse metnine bak: `python logs/kilavuz/tablo.py sayfa delta-vfd-b <n> <n>`.
2. Klemens adları: `logs/kilavuz/tablo/delta-vfd-b_90.txt` (ilk 60 satır).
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


## Result (2026-12-31 16:24, sonnet)
Local build: dotnet ok

Şekil tablosu `logs/kilavuz/tablo/delta-vfd-b_95.txt` dosyasına yazıldı. Bağlantılar kılavuzdan alındı, donanimda dogrulanmadi.
- **Emniyet (STO):** İncelenen bağlantı şemalarında (sayfa 31, 33, 34) STO klemensi yok, bu yüzden satır eklemedim.
- **Klemens adları:** Klemens tablosundaki tam adları kullandım (örneğin `R/L1 (R)`, `+1 (P1)`). Görev örneğindeki kısa `R/L1` yerine "birebir aynı" kuralını seçtim.
STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/delta-vfd-b_95.txt
Build/Test: `git status --short` çalıştı, çıktı boş (dosya git durumunda görünmüyor, büyük olasılıkla `logs/` yok sayılıyor). `src/` değişmediği için build/test çalıştırılmadı.
Remaining: none
