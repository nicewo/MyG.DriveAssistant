---
model: sonnet
max_turns: 24
---
# Delta MH300 bağlantı şekilleri

Amaç: şekil tablosunu `logs/kilavuz/tablo/delta-mh300_95.txt` dosyasına yazmak.

1. Yer bul: `python logs/kilavuz/tablo.py ara delta-mh300 wiring` (ya da `terminal`, `sink`, `RS-485`).
2. Şekli gör: `python logs/kilavuz/tablo.py resim delta-mh300 <sayfa>` PNG yolunu verir; Read ile aç. 8-75 arası sayfaların resmi hazır; en çok 6 sayfa.
3. Klemens adları: `python -c "import json;print([t['name'] for t in json.load(open('src/MyG.DriveAssistant.Core/Data/manuals/delta/mh300.json',encoding='utf-8'))['terminals']])"`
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

4. Listede olmayan 00-22, 00-23 ve 01-45: `tablo.py ara delta-mh300 <kod>` ile bak. Kılavuzda gerçekten varsa aynı grubun `delta-mh300_*.txt` dosyasına (`grep -n`) aynı sütunlarla ekle; yoksa sonuçta yaz.
Son: `python logs/kilavuz/tablo.py ozet delta-mh300`, HATA kalmayınca `python logs/kilavuz/tablo.py yaz delta-mh300`. YAZILMADI çıkarsa nedenini sonuçta yaz.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`
