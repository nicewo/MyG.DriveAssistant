---
model: haiku
max_turns: 12
---
# FC 51, FR-E700 ve CU240E-2 verisini programa yaz

Amaç: hazır ve denetlenmiş üç tabloyu programa yazmak. Tablolar tamam, kılavuz açma, tablo düzeltme.

## Yapılacak
1. Sırayla çalıştır:
   - `python logs/kilavuz/tablo.py yaz danfoss-fc51`
   - `python logs/kilavuz/tablo.py yaz mitsubishi-fr-e700`
   - `python logs/kilavuz/tablo.py yaz siemens-g120-cu240e2`
2. Beklenen: üçünde de YAZILDI (215, 267 ve 1156 parametre). "eksik" listesi hata değildir.
3. Testleri çalıştır. Kırılan test yalnız parametre sayısı veya seri listesi bekliyorsa beklenen değeri güncelle.

## Kurallar
- `src/` altındaki JSON elle düzenlenmez, tamamı açılmaz. `tablo.py` ve `logs/kilavuz/tablo/` değişmez.
- YAZILMADI çıkan seri olursa diğerlerini yine yaz, çıktıyı sonuca ekle ve STATUS: FAILED ver.
- Belge ve commit metninde yapay zekâ adı geçmez.

## Kabul
- Üç seri de yazıldı, testler geçiyor.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`


## Result (2027-01-01 14:02, sonnet)
Local build: dotnet ok

The three tables are written and all 641 tests pass. The one failing test wasn't a data inconsistency: it assumes the selected series has no manual data, which stopped being true for CU240E-2. I pointed it at `delta-ct2000`, as T286 and T593 did for the same failure.
I didn't rerun `tablo.py yaz`, since the previous attempt had already written all three files.
STATUS: SUCCESS
Files changed: `src/MyG.DriveAssistant.Core/Data/manuals/danfoss/fc51.json`, `src/MyG.DriveAssistant.Core/Data/manuals/mitsubishi/fr-e700.json` (new), `src/MyG.DriveAssistant.Core/Data/manuals/siemens/g120-cu240e2.json` (new), `tests/MyG.DriveAssistant.Core.Tests/ManualViewModelTests.cs`
Build/Test: `python logs/kilavuz/tablo.py yaz …` → YAZILDI for all three in the previous attempt (215, 267 and 1156 parameters); `dotnet test --solution MyG.DriveAssistant.slnx --verbosity quiet` → 641/641 passed
Remaining:
- `delta-ct2000` is now the only series without manual data. When it gets data, this test will need a made-up sample series instead.
- The items `tablo.py` listed as missing were not checked against the manuals: 5 parameters and register addresses for FC 51, and `p2031` plus 17 parameters for CU240E-2.
- The new screens were not checked in the running app.
