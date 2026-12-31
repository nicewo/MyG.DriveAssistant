---
model: sonnet
max_turns: 18
---
# Yaskawa GA500 bağlantı şekilleri

Amaç: şekil tablosunu `logs/kilavuz/tablo/yaskawa-ga500_95.txt` dosyasına yazmak.

1. Resmi hazır sayfalar: 45, 53, 80, 81, 88, 250, 403, 723. `python logs/kilavuz/tablo.py resim yaskawa-ga500 <sayfa>` PNG yolunu verir, Read ile aç; en çok 6 resim. Net değilse metnine bak: `python logs/kilavuz/tablo.py sayfa yaskawa-ga500 <n> <n>`.
2. Klemens adları: `logs/kilavuz/tablo/yaskawa-ga500_90.txt` (ilk 60 satır).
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


## Result (2027-01-01 01:18, sonnet)
Local build: dotnet ok

STATUS: SUCCESS
Files changed: `logs/kilavuz/tablo/yaskawa-ga500_95.txt` (yeni)
Build/Test: `git status --short` çalıştı, çıktı boş; `src/` değişmedi, derleme gerekmiyor. Bağlantılar donanimda dogrulanmadi.
Remaining:
- Analog giriş (potansiyometre) ve röle çıkışı şekilleri yazılmadı. Kablolama şemasının olduğu sayfanın resmi yoktu (sayfa 52 için alınamadı), bağlantılar net görülemedi.
- Ana devrede şalter ve kontaktör yazılmadı, aynı nedenle.
- Fren direnci, RS-485, analog çıkış ve ana devre satırları şema yerine kılavuzun metnine ve klemens tablolarına dayanıyor.
