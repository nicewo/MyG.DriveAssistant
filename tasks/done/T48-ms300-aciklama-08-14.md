model: sonnet
max_turns: 60

# MS300 kılavuz verisi: ayrıntılı açıklamalar, grup 08–14

`logs/kilavuz/parca/ms300-<grup>.json` dosyalarında parametreler tam ama açıklamaların çoğu boş, çünkü özet tablosundan girildi. Kullanıcı kılavuz okur gibi okumak istiyor.
- Grup 08–14 içindeki her parametreye `description` yaz: ne işe yaradığı, ne zaman değiştirildiği, hangi parametreyle birlikte çalıştığı (1-3 cümle). Kaynak ayrıntılı anlatım bölümü, yaklaşık sayfa 188-365; `python logs/kilavuz/kapsam.py sayfa ms300 <ilk> <son>` (en çok 5 sayfa birden) ile oku.
- Oradaki formül, sınır, uyarı ve örnek değerler `notes`'a girer. Var olan doğru değer, seçenek ve notlar silinmez; ayrıntılı bölüm özet tablosuyla çelişiyorsa `notes`'a yazılır.
- Ayrıntılı bölümde anlatılmayan parametrede addan çıkan tek cümle yeter. JSON'u elle baştan yazma: grup başına küçük bir python betiği (`logs/kilavuz/` altında) ile alanları ekle.
- Sonunda `python logs/kilavuz/kapsam.py denetle ms300 08 14` eksik 0 olmalı, sonra `python logs/kilavuz/kapsam.py birlestir ms300`.

## Ortak kurallar
- Yalnız kılavuzda görülen yazılır. Okunamayan ya da belirsiz değer UYDURULMAZ: `notes`'a "Kılavuzdan okunamadı, sayfa N" yazılır.
- Açıklamalar kendi Türkçe cümlelerimizle kısa ve teknik yazılır; kılavuz cümleleri çevrilip kopyalanmaz. Kod, sayı, birim, klemens ve panel yazıları aynen kalır.
- `logs/` git'e girmez; kılavuz metnini `logs/` dışına kopyalama. `src/**/*.cs` ve profil dosyaları değişmez.
- `page` PDF sayfa numarasıdır (`sayfa` komutunun yazdığı numara).
- Hiçbir belgede veya commit metninde Claude/Anthropic adı geçmez.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo` ve `dotnet test --solution MyG.DriveAssistant.slnx --no-build`


## Result (2026-12-28 18:17, sonnet)
Local build: dotnet ok

Grup 08–14'teki 206 parametrenin hepsine açıklama yazdım; formül, sınır, uyarı ve makro değerlerini `notes`'a ekledim. MS300'de grup 12 parça dosyası yok ve denetim eksik göstermiyor.
- **Açıklamalar:** kısa eski cümlelerin yerine yenileri kondu; değer, seçenek ve notlar silinmedi.
- **Çelişkiler:**
  - 08-05 aralığı iki bölümde farklı yazıyor.
  - 08-21'in yön anlamı 08-23 açıklamasıyla çelişiyor.
  - 09-04'te bir seferde yazılabilecek veri sayısı 20 ve N ≤ 16 olarak geçiyor.
  - 10-16 örneği seçenek listesinde olmayan değerler kullanıyor.
- **13-02~13-49:** `denetle` bunları "tabloda bulunamadı" diye listeliyor. Bu kayıtlar görevden önce de vardı, dokunmadım.
STATUS: SUCCESS
Files changed: src/MyG.DriveAssistant.Core/Data/manuals/delta/ms300.json; git dışında (`logs/kilavuz/`): parca/ms300-{08,09,10,11,13,14}.json, uygula.py, acikla{08,09,10,11,13,14}.py
Build/Test: `python logs/kilavuz/kapsam.py denetle ms300 08 14` → eksik 0; `python logs/kilavuz/kapsam.py birlestir ms300` → tam; `dotnet build MyG.DriveAssistant.slnx -v q -nologo` → 0 uyarı, 0 hata; `dotnet test --solution MyG.DriveAssistant.slnx --no-build` → 619/619 başarılı
Remaining: none
