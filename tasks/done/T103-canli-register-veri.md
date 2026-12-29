---
model: sonnet
max_turns: 26
---
# Anlık akım, frekans, devir register'ları: veri (1/3)

Amaç: her sürücünün PLC register listesine anlık çıkış frekansı, akım ve devir okuma adreslerini eklemek.

## Dosyalar
- `src/MyG.DriveAssistant.Core/Drives/DriveProfile.cs`: `DriveRegister` (satır ~183)
- `src/MyG.DriveAssistant.Core/Drives/DriveDataValidator.cs`: satır ~49, register döngüsü
- `src/MyG.DriveAssistant.Core/Data/profiles/*/*.json`: yalnız `registers` dizisi
- `tasks/ref/canli-register.json`: hazır veri (kılavuzlardan çıkarıldı)
- `tests/MyG.DriveAssistant.Core.Tests/DriveCatalogTests.cs`

## Yapılacak
- `RegisterKind` enum: `OutputFrequency`, `OutputCurrent`, `MotorSpeed`. `DriveRegister`'a isteğe bağlı `RegisterKind? Kind`. JSON adı diğer enum'larla aynı biçimde.
- Veriyi tek seferlik betikle uygula (betik `logs/` altında, commitlenmez): `ekle` listesindeki satırlar `registers` sonuna; `turVer` listesindeki var olan satırlara yalnız `kind`. Dosyaların kalan biçimi (girinti, satır sonu) değişmez, `git diff --stat` küçük kalmalı.
- Adres, ölçek ve açıklamayı değiştirme, listede olmayan adres uydurma. "Kılavuzdan doğrula." yazıları kalır.
- Validator: aynı `Kind` bir sürücüde en çok bir kez; `Kind` olan satırda `RunCommand` olamaz.

## Kabul
- Test: her profilde `OutputFrequency` ve `OutputCurrent` var; MS300'de 0x2103, 0x2104, 0x210C; V20'de 0x0155, 0x0158, 0x0154.

## Ortak kurallar
- Program register'lara yazmaz, start komutu vermez; bu ilke değişmez.
- `obj`, `bin` ve `Data` dosyalarının tamamı açılmaz; `grep -n` kullan.
- Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo` ve `dotnet test --solution MyG.DriveAssistant.slnx --no-build`


## Result (2026-12-30 00:28, sonnet)
Local build: dotnet ok

Her sürücünün register listesine anlık çıkış frekansı, akım ve devir okuma adresleri eklendi. Derleme ve testler geçti. Adresler donanımda dogrulanmadi.
STATUS: SUCCESS
Files changed: `DriveProfile.cs`, `DriveDataValidator.cs`, `DriveCatalogTests.cs`, `Data/profiles/*/*.json` (64 satır eklendi, 37 satıra `kind` kondu); `logs/apply_kind.py` (tek seferlik betik, commitlenmez)
Build/Test: `dotnet build MyG.DriveAssistant.slnx -v q -nologo`: 0 hata, 0 uyarı. `dotnet test --solution MyG.DriveAssistant.slnx --no-build`: 633/633 başarılı.
Remaining: none
