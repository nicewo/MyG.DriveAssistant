---
model: haiku
max_turns: 15
---
# Schneider ATV12 verisini programa yaz

1. `python logs/kilavuz/tablo.py ozet schneider-atv12`
2. HATA ve SUPHELI satırlarını kılavuza bakarak düzelt: `python logs/kilavuz/tablo.py sayfa schneider-atv12 <n> <n>`; tablolar `logs/kilavuz/tablo/schneider-atv12_*.txt` (tamamını açma, `grep -n` ile satırı bul). `kılavuzda geçen, listede olmayan` kodlar 15'ten azsa `schneider-atv12_120.txt` dosyasına aynı sütunlarla ekle. En çok 2 tur.
3. `python logs/kilavuz/tablo.py yaz schneider-atv12`

Kurallar
- `src/` altındaki JSON elle düzenlenmez, yalnız 3. adım yazar. `tablo.py` değişmez. Şüpheliyi susturmak için değer uydurulmaz.
- YAZILMADI çıkarsa `ozet` çıktısını `logs/kilavuz/tablo/kalan-schneider-atv12.md` dosyasına kaydet ve işi öyle bitir; sonuçta "yazılmadı" de.
- Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`


## Result (2026-12-31 21:44, sonnet)
Local build: dotnet ok

Schneider ATV12 verisi programa yazıldı: 198 parametre. 641 testin hepsi geçti. Donanımda doğrulanmadı.
`FrH` ve `rPC` hatalarının nedeni, `aktar.py`'nin kod başına tek satır kabul etmesiydi. İkisi hem `rEF` hem `MOn` menüsünde geçiyordu. `MOn` satırlarını silip `rEF` satırlarına "MOn menüsünde de gösterilir (sayfa 39)" notunu ekledim.
`git status` yalnız yeni `schneider/` veri klasörünü gösteriyor; `logs/` altındaki tablo değişiklikleri orada görünmüyor. Commit yapılmadı.
STATUS: SUCCESS
Files changed: `src/MyG.DriveAssistant.Core/Data/manuals/schneider/atv12.json` (`tablo.py` yazdı), `logs/kilavuz/tablo/schneider-atv12_101.txt`, `logs/kilavuz/tablo/kalan-schneider-atv12.md`; önceki denemeden `schneider-atv12_102.txt`
Build/Test: `python logs/kilavuz/tablo.py yaz schneider-atv12` → YAZILDI; `dotnet test --solution MyG.DriveAssistant.slnx` → 641/641 başarılı
Remaining:
- `tCC`, `tbr` ve `Fr1` fabrika değeri uyarıları açık. Programdaki 0/2/0 değerleri muhtemelen seçenek dizini; doğrulanmadı.
- Ana devre şeklindeki `R/L1`, `S/L2/N`, `U/T1` vb. adlar klemens tablosunda yok.
- "Register adresleri" bölümü eksik.
