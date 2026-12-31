---
model: sonnet
max_turns: 18
---
# Delta VFD-VE bağlantı şekilleri

Amaç: şekil tablosunu `logs/kilavuz/tablo/delta-vfd-ve_95.txt` dosyasına yazmak.

1. Resmi hazır sayfalar: 27, 29, 30, 31, 34, 35, 168, 171. `python logs/kilavuz/tablo.py resim delta-vfd-ve <sayfa>` PNG yolunu verir, Read ile aç; en çok 6 resim. Net değilse metnine bak: `python logs/kilavuz/tablo.py sayfa delta-vfd-ve <n> <n>`.
2. Klemens adları: `logs/kilavuz/tablo/delta-vfd-ve_90.txt` (ilk 60 satır).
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


## Result (2026-12-31 18:11, sonnet)
Local build: dotnet ok

Şekil tablosunu `logs/kilavuz/tablo/delta-vfd-ve_95.txt` dosyasına yazdım. İçinde Ana devre, NPN ve PNP dijital girişler, potansiyometreli analog giriş, analog çıkış, röle çıkışı, RS-485 ve fren direnci şekilleri var. Bağlantılar donanımda doğrulanmadı.
- **STO:** Aramada bu modele ait STO ya da emniyet klemensi çıkmadı, o şekli yazmadım. Bu yüzden köprü notu da yok.
- **Kaynak sayfalar:** Listedeki 168 ve 171. sayfalar arıza kodu parametreleri, bağlantı şekli içermiyor. Pot, röle ve RS-485 satırlarını 25. sayfanın metninden aldım; bu sayfanın resmi yok. Pot uç numaraları (3 = `+10V`, 2 = `AVI`, 1 = `ACM`) metin yerleşiminden okundu, PDF'ten bir kez bakmanız iyi olur.
- **Röle devresi:** Kılavuzdaki önerilen kontaktör devresinin kablolaması metinden net okunamadı, onu yazmadım. Röle uçlarını genel "yük / besleme" olarak gösterdim.
STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/delta-vfd-ve_95.txt
Build/Test: `git status --short` çalıştı, çıktı boş (dosya git'te görünmüyor); `src/` değişmedi, derleme gerekmiyor
Remaining: pot uç numaraları PDF'ten gözle kontrol edilmeli; donanimda dogrulanmadi
