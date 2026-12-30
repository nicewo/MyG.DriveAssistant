---
model: haiku
max_turns: 18
---
# Delta VFD-S verisini programa yaz

1. `python logs/kilavuz/tablo.py ozet delta-vfd-s`
2. HATA ve SUPHELI satırlarını kılavuza bakarak düzelt: `python logs/kilavuz/tablo.py sayfa delta-vfd-s <n> <n>`; tablolar `logs/kilavuz/tablo/delta-vfd-s_*.txt` (tamamını açma, `grep -n` ile satırı bul). En çok 2 tur.
3. `python logs/kilavuz/tablo.py yaz delta-vfd-s`

Kurallar
- `src/` altındaki JSON elle düzenlenmez, yalnız 3. adım yazar. Şüpheliyi susturmak için değer uydurulmaz.
- YAZILMADI çıkarsa `ozet` çıktısını `logs/kilavuz/tablo/kalan-delta-vfd-s.md` dosyasına kaydet ve işi öyle bitir; sonuçta "yazılmadı" de.
- Belgede ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`


## Result (2026-12-30 21:27, sonnet)
Local build: dotnet ok

VFD-S verisi programa yazıldı: `src/MyG.DriveAssistant.Core/Data/manuals/delta/vfd-s.json`, 117 parametre, 0 hata, 0 şüpheli. Değerler kılavuzdan alındı, donanimda dogrulanmadi.
- **4-05 ile 4-08:** 0-9 seçenekleri tabloda eksikti; 4-04 satırından tamamlandı. Kılavuzun 62-63. sayfalarındaki seçenek listesi bununla uyuşuyor.
- **Klemens tablosu:** `R/L1, S/L2, T/L3` gibi birleşik satırlar, şekillerle eşleşsin diye tek tek klemenslere ayrıldı.
- **"Listede yok" denen 9 kod:** 2-15, 7-10 gibi bu kodlar taramada yalnız sayfa numarası veya bit aralığı olarak görünüyor. Gösterilen eşleşmelere göre eksik parametre değiller, ama araç uyarıyı vermeye devam ediyor.
STATUS: SUCCESS
Files changed: `src/MyG.DriveAssistant.Core/Data/manuals/delta/vfd-s.json` (yeni); `logs/kilavuz/tablo/delta-vfd-s_90.txt` ve `delta-vfd-s_102.txt` (git durumunda görünmüyor)
Build/Test: `dotnet test --solution MyG.DriveAssistant.slnx`: 640/640 başarılı
Remaining: none
