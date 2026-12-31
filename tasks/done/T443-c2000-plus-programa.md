---
model: haiku
max_turns: 15
---
# Delta C2000 Plus verisini programa yaz

1. `python logs/kilavuz/tablo.py ozet delta-c2000-plus`
2. HATA ve SUPHELI satırlarını kılavuza bakarak düzelt: `python logs/kilavuz/tablo.py sayfa delta-c2000-plus <n> <n>`; tablolar `logs/kilavuz/tablo/delta-c2000-plus_*.txt` (tamamını açma, `grep -n` ile satırı bul). `kılavuzda geçen, listede olmayan` kodlar 15'ten azsa `delta-c2000-plus_120.txt` dosyasına aynı sütunlarla ekle. En çok 2 tur.
3. `python logs/kilavuz/tablo.py yaz delta-c2000-plus`

Kurallar
- `src/` altındaki JSON elle düzenlenmez, yalnız 3. adım yazar. `tablo.py` değişmez. Şüpheliyi susturmak için değer uydurulmaz.
- YAZILMADI çıkarsa `ozet` çıktısını `logs/kilavuz/tablo/kalan-delta-c2000-plus.md` dosyasına kaydet ve işi öyle bitir; sonuçta "yazılmadı" de.
- Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`


## Result (2026-12-31 20:34, opus)
Local build: dotnet ok

C2000 Plus verisi yazıldı: 700 parametre, 0 hata, eksik bölüm yok. İki şüpheli satır kaldı, sınırın altında olduğu için yazmayı engellemedi. İkisinin tablosu da kılavuzla uyuşuyor, bu yüzden değer değiştirmedim:
- **00-04:** 70 değeri 401. sayfada var. Araç yalnız 399. sayfaya baktığı için şüpheli saydı.
- **09-04:** Kılavuzda (s. 439) yalnız 1-17 seçenekleri var. Program profili bunların dışında bir seçenek kullanıyor. Hangisi olduğunu göremedim, profil dosyasında ayrıca bakılmalı.
STATUS: SUCCESS
Files changed: `src/MyG.DriveAssistant.Core/Data/manuals/delta/c2000-plus.json` (`tablo.py yaz` ile)
Build/Test: `dotnet test --solution MyG.DriveAssistant.slnx -v q`: 641/641 başarılı
Remaining: 09-04 için program profilindeki seçenek kılavuzla uyuşmuyor. 09-04 kaydında "sayfa 439'den doğrula" notu duruyor. Veriler donanimda dogrulanmadi.
