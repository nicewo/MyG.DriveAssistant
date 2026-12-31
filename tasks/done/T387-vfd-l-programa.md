---
model: haiku
max_turns: 15
---
# Delta VFD-L verisini programa yaz

1. `python logs/kilavuz/tablo.py ozet delta-vfd-l`
2. HATA ve SUPHELI satırlarını kılavuza bakarak düzelt: `python logs/kilavuz/tablo.py sayfa delta-vfd-l <n> <n>`; tablolar `logs/kilavuz/tablo/delta-vfd-l_*.txt` (tamamını açma, `grep -n` ile satırı bul). `kılavuzda geçen, listede olmayan` kodlar 15'ten azsa `delta-vfd-l_120.txt` dosyasına aynı sütunlarla ekle. En çok 2 tur.
3. `python logs/kilavuz/tablo.py yaz delta-vfd-l`

Kurallar
- `src/` altındaki JSON elle düzenlenmez, yalnız 3. adım yazar. `tablo.py` değişmez. Şüpheliyi susturmak için değer uydurulmaz.
- YAZILMADI çıkarsa `ozet` çıktısını `logs/kilavuz/tablo/kalan-delta-vfd-l.md` dosyasına kaydet ve işi öyle bitir; sonuçta "yazılmadı" de.
- Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`


## Result (2026-12-31 17:07, haiku)
Local build: dotnet ok

Delta VFD-L verisi `vfd-l.json` olarak yazıldı; `dotnet test` 641 testin tamamını geçti.
- **Ön durum:** Önceki denemeden kalan değişiklik yoktu (`git status` temizdi), işi baştan yaptım.
- **Özet:** 95 parametre, 0 HATA, 0 ŞÜPHELİ. Düzeltme gerekmedi.
- **Kılavuzda geçen, listede olmayan 8 kod (5-10, 5-13, 5-16, 5-27, 5-32, 5-35, 5-36, 5-40):** Parametre değil, kılavuz sayfa numaralarıdır. Sayfa 28, 31, 34, 45 alt bilgilerinde "5-10", "5-13", "5-16", "5-27" yazıyor; 50, 53, 54, 58. sayfalarda da aynı kalıp (sayfa − 18 = numara) görülüyor. Bu yüzden `delta-vfd-l_120.txt` eklenmedi, değer uydurulmadı. Asıl sorun `tablo.py`'nin sayfa alt bilgisini parametre kodu sanmasıdır. Kural gereği `tablo.py` değiştirilmedi; bu düzeltme ayrıca yapılmalı.
- **Yazma:** `yaz` "YAZILDI" verdi. `ozet` çıktısını `kalan-delta-vfd-l.md` dosyasına kaydetmeye gerek kalmadı, çünkü yazılmadı durumu yok.
- **Commit:** Yapılmadı.
Files changed: `src/MyG.DriveAssistant.Core/Data/manuals/delta/vfd-l.json` (yeni, izlenmeyen dosya)
Build/Test: `python logs/kilavuz/tablo.py ozet delta-vfd-l`, `ara`/`sayfa` kontrolleri, `python logs/kilavuz/tablo.py yaz delta-vfd-l` (YAZILDI), `dotnet test --solution MyG.DriveAssistant.slnx --verbosity quiet` → 641 başarılı, 0 başarısız.
Remaining: `tablo.py` sayfa alt bilgisindeki "5-xx" numaralarını parametre kodu sayıyor; bu 8 sahte "eksik" kaydı üretiyor. Düzeltme `tablo.py` tarafında yapılmalı.
STATUS: SUCCESS
Files changed: src/MyG.DriveAssistant.Core/Data/manuals/delta/vfd-l.json
Build/Test: `python logs/kilavuz/tablo.py ozet delta-vfd-l` (0 hata, 0 şüpheli); `python logs/kilavuz/tablo.py yaz delta-vfd-l` (YAZILDI, 95 parametre); `dotnet test --solution MyG.DriveAssistant.slnx --verbosity quiet` (641 başarılı, 0 başarısız)
Remaining: tablo.py sayfa alt bilgisindeki "5-xx" numaralarını parametre kodu sayıyor; bu 8 sahte "eksik" kaydı üretiyor. Düzeltme tablo.py tarafında yapılmalı.
