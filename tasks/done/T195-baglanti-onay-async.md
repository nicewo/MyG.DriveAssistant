---
model: sonnet
max_turns: 20
---
# Bağlantı arayüzü: beklemeli onay ve dosya seçme (1/7)

Amaç: Android'de pencere eşzamanlı açılamaz; `IDriveLinkHost` onay ve yedek seçmeyi beklemeli (async) yapsın. Masaüstü davranışı değişmez.

## Dosyalar
- `src/MyG.DriveAssistant/ViewModels/DriveLinkViewModel.cs`: `IDriveLinkHost` (satır 16-28); çağrılar satır 227 (`OpenBackup`), 254 ve 310 (`Confirm`)
- `src/MyG.DriveAssistant/Services/DriveLinkHost.cs`: gerçek sınıf
- `tests/MyG.DriveAssistant.Core.Tests/DriveLinkTests.cs`: sahte `Host` (satır 259-268)

## Yapılacak
- `bool Confirm(string, string)` → `Task<bool> ConfirmAsync(string, string)`; `string? OpenBackup()` → `Task<string?> OpenBackupAsync()`. Üç çağrı `await` edilir.
- Masaüstünde aynı `MessageBox` / `OpenFileDialog`, sonuç `Task.FromResult`. `AutoConfirm` korunur.
- `RestoreAsync` dosya seçilirken bağlantı koparsa yazmaya geçmesin: seçimden sonra `CanRestore()` yeniden denetlenir. `WriteStepsAsync` ve `ChangeLineAsync` onaydan sonra bağlantı kopmuş ya da iptal edilmişse yazmaz.
- Teste ekle: onay beklerken bağlantı kesilirse hiçbir register yazılmaz.

## Kabul
- Bütün testler geçer; onaysız yazma yolu yok.

## Ortak kurallar
- `Data/**/*.json`, `obj`, `bin` açılmaz; gerekirse `grep -n`. Güvenlik: start komutu hiçbir yerde yazılmaz, STO parametresine dokunulmaz.
- Belge ve commit metninde yapay zekâ adı geçmez. Donanım gerektiren sonuç "donanımda doğrulanmadı" diye yazılır.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`


## Result (2026-12-30 20:50, sonnet)
Local build: dotnet ok

`IDriveLinkHost` onayı ve yedek seçimi artık beklemeli: `ConfirmAsync` ve `OpenBackupAsync`. Masaüstünde pencereler ve `AutoConfirm` aynı kaldı. Onay beklerken bağlantı koparsa ya da işlem iptal edilirse yazılmıyor. Yedek seçilirken koparsa onay da sorulmuyor. Bu durumlar için bir test ekledim. Gerçek sürücüyle donanımda doğrulanmadı.
STATUS: SUCCESS
Files changed: `src/MyG.DriveAssistant/ViewModels/DriveLinkViewModel.cs`, `src/MyG.DriveAssistant/Services/DriveLinkHost.cs`, `tests/MyG.DriveAssistant.Core.Tests/DriveLinkTests.cs`
Build/Test: `dotnet test --solution MyG.DriveAssistant.slnx`: 640/640 başarılı
Remaining: none
