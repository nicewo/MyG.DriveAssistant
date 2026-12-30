---
model: sonnet
max_turns: 20
---
# Fuji FRENIC-Mini C2 bağlantı şekilleri

Amaç: şekil tablosunu `logs/kilavuz/tablo/fuji-frenic-mini-c2_95.txt` dosyasına yazmak.

1. Yer bul: `python logs/kilavuz/tablo.py ara fuji-frenic-mini-c2 wiring` (ya da `terminal`, `sink`, `RS-485`).
2. Şekli gör: `python logs/kilavuz/tablo.py resim fuji-frenic-mini-c2 <sayfa>` PNG yolunu verir; Read ile aç. 8-75 arası sayfaların resmi hazır; en çok 6 sayfa.
3. Klemens adları: `python -c "print(open('logs/kilavuz/tablo/fuji-frenic-mini-c2_90.txt',encoding='utf-8').read()[:5000])"`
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
