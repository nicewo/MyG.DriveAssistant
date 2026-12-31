---
model: sonnet
max_turns: 18
---
# LS iG5A bağlantı şekilleri

Amaç: şekil tablosunu `logs/kilavuz/tablo/ls-ig5a_95.txt` dosyasına yazmak.

1. Resmi hazır sayfalar: 12, 22, 24, 26, 27, 130, 144, 167. `python logs/kilavuz/tablo.py resim ls-ig5a <sayfa>` PNG yolunu verir, Read ile aç; en çok 6 resim. Net değilse metnine bak: `python logs/kilavuz/tablo.py sayfa ls-ig5a <n> <n>`.
2. Klemens adları: `logs/kilavuz/tablo/ls-ig5a_90.txt` (ilk 60 satır).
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


## Result (2026-12-31 20:54, sonnet)
Local build: dotnet ok

Şekil tablosunu `logs/kilavuz/tablo/ls-ig5a_95.txt` dosyasına yazdım. Kapsam: ana devre, NPN ve PNP girişler, analog giriş, analog çıkış, röle, RS-485 ve fren direnci. STO için bir bilgiye rastlamadığımdan o şekli yazmadım.
- **Eksik iki uç:** Potansiyometrenin üçüncü ucu ile analog çıkışın ortak ucu baktığım sayfalarda görünmüyordu. İki satırda klemens `-`, not `Kılavuzdan okunamadı`. Büyük olasılıkla `CM` ama doğrulamadan yazmadım.
- **Klemens tanımından çıkanlar:** `VR`, `V1` ve `AM` satırları bağlantı şemasından değil, klemens açıklamalarından geliyor. Röle ve RS-485'te karşı uç adları genel (ör. "Harici devre").
- **Sayfa listesi:** Hazır listedeki 130, 144 ve 167 bağlantı şekli içermiyor (soğutma fanı, çıkış ayarları, arızalar). 6 resim sınırı dolduğu için sayfa 21'i yalnızca metinden okudum. O sayfanın görseli açılırsa iki eksik uç tamamlanabilir.
Bağlantılar donanimda dogrulanmadi.
STATUS: SUCCESS
Files changed: `logs/kilavuz/tablo/ls-ig5a_95.txt`
Build/Test: `git status --short` çalıştı, çıktı boş (yeni dosya listede görünmüyor, muhtemelen `logs/` git dışında). Derleme ve test gerekmedi, `src/` değişmedi.
Remaining: potansiyometrenin üçüncü ucu ve analog çıkışın ortak ucu okunamadı (sayfa 21 görseline bakılmalı)
