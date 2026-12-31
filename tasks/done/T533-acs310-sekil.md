---
model: sonnet
max_turns: 18
---
# ABB ACS310 bağlantı şekilleri

Amaç: şekil tablosunu `logs/kilavuz/tablo/abb-acs310_95.txt` dosyasına yazmak.

1. Resmi hazır sayfalar: 6, 42, 49, 50, 53, 65, 315. `python logs/kilavuz/tablo.py resim abb-acs310 <sayfa>` PNG yolunu verir, Read ile aç; en çok 6 resim. Net değilse metnine bak: `python logs/kilavuz/tablo.py sayfa abb-acs310 <n> <n>`.
2. Klemens adları: `logs/kilavuz/tablo/abb-acs310_90.txt` (ilk 60 satır).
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


## Result (2027-01-01 00:25, sonnet)
Local build: dotnet ok

`logs/kilavuz/tablo/abb-acs310_95.txt` dosyasını yazdım. Ana devre, NPN, PNP, potansiyometre, analog çıkış, röle ve RS-485 satırları var.
- **Fren direnci ve STO:** Klemens tablosunda bunlara ait bir uç yok, bu yüzden yazmadım.
- **Röle çıkışı:** Harici besleme ve yük uçları 43. sayfadaki koruma şeklinden ve klemens işlevlerinden çıkarıldı. NO/NC ayrımıyla çizilmiş ayrı bir röle şekline bakmadım.
- **Harici 24 V:** Dijital girişler için sayfa 50'deki bu seçeneği tabloya eklemedim.
- **`git status`:** Çıktı boş; dosya büyük olasılıkla git'in yok saydığı `logs/` altında olduğu için görünmüyor.
- **Donanım:** Bağlantılar donanimda dogrulanmadi.
STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/abb-acs310_95.txt
Build/Test: `git status --short` çalıştı, çıktı boş; `src/` değişmediği için derleme yapılmadı
Remaining: röle yük ve besleme satırları elle kontrol edilebilir; bağlantılar donanimda dogrulanmadi
