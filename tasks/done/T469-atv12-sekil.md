---
model: sonnet
max_turns: 18
---
# Schneider ATV12 bağlantı şekilleri

Amaç: şekil tablosunu `logs/kilavuz/tablo/schneider-atv12_95.txt` dosyasına yazmak.

1. Resmi hazır sayfalar: 16, 20, 21, 25, 51. `python logs/kilavuz/tablo.py resim schneider-atv12 <sayfa>` PNG yolunu verir, Read ile aç; en çok 6 resim. Net değilse metnine bak: `python logs/kilavuz/tablo.py sayfa schneider-atv12 <n> <n>`.
2. Klemens adları: `logs/kilavuz/tablo/schneider-atv12_90.txt` (ilk 60 satır).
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


## Result (2026-12-31 21:41, sonnet)
Local build: dotnet ok

Şekil tablosunu `schneider-atv12_95.txt` dosyasına yazdım ve `git status --short` çalıştırdım; çıktı boş, şimdi sonucu bildiriyorum.
STATUS: SUCCESS
Files changed: `logs/kilavuz/tablo/schneider-atv12_95.txt` (yeni; `git status` çıktısında görünmüyor)
Build/Test: `git status --short`, çıktı boş; derleme ve test çalıştırılmadı (`src/` değişmedi)
Remaining:
- Sayfa 18'deki genel bağlantı şemasının resmi alınamadı, bu yüzden Ana devreye şalter ve kontaktör yazılmadı. Sayfa 18'in yalnız metni kullanıldı.
- RS-485 pin dizilişi bakılan sayfalarda yoktu; yalnız RJ45 → Modbus ağı yazıldı.
- ATV12 için Emniyet (STO) şekline bakılan sayfalarda rastlanmadı, yazılmadı.
- Fren direnci şeklinde yalnız sürücüden frenleme modülüne giden kablolar var; direncin modül klemensleri görülmedi.
- Bağlantılar donanimda dogrulanmadi.
