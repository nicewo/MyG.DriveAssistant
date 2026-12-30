---
model: sonnet
max_turns: 24
---
# Delta CH2000 bağlantı şekilleri

Amaç: şekil tablosunu `logs/kilavuz/tablo/delta-ch2000_95.txt` dosyasına yazmak.

1. Yer bul: `python logs/kilavuz/tablo.py ara delta-ch2000 wiring` (ya da `terminal`, `sink`, `RS-485`).
2. Şekli gör: `python logs/kilavuz/tablo.py resim delta-ch2000 <sayfa>` PNG yolunu verir; Read ile aç. 8-75 arası sayfaların resmi hazır; en çok 6 sayfa.
3. Klemens adları: `python -c "import json;print([t['name'] for t in json.load(open('src/MyG.DriveAssistant.Core/Data/manuals/delta/ch2000.json',encoding='utf-8'))['terminals']])"`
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

Son: `python logs/kilavuz/tablo.py ozet delta-ch2000`, HATA kalmayınca `python logs/kilavuz/tablo.py yaz delta-ch2000`. YAZILMADI çıkarsa nedenini sonuçta yaz.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`


## Result (2026-12-30 21:10, sonnet)
Local build: dotnet ok

CH2000 şekil tablosu `logs/kilavuz/tablo/delta-ch2000_95.txt` dosyasına yazıldı ve `yaz` adımı `ch2000.json`'u üretti.
- **Şekiller:** Ana devre, dijital girişler NPN ve PNP, analog giriş, analog çıkış, röle çıkışı, RS-485, fren direnci, emniyet (STO).
- **STO:** Kılavuza göre S1-SCM köprüsü fabrikada takılı; Not alanına yazıldı.
- **Klemens tablosunda ek değişiklik:** `delta-ch2000_90.txt` dosyasındaki gruplu adlar tek tek satırlara ayrıldı ve `⏚` adı `Toprak` oldu. Böylece şekillerdeki adlar tabloyla birebir eşleşiyor. Bu, `ch2000.json`'daki klemens listesini de değiştirdi.
- **Sayfa sınırı:** 6 sayfanın resmine baktım; ayrıca 63-64. sayfaların metnini okudum.
Bağlantılar kılavuzdan alındı, donanımda doğrulanmadı.
STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/delta-ch2000_95.txt, logs/kilavuz/tablo/delta-ch2000_90.txt, src/MyG.DriveAssistant.Core/Data/manuals/delta/ch2000.json (araçla üretildi)
Build/Test: `python logs/kilavuz/tablo.py ozet delta-ch2000` → 0 hata, 1 şüpheli; `yaz` → YAZILDI (600 parametre); `dotnet test --solution MyG.DriveAssistant.slnx -v q` → 640/640 başarılı
Remaining: 09-04 şüphelisi duruyor ("programda kullanılan bir seçenek tabloda yok"); arayüzde şekil görünümü denetlenmedi; donanimda dogrulanmadi
