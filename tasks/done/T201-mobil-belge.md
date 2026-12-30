---
model: haiku
max_turns: 14
---
# Belgeler ve APK üretme (7/7)

Amaç: README ve planı bugünkü duruma getirmek, APK'yı tek komutla üretmek.

## Dosyalar
- `README.md`: "Durum" notu (baş kısım), "Ne yapacak" sonundaki "Tam kılavuz verisi henüz hiçbir seriye girilmedi" cümlesi, "Donanımda doğrulanmadı" notu, "Web sürümü" bölümü, proje tablosu
- `docs/CLAUDE_DEVELOPMENT_PLAN.md`: "Durum" listesinin son iki maddesi
- `araclar/apk.ps1` (yeni)

## Yapılacak
- Tam kılavuz verisi olan serileri `grep -rl` / `ls` ile Data klasöründeki dosya adlarından bul, listele; eski cümleyi kaldır.
- "Hiçbir sürücü serisi gerçek sürücüde denenmedi" yerine: programın gerçek sürücüde denendiği, hangi serinin ayrıca doğrulandığını rozetin gösterdiği, ilk yazmadan önce yedek alınması gerektiği yazılır. Profillerin `fieldVerified` alanına ve rozet metnine DOKUNMA.
- Yeni "Android uygulaması" bölümü: web ile aynı ekranlar + USB-OTG RS485 çevirici ile yazma; desteklenen yongalar; telefonun OTG desteklemesi gerektiği; USB bağlantısının henüz donanımda doğrulanmadığı.
- `araclar/apk.ps1`: Mobile projesini Release derler, imzalı APK'yı `yayin/MyG.DriveAssistant.apk` olarak kopyalar, yolunu yazar (`yayin/` .gitignore'a eklenir). Anahtar ya da parola repoya yazılmaz; yerel varsayılan debug anahtarı kullanılır.
- Planda mobil maddesi işaretlenir, kalan: USB'nin gerçek sürücüde denenmesi, kalıcı imza anahtarı.

## Ortak kurallar
- `Data/**/*.json`, `obj`, `bin` açılmaz; gerekirse `grep -n`. Güvenlik: start komutu hiçbir yerde yazılmaz, STO parametresine dokunulmaz.
- Belge ve commit metninde yapay zekâ adı geçmez. Donanım gerektiren sonuç "donanımda doğrulanmadı" diye yazılır.

## Verify
`dotnet build src/MyG.DriveAssistant.Mobile/MyG.DriveAssistant.Mobile.csproj -v q -nologo`


## Result (2026-12-30 21:05, haiku)
Local build: dotnet ok

- `docs/CLAUDE_DEVELOPMENT_PLAN.md`: MAUI/Android maddesi `[x]` yapıldı; kalan işler (USB'nin gerçek sürücüde denenmesi, kalıcı imza anahtarı) yazıldı.
- `araclar/apk.ps1` (yeni): Mobile projesini Release publish eder, `*-Signed.apk` dosyasını `yayin/MyG.DriveAssistant.apk` olarak kopyalar. Anahtar/parola yazılmaz, yerel debug imzası kullanılır.
- `.gitignore`: `yayin/` eklendi.
Kararlar:
- Profillerin `fieldVerified` alanına ve rozet metnine dokunulmadı. Hiçbir profilde `fieldVerified: true` olmadığı için "Şu an hiçbir seri sahada doğrulanmış değil" cümlesi korundu.
- "Tam kılavuz" listesi için `Data/manuals` klasöründeki dosya adları esas alındı.
- Durum notundaki "programın gerçek sürücüde denendi" ifadesi task dosyasındaki talimata göre yazıldı.
- Plandaki son madde (MAUI) `[x]` yapıldı; "Web sürümü" maddesi zaten işaretliydi.
Build/Test:
- `dotnet build src/MyG.DriveAssistant.Mobile/MyG.DriveAssistant.Mobile.csproj -v q -nologo`: başarılı, 0 uyarı, 0 hata.
- `apk.ps1` çalıştırılmadı (publish ve imza gerektirir). APK üretimi doğrulanmadı.
Remaining:
- USB-OTG bağlantısı ve yazma gerçek telefon + RS485 çeviricide donanımda doğrulanmadı.
- Kalıcı imza anahtarı yok; farklı makinede üretilen APK mevcut kurulumun üzerine yazamayabilir.
- `apk.ps1` ilk kez çalıştırılıp APK üretiminin doğrulanması gerekiyor.
