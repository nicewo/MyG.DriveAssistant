---
model: haiku
max_turns: 12
---
# LS S100 ve M100 adres düzeltmelerini programa yaz

Amaç: tablolarda düzeltilmiş adresleri programa aktarmak ve çakışma testini genişletmek.

## Dosyalar
- tests/MyG.DriveAssistant.Core.Tests/DriveCatalogTests.cs: `Manual_addresses_match_and_are_unique_in_ac310_and_g100`

## Yapılacak
1. `python logs/kilavuz/tablo.py yaz ls-s100` ve aynı komut `ls-m100` için. İkisi de `YAZILDI` demeli; değilse dur, çıktıyı yaz.
2. Testteki "hiçbir adres iki parametrede birden yok" denetimine ls/s100.json ve ls/m100.json dosyalarını da ekle (adresi olmayan parametre atlanır). Ayrıca: s100 OU-05 = 0x1605; s100 Cn-12, Cn-13, Cn-15, Cn-16 adresi boş; m100 registers içinde 0x0006 erişimi "rw". Testin adını `Manual_addresses_match_and_are_unique` yap.

## Kurallar
- manuals altındaki JSON elle düzenlenmez, tablo.py ve tablolar değişmez. Test tutmazsa beklenen değeri değiştirme, dur ve yaz.
- Belgede ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`


## Result (2026-12-31 09:41, haiku)
Local build: dotnet ok

Test adı ve kapsamı güncellendi; `dotnet test` 641/641 geçti.
- `tablo.py yaz ls-s100`: YAZILDI, 651 parametre. Eksik: `Register adresleri`.
- `tablo.py yaz ls-m100`: YAZILDI, 246 parametre. Eksik: `Parametre OU-31`.
Test değişiklikleri (`Manual_addresses_match_and_are_unique`):
- `ls-s100` ve `ls-m100` manuelleri yüklenir.
- S100 OU-05 = `0x1605` denetlenir.
- S100 Cn-12, Cn-13, Cn-15, Cn-16 adresinin `null` olduğu denetlenir.
- M100 registers içinde `0x0006`, `Rw` erişimli olarak denetlenir.
- Çakışma döngüsüne s100 ve m100 eklendi.
- Beklenen değerlere dokunulmadı; manuel JSON ve tablo.py değişmedi.
STATUS: SUCCESS
Files changed: tests/MyG.DriveAssistant.Core.Tests/DriveCatalogTests.cs
Build/Test: `python logs/kilavuz/tablo.py yaz ls-s100` ve `yaz ls-m100` → YAZILDI (yukarıdaki eksik listeleri ile); `dotnet test --solution MyG.DriveAssistant.slnx` → 641 başarılı, 0 başarısız
Remaining: S100 "Register adresleri" ve M100 "Parametre OU-31" tablo.py'de eksik olarak raporlandı; bunlar bu görevde ele alınmadı. Donanımda dogrulanmadı: Cn-12/13/15/16 adresleri kılavuz çelişkisi nedeniyle boş bırakılmış, sürücüden doğrulanmamış.
