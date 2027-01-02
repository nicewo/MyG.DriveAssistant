---
model: sonnet
max_turns: 25
---
# Sihirbaz sonuç ekranı düzeni (2/2)

Amaç: sonuç ekranında yapışık ve hizasız öğeleri düzeltmek; telefon ve PC'de düzgün dursun.

## Dosyalar (`src/MyG.DriveAssistant.Ui/` altında)
- Components/ResultStep.razor: işaretleme satır 9-140, `RegisterTable`
- Components/LinkPanel.razor satır 12: `class="card param link"`
- wwwroot/app.css: `.result`, `.progress`, `.registers`, `.wizard-nav`, `.link`

## Yapılacak
- Uyarı listesi (`Wizard.Advice`): "Başlamadan önce" başlıklı kart. Önce uyarılar (turuncu), ince çizgi, sonra bilgi notları (gri). Hiçbir metin silinmez, kısaltılmaz, katlanmaz.
- "Panelden giriş…" `summary`: yazı dikeyde ortalansın, altındaki boşluk kalksın; 44px dokunma yüksekliği kalsın.
- `.progress` bütün sayfada yapışık kalıyor: Parametreler bölümü `section` içine alınsın, yalnız orada yapışsın.
- `.registers`: `table-layout: fixed`, iki tabloda aynı sütunlar: %34 / %24 / %42; 600px altında %32 / %34 / %34. Adres tek satırda kalır, taşmaz.
- Rapor alanları: 1000px ve üstünde 4 sütun, 600-999px 2, altında 1.
- Rapor düğmeleri 600px altında: Paylaş tam satır, diğer ikisi altında yan yana.
- `.wizard-nav` içinde tek düğme varsa 600px ve üstünde en çok 240px, sola yaslı; telefonda tam genişlik.
- `.link` sınıfı çakışıyor: hem metin bağlantısı (ParameterCard, RegisterList) hem LinkPanel kartı. LinkPanel kartı `link-panel` olsun; dosya sonundaki `.link`, `.link h2`, `.link .button` kuralları `.link-panel`e taşınsın. `.link-port` gibi adlar kalır.

## Kabul
- `.row-pick`, `.drawing svg`, `.result` ve düğme adları değişmez (web-smoke kullanıyor).
- 360px genişlikte sayfa yatay taşmaz.
- Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo`


## Result (2027-01-02 18:58, sonnet)
Local build: dotnet ok

Sihirbaz sonuç ekranı düzenlemeleri bitti ve derleme temiz geçti; şimdi sonuç bloğunu yazıyorum.
STATUS: SUCCESS
Files changed: `src/MyG.DriveAssistant.Ui/Components/ResultStep.razor`, `src/MyG.DriveAssistant.Ui/Components/LinkPanel.razor`, `src/MyG.DriveAssistant.Ui/wwwroot/app.css`
Build/Test: `dotnet build MyG.DriveAssistant.slnx -v q -nologo` başarılı (0 uyarı, 0 hata); test ve web-smoke çalıştırılmadı
Remaining: Görünüm tarayıcıda denenmedi; 360px yatay taşma, adresin tek satırda kalması ve "Panelden giriş…" ortalaması telefonda ve PC'de gözle kontrol edilmeli.
