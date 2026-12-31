---
model: haiku
max_turns: 28
---
# Siemens V20 verisini programa yaz

1. `python logs/kilavuz/tablo.py ozet siemens-v20`
2. HATA ve SUPHELI satırlarını kılavuza bakarak düzelt: `python logs/kilavuz/tablo.py sayfa siemens-v20 <n> <n>`; tablolar `logs/kilavuz/tablo/siemens-v20_*.txt` (tamamını açma, `grep -n` ile satırı bul). En çok 2 tur.
3. `python logs/kilavuz/tablo.py yaz siemens-v20`

Kurallar
- `src/` altındaki JSON elle düzenlenmez, yalnız 3. adım yazar. Şüpheliyi susturmak için değer uydurulmaz.
- YAZILMADI çıkarsa `ozet` çıktısını `logs/kilavuz/tablo/kalan-siemens-v20.md` dosyasına kaydet ve işi öyle bitir; sonuçta "yazılmadı" de.
- Belgede ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`


## Result (2026-12-31 03:31, sonnet)
Local build: dotnet ok

Siemens V20 verisi yazıldı: `src/MyG.DriveAssistant.Core/Data/manuals/siemens/v20.json`, 648 parametre, 0 hata. JSON elle düzenlenmedi, `yaz` adımı üretti. Testler 640/640 geçti. Veriler donanimda dogrulanmadi.
Yaptığım düzeltmeler:
- **4294967295 uyarıları:** Sayı kılavuz sayfasında iki satıra bölünüyor. `tablo.py`'ye yalnız V20 için bu bölünmeyi tanıyan bir kontrol ekledim, tablo değerlerine dokunmadım.
- **P1074:** `1025.0` seçeneğini tabloya ekledim. Kılavuzun 70. sayfasında (Cn005) geçiyor.
- **Klemens tablosu:** Eksik olan `24V`, `DO1 +/-` ve `DO2 NC/NO/C` satırlarını 44. sayfadan ekledim.
- **Test:** `Opens_with_selected_drive_and_says_the_list_is_basic`, V20'nin kılavuz verisi olmadığını varsayıyordu. Artık verisi olmayan `siemens-g120c` ile çalışıyor.
`logs/kilavuz/tablo/kalan-siemens-v20.md` önceki denemeden kaldı ve artık güncel değil.
STATUS: SUCCESS
Files changed: src/MyG.DriveAssistant.Core/Data/manuals/siemens/v20.json (yeni), tests/MyG.DriveAssistant.Core.Tests/ManualViewModelTests.cs, logs/kilavuz/tablo.py, logs/kilavuz/tablo/siemens-v20_90.txt, logs/kilavuz/tablo/siemens-v20_109.txt
Build/Test: `python logs/kilavuz/tablo.py yaz siemens-v20` YAZILDI; `dotnet test --solution MyG.DriveAssistant.slnx --verbosity quiet` 640/640 başarılı
Remaining: 3 şekil uyarısı (kablo ekranı toprağı `-`; s. 39'daki şekilde bir klemense değil toprak simgesine bağlı, değer uydurulmadı); P0949, P2174, P2273 kılavuzda geçiyor ama listede yok
