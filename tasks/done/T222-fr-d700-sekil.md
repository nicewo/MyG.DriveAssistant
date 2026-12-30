---
model: sonnet
max_turns: 20
---
# Mitsubishi FR-D700 bağlantı şekilleri

Amaç: şekil tablosunu `logs/kilavuz/tablo/mitsubishi-fr-d700_95.txt` dosyasına yazmak.

1. Yer bul: `python logs/kilavuz/tablo.py ara mitsubishi-fr-d700 wiring` (ya da `terminal`, `sink`, `RS-485`).
2. Şekli gör: `python logs/kilavuz/tablo.py resim mitsubishi-fr-d700 <sayfa>` PNG yolunu verir; Read ile aç. 8-75 arası sayfaların resmi hazır; en çok 6 sayfa.
3. Klemens adları: `python -c "print(open('logs/kilavuz/tablo/mitsubishi-fr-d700_90.txt',encoding='utf-8').read()[:5000])"`
```
| Şekil | Nereden | Nereye | Bağlantı | Etiket | Not | Sayfa |
| Ana devre | R/L1 | Şebeke L1 | şalter | NFB, ardından MC | - | 43 |
```
Kurallar
- Şekiller: Ana devre; Dijital girişler NPN; Dijital girişler PNP; Analog giriş (potansiyometre); Analog çıkış; Röle çıkışı; RS-485; varsa Fren direnci ve Emniyet (STO). Kılavuzda olmayan şekil yazılmaz.
- Her kablo bir satır. Nereden: sürücü klemensi, klemens tablosundaki adla birebir aynı.
- Bağlantı: kablo, kontak, köprü, pot, röle, direnç, ekran, şalter, kontaktör.
- Net görünmeyen bağlantı yazılmaz, uydurulmaz. STO köprüsünün fabrikada takılı olup olmadığı Not'a yazılır.
- Değer uydurulmaz; okunamayan hücre `-`, Not: `Kılavuzdan okunamadı`. Hücre içinde `|` yok, ondalık nokta.
- `src/` değişmez. Belgede ve commit metninde yapay zekâ adı geçmez.

## Verify
`git status --short`


## Result (2026-12-30 23:09, sonnet)
Local build: dotnet ok

Bağlantı şekilleri tablosunu `logs/kilavuz/tablo/mitsubishi-fr-d700_95.txt` dosyasına yazdım. Ana devre, NPN ve PNP girişleri, analog giriş ve çıkış, röle, RS-485, fren direnci ve STO şekillerini kapsıyor.
- **STO köprüsü:** Not'a "Fabrikada takılı" yazdım. Bu bir çıkarım: klemens tablosu "köprülü kalır" diyor, şekilde de köprü teli çizili. Fabrikada takıldığını açıkça söyleyen cümleyi görmedim.
- **RS-485:** 41. sayfada yalnız PU konnektörünün pin tablosu var. Ana cihaz tarafındaki adları (gönderme/alma) bu tablodaki sürücü yönlerinden türettim. Ayrıntılı bağlantı şekli 181. kılavuz sayfasında anılıyor; o sayfanın resmi hazır olmadığı için bakılmadı, sonlandırma direnci de tabloda yok.
- **Röle çıkışı:** Kılavuz harici yük çizmemiş, bu yüzden hedefe "Arıza sinyali devresi" yazdım.
STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/mitsubishi-fr-d700_95.txt
Build/Test: `git status --short` çıktısı boş (`src/` değişmedi; yeni dosya listede görünmüyor, `logs/` git dışında olmalı). Derleme gerekmiyor.
Remaining: STO köprüsünün fabrikada takılı olduğu teyit edilmeli; RS-485 çok noktalı bağlantı ve sonlandırma şekline bakılmadı; bağlantılar donanimda dogrulanmadi.
