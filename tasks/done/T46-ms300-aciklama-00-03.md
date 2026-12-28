model: sonnet
max_turns: 60

# MS300 kılavuz verisi: ayrıntılı açıklamalar, grup 00–03

`logs/kilavuz/parca/ms300-<grup>.json` dosyalarında parametreler tam ama açıklamaların çoğu boş, çünkü özet tablosundan girildi. Kullanıcı kılavuz okur gibi okumak istiyor.
- Grup 00–03 içindeki her parametreye `description` yaz: ne işe yaradığı, ne zaman değiştirildiği, hangi parametreyle birlikte çalıştığı (1-3 cümle). Kaynak ayrıntılı anlatım bölümü, yaklaşık sayfa 188-365; `python logs/kilavuz/kapsam.py sayfa ms300 <ilk> <son>` (en çok 5 sayfa birden) ile oku.
- Oradaki formül, sınır, uyarı ve örnek değerler `notes`'a girer. Var olan doğru değer, seçenek ve notlar silinmez; ayrıntılı bölüm özet tablosuyla çelişiyorsa `notes`'a yazılır.
- Ayrıntılı bölümde anlatılmayan parametrede addan çıkan tek cümle yeter. JSON'u elle baştan yazma: grup başına küçük bir python betiği (`logs/kilavuz/` altında) ile alanları ekle.
- Sonunda `python logs/kilavuz/kapsam.py denetle ms300 00 03` eksik 0 olmalı, sonra `python logs/kilavuz/kapsam.py birlestir ms300`.

## Ortak kurallar
- Yalnız kılavuzda görülen yazılır. Okunamayan ya da belirsiz değer UYDURULMAZ: `notes`'a "Kılavuzdan okunamadı, sayfa N" yazılır.
- Açıklamalar kendi Türkçe cümlelerimizle kısa ve teknik yazılır; kılavuz cümleleri çevrilip kopyalanmaz. Kod, sayı, birim, klemens ve panel yazıları aynen kalır.
- `logs/` git'e girmez; kılavuz metnini `logs/` dışına kopyalama. `src/**/*.cs` ve profil dosyaları değişmez.
- `page` PDF sayfa numarasıdır (`sayfa` komutunun yazdığı numara).
- Hiçbir belgede veya commit metninde Claude/Anthropic adı geçmez.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo` ve `dotnet test --solution MyG.DriveAssistant.slnx --no-build`


## Result (2026-12-28 18:11, sonnet)
Local build: dotnet ok

STATUS: SUCCESS
Files changed: `src/MyG.DriveAssistant.Core/Data/manuals/delta/ms300.json` (`birlestir` ile üretildi; grup 00–03'teki 186 parametrenin tamamında `description`, ayrıca yeni `notes`; var olan not silinmedi). Git'e girmeyen dosyalar: `logs/kilavuz/parca/ms300-00..03.json`, `logs/kilavuz/acikla00.py`–`acikla03.py`, `logs/kilavuz/fark00.py`
Build/Test: `kapsam.py denetle ms300 00 03`: eksik 0. `kapsam.py birlestir ms300`: "tam". `fark00.py`: sorun yok. `dotnet build MyG.DriveAssistant.slnx -v q -nologo`: 0 uyarı, 0 hata. `dotnet test --solution MyG.DriveAssistant.slnx --no-build`: 619/619 başarılı
Remaining: Kılavuzdaki çelişkiler ve okunamayan bit yerleşimleri (02-51, 02-53) `notes`'a yazıldı; donanımda doğrulanmadı. `page` alanları değiştirilmedi, hâlâ özet tablo sayfalarını gösteriyor. `birlestir` 13-02~13-49 için "tabloda bulunamadı" uyarısı veriyor; bu grup bu görevin dışında ve dokunulmadı.
