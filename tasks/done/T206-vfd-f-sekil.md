---
model: sonnet
max_turns: 24
---
# Delta VFD-F bağlantı şekilleri

Amaç: şekil tablosunu `logs/kilavuz/tablo/delta-vfd-f_95.txt` dosyasına yazmak.

1. Yer bul: `python logs/kilavuz/tablo.py ara delta-vfd-f wiring` (ya da `terminal`, `sink`, `RS-485`).
2. Şekli gör: `python logs/kilavuz/tablo.py resim delta-vfd-f <sayfa>` PNG yolunu verir; Read ile aç. 8-75 arası sayfaların resmi hazır; en çok 6 sayfa.
3. Klemens adları: `python -c "import json;print([t['name'] for t in json.load(open('src/MyG.DriveAssistant.Core/Data/manuals/delta/vfd-f.json',encoding='utf-8'))['terminals']])"`
```
| Şekil | Nereden | Nereye | Bağlantı | Etiket | Not | Sayfa |
| Ana devre | R/L1 | Şebeke L1 | şalter | NFB, ardından MC | - | 43 |
```
Kurallar
- Şekiller: Ana devre; Dijital girişler NPN; Dijital girişler PNP; Analog giriş (potansiyometre); Analog çıkış; Röle çıkışı; RS-485; varsa Fren direnci ve Emniyet (STO). Kılavuzda olmayan şekil yazılmaz.
- Her kablo bir satır. Nereden: sürücü klemensi, klemens tablosundaki adla birebir aynı.
- Bağlantı: kablo, kontak, köprü, pot, röle, direnç, ekran, şalter, kontaktör.
- Net görünmeyen bağlantı yazılmaz, uydurulmaz. STO köprüsünün fabrikada takılı olup olmadığı Not'a yazılır.
- Belgede ve commit metninde yapay zekâ adı geçmez. `src/` altındaki JSON elle düzenlenmez.

Son: `python logs/kilavuz/tablo.py ozet delta-vfd-f`, HATA kalmayınca `python logs/kilavuz/tablo.py yaz delta-vfd-f`. YAZILMADI çıkarsa nedenini sonuçta yaz.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`


## Result (2026-12-30 21:13, sonnet)
Local build: dotnet ok

VFD-F bağlantı şekilleri `logs/kilavuz/tablo/delta-vfd-f_95.txt` dosyasına yazıldı ve `vfd-f.json`'a aktarıldı. Şekiller: ana devre, NPN ve PNP dijital girişler, potansiyometre, analog çıkış, röle çıkışı, RS-485 ve fren direnci. STO şekli eklemedim, çünkü baktığım bağlantı şemalarında (s. 13-15) böyle bir devre yok. Sonuç 'donanimda dogrulanmadi'.
- **Röle çıkışı:** şemada klemensler `RB` / `RC` yazıyor. Klemens tablosundaki `RB1` / `RC1` ile eşledim ve bunu Not sütununa yazdım.
- **Büyük gövdeler:** fren ünitesi şemada `+2` ve `-` uçlarına bağlı. Tablodaki karşılıkları `+2/B1` ve `DC-` olarak yazıldı.
- **DC reaktör:** `+1` ile `+2` arasındaki bağlantıyı şemada net seçemediğim için yazmadım.
STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/delta-vfd-f_95.txt, src/MyG.DriveAssistant.Core/Data/manuals/delta/vfd-f.json (`tablo.py yaz` ile)
Build/Test: `python logs/kilavuz/tablo.py ozet delta-vfd-f` → 0 hata, 1 şüpheli; `tablo.py yaz` → YAZILDI (209 parametre); `dotnet test --solution MyG.DriveAssistant.slnx` → 640/640 başarılı
Remaining: `ozet` çıktısında 00-09 parametresi için şüpheli uyarısı var ("kod 115. sayfada geçmiyor"); şekil tablosuyla ilgili değil, dokunmadım.
