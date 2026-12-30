---
model: sonnet
max_turns: 24
---
# Delta C200 bağlantı şekilleri

Amaç: şekil tablosunu `logs/kilavuz/tablo/delta-c200_95.txt` dosyasına yazmak.

1. Yer bul: `python logs/kilavuz/tablo.py ara delta-c200 wiring` (ya da `terminal`, `sink`, `RS-485`).
2. Şekli gör: `python logs/kilavuz/tablo.py resim delta-c200 <sayfa>` PNG yolunu verir; Read ile aç. 8-75 arası sayfaların resmi hazır; en çok 6 sayfa.
3. Klemens adları: `python -c "import json;print([t['name'] for t in json.load(open('src/MyG.DriveAssistant.Core/Data/manuals/delta/c200.json',encoding='utf-8'))['terminals']])"`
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

4. Listede olmayan 02-37 ve 04-69: `tablo.py ara delta-c200 <kod>` ile bak. Kılavuzda gerçekten varsa aynı grubun `delta-c200_*.txt` dosyasına (`grep -n`) aynı sütunlarla ekle; yoksa sonuçta yaz.
Son: `python logs/kilavuz/tablo.py ozet delta-c200`, HATA kalmayınca `python logs/kilavuz/tablo.py yaz delta-c200`. YAZILMADI çıkarsa nedenini sonuçta yaz.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`


## Result (2026-12-30 21:07, sonnet)
Local build: dotnet ok

Şekil tablosu `logs/kilavuz/tablo/delta-c200_95.txt` dosyasına yazıldı. Testler geçti (640/640).
- **Yazılan şekiller:** Ana devre, Dijital girişler NPN ve PNP, Analog giriş, Analog çıkış, Röle çıkışı, RS-485 ve Fren direnci.
- **STO yok:** Kılavuz metninde "Safe Torque" aramasından sonuç çıkmadı, bu yüzden Emniyet şekli ve köprü notu yazılmadı.
- **Röle çıkışı:** Kılavuzdaki tek örnek RB1/RC1 ile kurulan arıza koruma devresi olduğu için o yazıldı.
- **04-69:** `delta-c200_105.txt` dosyasına, 04-50~04-69 PLC tampon belleği aralığının son satırı olarak eklendi.
- **02-37:** Eklenmedi. Parametre tablosu 02-36~02-46 aralığını "Reserved" gösteriyor. 02-37 yalnız 150-151. sayfalardaki açıklama metninde çıkış klemensi parametresi olarak anılıyor.
- **JSON:** `tablo.py yaz` komutu `c200.json` dosyasını yeniden üretti (534 parametre). Elle düzenleme yapılmadı.
Bağlantılar `donanimda dogrulanmadi`.
STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/delta-c200_95.txt (yeni), logs/kilavuz/tablo/delta-c200_105.txt, src/MyG.DriveAssistant.Core/Data/manuals/delta/c200.json
Build/Test: `python -X utf8 logs/kilavuz/tablo.py yaz delta-c200` → YAZILDI (0 hata, 1 şüpheli); `dotnet test --solution MyG.DriveAssistant.slnx -v q` → 640/640 başarılı
Remaining: 02-37 listede yok (kılavuz tablosunda ayrılmış aralıkta); 00-21 şüpheli uyarısı duruyor ("programda kullanılan bir seçenek tabloda yok")
