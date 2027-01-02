---
model: sonnet
max_turns: 25
---
# Motor frekansı dolu gelsin, sürücü ekranı düzeni (1/2)

Amaç: web ve mobilde motor sayfası eksiksiz varsayılanla açılsın, sürücü ekranı ve üst başlık düzgün hizalansın.

## Dosyalar (`src/` altında)
- MyG.DriveAssistant.Web/Program.cs satır 14-15: `{ MotorFrequency = "" }` ve yorumu
- MyG.DriveAssistant.Mobile/MauiProgram.cs satır 20-23: aynı atama
- MyG.DriveAssistant.Ui/wwwroot/app.css: `.top`, `.actions`, `.search`, `.fields`
- MyG.DriveAssistant.Ui/Pages/Home.razor satır 17-26 (arama + dosya aç) ve 52-66 (`card-more`)
- tests/web-smoke/smoke.mjs (repo kökünde): `İleri` sonrası motor alanları

## Yapılacak
- İki kabukta da `MotorFrequency = ""` ataması ve eski yorum kalkar; görünüm modelinin varsayılanı (50) kullanılır.
- `.top`: `align-items: center` (başlık yazısı yukarıda kalıyor).
- `.actions`: üstteki öğeye yapışıyor; `margin-top: 16px`. `.card-more .actions` için 0 kalsın.
- `.fields + .button` (Varsayılana dön) üst boşluğu 12px.
- Arama kutusu ile "Ayar dosyası aç" 600px ve üstünde tek satır (arama esner, düğme içeriği kadar); altında alt alta, arada 8px.
- Besleme sınıfı seçilmemişken "Devreye al" boş sayfaya götürüyor: seçilene kadar pasif görünsün, tıklanmasın ve altında "Önce besleme sınıfını seç" yazsın.
- smoke.mjs: motor alanları doldurulmadan önce `Frekans (Hz)` değerinin `50` olduğu denetlenir.

## Kabul
- Sürücü + besleme + tarif seçilince motor sayfasında hiçbir alana dokunmadan "İleri" etkindir.
- 360px genişlikte yatay taşma yok.
- Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo`
