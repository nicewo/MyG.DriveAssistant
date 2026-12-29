---
model: sonnet
max_turns: 28
---
# Web kılavuz: parametreler (4/10)

Amaç: seçili serinin tüm parametrelerini telefonda kılavuz gibi okumak.

## Dosyalar
- `src/MyG.DriveAssistant.Ui/Pages/Manual.razor` (`kilavuz`), `src/MyG.DriveAssistant.Ui/Components/ParameterCard.razor`, `src/MyG.DriveAssistant.Ui/wwwroot/app.css`
- `src/MyG.DriveAssistant/ViewModels/ManualViewModel.cs`: yalnız bak (satır 28-80, 163-300)

## Yapılacak
- Yeni mantık yazma, `ManualViewModel` kullan: `OpenCommand`, `Pages`, `SelectCommand`, `Query`, `Groups`, `Parameters.Rows` (`ManualGroupRow`, `ManualParameterRow`), `StatusText`, `SourceText`. `PropertyChanged` ile yenile, `Dispose`'da aboneliği bırak.
- Üstte yapışkan arama; altında dört sekme (`Pages`). Bu görevde yalnız Parametreler dolu.
- Gruplar kapalı gelir, dokununca açılır. Aramada eşleşenler düz liste: ilk 100 + "Daha fazla göster". Arama 200 ms gecikmeli.
- Kart: kod, ad, `Facts`, `RunChange` (`NeedsStop` turuncu), seçenekler, açıklama, notlar, modeller, sayfa. `IsLink` olan bilgi ilgili kayda götürür.
- `StatusText` her zaman görünür: verisi eksik seride kullanıcı listenin tam olmadığını bilmeli.
- Sürücü seçili değilse ana sayfaya yönlendir.

## Ortak kurallar
- Masaüstü davranışı değişmez. Güvenlik: web sürücüye bağlanmaz, start komutu yok, STO'ya dokunulmaz.
- `Data/**/*.json`, `obj`, `bin` açılmaz; gerekirse `grep -n`.
- Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo`


## Result (2026-12-29 23:48, sonnet)
Local build: dotnet ok

Web kılavuzun parametre sayfası (`/kilavuz`) eklendi ve çözüm hatasız derlendi. Tarayıcıda denemedim; telefonda arama, yapışkan çubuk, grup açma ve Modbus bağlantısını kontrol etmen gerekiyor.
STATUS: SUCCESS
Files changed: `src/MyG.DriveAssistant.Ui/Pages/Manual.razor` (yeni), `src/MyG.DriveAssistant.Ui/Components/ParameterCard.razor` (yeni), `src/MyG.DriveAssistant.Ui/_Imports.razor`, `src/MyG.DriveAssistant.Ui/wwwroot/app.css`
Build/Test: `dotnet build MyG.DriveAssistant.slnx -v q -nologo` → başarılı, 0 uyarı, 0 hata; test çalıştırılmadı
Remaining: Arayüz tarayıcıda doğrulanmadı. Diğer üç sekme henüz boş; Modbus bağlantısı register sekmesinde yalnız hedef adres kartını ve "Parametreye dön" düğmesini gösteriyor.
