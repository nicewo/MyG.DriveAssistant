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


## Result (2026-12-30 21:11, sonnet)
Local build: dotnet ok

MH300 şekil tablosu `logs/kilavuz/tablo/delta-mh300_95.txt` dosyasına yazıldı ve `mh300.json` yeniden üretildi (319 parametre, 0 hata). 640 testin hepsi geçti. Bağlantılar `donanimda dogrulanmadi`.
**Yazılan şekiller:** Ana devre, Dijital girişler NPN, Dijital girişler PNP, Analog giriş (potansiyometre), Analog çıkış, RS-485, Fren direnci, Emniyet (STO).
- **Röle çıkışı yazılmadı:** bakılan kontrol devresi şemasında yalnız RA/RB/RC klemensleri ve değerleri var, dış yük bağlantısı çizilmemiş.
- **STO:** S1 ve S2'nin +24V'a köprüsü fabrikada takılı; bu, Not sütununda belirtildi. Kılavuzdaki safety PLC'li alternatif bağlantı tabloya eklenmedi.
- **Klemens adları:** klemens tablosundaki birleşik adlar aynen kullanıldı (örn. `R/L1, S/L2, T/L3`). Hangi uç olduğu Not sütununda yazıyor.
- **Kılavuz sürümü:** sayfa başlıklarında "MH300-L" yazıyor. Profilin hedeflediği modelle aynı olduğunu kontrol etmeye değer.
- **00-22, 00-23, 01-45:** `tablo.py ara` bu kodları kılavuzda bulamadı, bu yüzden eklenmedi.
STATUS: SUCCESS
Files changed: `src/MyG.DriveAssistant.Core/Data/manuals/delta/mh300.json` (araçla üretildi), `logs/kilavuz/tablo/delta-mh300_95.txt` (git status'ta görünmüyor)
Build/Test: `python logs/kilavuz/tablo.py ozet delta-mh300` → 0 hata, 11 şüpheli; `tablo.py yaz delta-mh300` → YAZILDI; `dotnet test --solution MyG.DriveAssistant.slnx` → 640/640 başarılı
Remaining: 00-22, 00-23, 01-45 kılavuzda yok; Röle çıkışı şekli yok; 4 şekilde "Toprak" klemens tablosunda olmadığı için şüpheli işaretli; 7 parametre şüphelisi (00-11, 00-20, 00-21, 01-12, 01-13, 02-07, 03-00) bu görevin dışında bırakıldı
