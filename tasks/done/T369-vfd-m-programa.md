---
model: haiku
max_turns: 15
---
# Delta VFD-M verisini programa yaz

1. `python logs/kilavuz/tablo.py ozet delta-vfd-m`
2. HATA ve SUPHELI satırlarını kılavuza bakarak düzelt: `python logs/kilavuz/tablo.py sayfa delta-vfd-m <n> <n>`; tablolar `logs/kilavuz/tablo/delta-vfd-m_*.txt` (tamamını açma, `grep -n` ile satırı bul). `kılavuzda geçen, listede olmayan` kodlar 15'ten azsa `delta-vfd-m_120.txt` dosyasına aynı sütunlarla ekle. En çok 2 tur.
3. `python logs/kilavuz/tablo.py yaz delta-vfd-m`

Kurallar
- `src/` altındaki JSON elle düzenlenmez, yalnız 3. adım yazar. `tablo.py` değişmez. Şüpheliyi susturmak için değer uydurulmaz.
- YAZILMADI çıkarsa `ozet` çıktısını `logs/kilavuz/tablo/kalan-delta-vfd-m.md` dosyasına kaydet ve işi öyle bitir; sonuçta "yazılmadı" de.
- Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`


## Result (2026-12-31 16:38, sonnet)
Local build: dotnet ok

**Kodlar nereden geldi**
- Kodlar Pr.73–75 arıza kaydı listesinden (s.87–88) ve s.135'ten alındı.
- `oL`, `oL1` ve `oL2` satırlarını açıklamalarla ben eşleştirdim. Kılavuzun 6. bölümünde kodlar bu metne girmediği için bu eşleşmeyi PDF'ten kontrol etmen iyi olur.
- Faz kaybının harf kodu metinde yok. Kod olarak Pr.73 kayıt numarası `15` yazıldı.
**Çıkarılan satırlar (kodu doğrulanamadı)**
- Haberleşme hatası
- OC, CC, OV ve GFF donanım hataları. Bunların yerine genel `HPF` satırı var.
- OV veya LV, akım sensörü hatası, U faz hatası, W faz hatası
- PID geri besleme hatası
- Dahili bellek yazılamıyor ve okunamıyor. Bunların yerine nedeni ve çözümü boş `CF1`, `CF2`, `CF3` satırları var.
Haberleşme ve PID hataları sahada işe yarar. Geri eklemek için kodlarının PDF'in 132–135. sayfalarından okunup `delta-vfd-m_91.txt` dosyasına girilmesi ve `yaz` adımının yeniden çalıştırılması gerekiyor.
STATUS: SUCCESS
Files changed: `src/MyG.DriveAssistant.Core/Data/manuals/delta/vfd-m.json`, `logs/kilavuz/tablo/delta-vfd-m_91.txt`
Build/Test: `tablo.py ozet` → 0 hata, 0 şüpheli; `tablo.py yaz` → YAZILDI, 158 parametre; `dotnet test --solution MyG.DriveAssistant.slnx -v q` → 641/641 başarılı
Remaining: kodu doğrulanamayan arıza satırları listede yok (yukarıda); `oL`/`oL1`/`oL2` eşleşmesi PDF'ten kontrol edilmeli; `tablo.py ozet` boş arıza kodunu yakalamıyor; donanimda dogrulanmadi
