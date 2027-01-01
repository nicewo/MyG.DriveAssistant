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


## Result (2027-01-01 13:34, sonnet)
Local build: dotnet ok

Şekil tablosu `logs/kilavuz/tablo/siemens-g120-cu240e2_95.txt` dosyasına yazıldı. Kapsadığı şekiller: ana devre, NPN ve PNP dijital girişler, potansiyometreli analog giriş, analog çıkış, röle çıkışı ve RS-485. Bağlantılar donanimda dogrulanmadi.
- **Emniyet (STO):** Yazılmadı. Kılavuzda yalnızca DI4/DI5'in F-DI0 olarak eşlendiği geçiyor (PDF s.48). Baktığım sayfalarda bağlantı çizimi ya da fabrika köprüsü bilgisi görmedim.
- **Fren direnci:** Yazılmadı. PDF s.36'daki şema metin olarak bozuk çıkıyor ve bu sayfanın hazır resmi yok.
- **Ana devre:** Şalter ve kontaktör satırı eklenmedi, çünkü açtığım sayfada bunlar geçmiyor.
- **RS-485:** Kılavuz pin 2 ve 3 için A/B adı vermiyor, bu yüzden tabloda da yok.
- **Resimler:** s.7 yerine metnine baktım (içindekiler sayfası). s.47'nin okunması için `logs/kilavuz/resim/` altına büyütülmüş bir kırpma kaydettim.
STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/siemens-g120-cu240e2_95.txt
Build/Test: `git status --short` çalıştırıldı, çıktı boş (`logs/` altı git'te görünmüyor); derleme/test gerekmiyor
Remaining: STO ve fren direnci şekilleri yok (yukarıdaki nedenlerle)
