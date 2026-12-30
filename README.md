<div align="center">
  <a href="https://myusufgultekin.web.app/"><img src="./assets/myg-project-banner.svg" alt="MYG DRIVE ASSISTANT — MYG Tech" width="100%"></a>
  <p><a href="https://github.com/nicewo/MyG.DriveAssistant/releases/latest"><img src="https://img.shields.io/github/v/release/nicewo/MyG.DriveAssistant?style=for-the-badge&label=LATEST%20RELEASE" alt="Latest release"></a> <a href="https://github.com/nicewo/MyG.DriveAssistant/actions/workflows/build.yml"><img src="https://img.shields.io/github/actions/workflow/status/nicewo/MyG.DriveAssistant/build.yml?style=for-the-badge&label=BUILD" alt="Build"></a> <img src="https://img.shields.io/badge/WINDOWS-10%2F11-2563EB?style=for-the-badge&logo=windows&logoColor=white" alt="Windows"></p>
  <p><a href="https://myusufgultekin.web.app/">MYG TECH</a> · <a href="https://github.com/nicewo">GitHub Profile</a></p>
</div>

---

<p align="center">
  <img src="assets/app-256.png" width="128" alt="MyG Drive Assistant">
</p>

<h1 align="center">MyG Drive Assistant</h1>

<p align="center">
  <b>11 markadan 39 inverter serisi için devreye alma sihirbazı</b><br>
  Sürücüyü seç → bağlantı şeması ve parametre tarifi hazır gelsin → istersen RS485/Modbus ile sürücüye yazsın, yazdıklarını geri okuyup doğrulasın.
</p>

<p align="center">
  <a href="https://github.com/nicewo/MyG.DriveAssistant/releases/latest"><b>⬇ İndir (Setup.exe)</b></a>
</p>

---

> **Durum:** Erken geliştirme (0.1.x). Profiller, tarifler, sihirbaz ekranları ve Modbus akışı (bul, yedekle, karşılaştır, yaz, doğrula, geri al) hazır. **Program gerçek sürücüde denendi; hangi serinin sahada doğrulandığını sürücü seçiminde rozet gösterir. İlk yazmadan önce yedek alın.** Profil verisi üretici kılavuzlarından çıkarıldı. Her profilin `source` alanı, ilk gerçek kullanımda neyin ayrıca kontrol edileceğini yazar. Yol haritası: [docs/CLAUDE_DEVELOPMENT_PLAN.md](docs/CLAUDE_DEVELOPMENT_PLAN.md).

## Web sürümü (telefon / tarayıcı)
**https://nicewo.github.io/MyG.DriveAssistant/**

Kurulum gerektirmez: sürücü serisini seç, parametre kılavuzunda ara, sihirbazda tarifi ve motor etiketini gir; parametre listesi ve bağlantı şeması hazırlanır, rapor indirilir, paylaşılır ya da yazdırılır. İlk açılıştan sonra internetsiz de açılır.

- **Sürücüye bağlanmaz:** okuma, yazma, start komutu yoktur; parametreler panelden elle girilir. Modbus ile yazma yalnız Windows programında ve Android uygulamasında (USB-OTG) vardır.
- **Telefona kurma:** Android (Chrome): sağ üstteki ☰ menüsünde **Ana ekrana ekle**, ya da tarayıcı menüsünden aynı adlı seçenek. iPhone (Safari): **Paylaş → Ana Ekrana Ekle**.
- **Güncelleme:** yeni sürüm inince altta **Yeni sürüm hazır · Yenile** şeridi çıkar. Sayfa kendiliğinden yenilenmez; **Yenile** sayfayı baştan açtığı için girişleri bitirince bas.

## Android uygulaması
`src/MyG.DriveAssistant.Mobile` (.NET MAUI Blazor Hybrid, Android 8.0 ve üzeri). Web sürümündeki ekranların aynısı var (sürücü, sihirbaz, tüm parametreler, bağlantı şeması, rapor). Buna ek olarak telefona USB-OTG ile bağlanan RS485 çeviriciyle Modbus üzerinden **bul, yedekle, karşılaştır, yaz, doğrula, geri al** yapılır. Aynı kurallar geçerlidir: start komutu yazılmaz, STO parametresine dokunulmaz.

- **Telefon:** USB host (OTG) desteklemelidir. Bu telefon modeline göre değişir; desteklemeyen telefonda çevirici görünmez.
- **Desteklenen yongalar:** CH340, FTDI, CP210x, PL2303 ve CDC-ACM (`UsbSerialForAndroid` kütüphanesi).
- **Donanımda doğrulanmadı:** USB bağlantısı ve yazma gerçek telefon ile çeviricide henüz denenmedi.
- **APK:** `powershell -ExecutionPolicy Bypass -File araclar/apk.ps1` Release APK'yı `yayin/MyG.DriveAssistant.apk` olarak üretir. İmza şu an yerel debug anahtarıyla yapılır; kalıcı imza anahtarı yok. Farklı bilgisayarda üretilen APK farklı anahtarla imzalandığından mevcut kurulumun üzerine yazamayabilir. Anahtar ya da parola repoya yazılmaz.

## Desteklenen markalar ve seriler
Seri adları, profil dosyalarındaki `brand` ve `series` alanlarından alınmıştır (`src/MyG.DriveAssistant.Core/Data/profiles/<marka>/<seri>.json`).

| Marka | Seriler |
|---|---|
| ABB | ACS310, ACS355 |
| Danfoss | VLT Micro FC 51 |
| Delta | MS300, MH300, ME300, C2000, C2000 Plus, CP2000, CFP2000, CH2000, CT2000, C200, VFD-E, VFD-EL, VFD-EL-W, VFD-B, VFD-F, VFD-L, VFD-M, VFD-S, VFD-VE |
| Fuji | FRENIC-Mini (C2) |
| INVT | GD20, GD200A |
| LS | G100, iG5A, M100 (Advanced I/O), S100 |
| Mitsubishi | FR-D700, FR-E700 |
| Schneider | Altivar ATV12, Altivar ATV320 |
| Siemens | SINAMICS V20, SINAMICS G120 (CU240E-2), SINAMICS G120C |
| Veichi | AC310 |
| Yaskawa | V1000, GA500 |

## Mevcut tarifler
Tarif, sürücüye hangi bağlantıyla ne ayarlanacağını adım adım anlatır. Her tarif her seride ve her seçenekte testte denenir.

1. **Klemensten ileri / geri / reset, hız Modbus'tan:** sahada en sık kullanım. Listede ilk sırada.
2. **2 telli start + potansiyometre ile hız**
3. **3 sabit hız**
4. **Modbus'tan kontrol**

Ortak parçalar: motor ve rampa (`_motor`), haberleşme (`_modbus`). PID basınç (pompa) tarifi ve ayrı bir 3 telli tarif henüz yok; 3 telli çalışma yalnız parametre seçeneği olarak bulunur.

## Ne yapacak
1. **Sürücü:** marka ve seri seç ya da RS485 üzerinden bul (baud, parite ve slave taraması; tarifteki ayar, fabrika ayarı, sonra genel tarama). Model kimliğinden otomatik seri tanıma henüz yok.
2. **Tarif:** yukarıdaki tariflerden birini seç.
3. **Motor etiketi:** kW, V, A, Hz, rpm girilir; kutup sayısı ve senkron devir hesaplanır ve motor parametreleri buna göre listelenir.
4. **Bağlantı şeması:** seçilen tarife göre klemens bağlantısı çizilir (ekranda ve raporda).
5. **Parametreler:** panelden girilecek liste ya da Modbus ile **yedekle → farkı gör → onayla → yaz → geri oku, doğrula**. Yedekten yükleme ve aynı seri/güçteki sürücüye kopyalama da var.
6. **Devreye alma raporu:** yapılan ayarlar, şema ve yedek bilgisi varsayılan olarak PDF üretilir (Microsoft Edge ile); Edge yoksa ya da PDF oluşmazsa HTML kaydedilir.

Her adımda **Tüm parametreler** (F1): seçili sürücünün parametreleri, bağlantı şekilleri, register adresleri ve arıza kodları aranabilir, salt okunur bir ekranda açılır. Tam kılavuz verisi şu serilerde var (`src/MyG.DriveAssistant.Core/Data/manuals`): Delta C200, C2000, CH2000, ME300, MH300, MS300, VFD-E, VFD-EL, VFD-F; INVT GD20, GD200A. Diğer serilerde yalnız kurulumda kullanılan parametreler görünür ve ekran bunu yazar.

## Modbus ile yedekle / karşılaştır / yaz / doğrula
- **Yedekle:** yazmadan önce ilgili parametreler CSV/JSON olarak kaydedilir.
- **Karşılaştır:** mevcut değer ile yeni değer farkı (eski → yeni) gösterilir; onay alınmadan yazılmaz.
- **Yaz:** sürücü durmuş olmalıdır (çıkış frekansı 0 değilse yazılmaz). Hata olursa `freqSource` ve `runSource` yazılmaz.
- **Doğrula:** yazılan her değer geri okunur; uyuşmayan değer işaretlenir. Geri al: yedekten önceki değerlere döner.
- **Program motoru asla çalıştırmaz:** start komutu hiçbir register'a yazılmaz.
- **Panelden girilen parametreler** (ör. Delta Pr.79/338/339/340, ABB 9902) Modbus'tan yazılmaz; listede "en son panelden gir" diye çıkar.
- **Doğrulama rozeti:** sürücü seçiminde her seri "Sahada doğrulandı" (yeşil) ya da "Kılavuzdan, denenmedi" (turuncu) görünür; rapora da yazılır. Hatasız yazımdan sonra **Bu seri çalıştı** denirse o bilgisayarda rozet "Bu PC'de doğrulandı" olur. Şu an hiçbir seri sahada doğrulanmış değil.
- **Hat ayarı** (format, hız, adres) sırayla yazılır; her yazmadan sonra sürücü eski ve yeni ayarda aranır. Hedef adres doluysa hiçbir şey yazılmaz.

> **Donanımda doğrulanmadı:** Yazma akışı (yedekle, karşılaştır, yaz, doğrula, geri al) gerçek sürücüde denendi; ancak sürücü serisi başına ayrı doğrulama yapılmadı. İlk yazmadan önce yedek alınmalı; yedek alınmadan yazma yapılmamalı.

## Güvenlik ilkeleri
- Yazmadan önce mevcut parametreler otomatik yedeklenir; fark gösterilip onay alınır; yazılanlar geri okunup doğrulanır.
- Program motoru **asla kendiliğinden çalıştırmaz** (start komutu göndermez).
- STO / emniyet fonksiyonları sihirbazla değiştirilmez, yalnız tarif edilir.
- Fabrika ayarına dönme gibi geri alınamayan işlemler ayrı ve açık onayla yapılır.
- Üretici kılavuzları programa gömülmez; parametre bilgisi kendi açıklamalarımızla veri dosyalarında tutulur, resmi kılavuza bağlantı verilir.

## Kurulum ve güncelleme
[Releases](https://github.com/nicewo/MyG.DriveAssistant/releases/latest) sayfasından **`MyG.DriveAssistant-win-Setup.exe`** — yönetici izni istemez, .NET gömülüdür. Açılışta yeni sürüm arka planda indirilir; turuncu banttaki **Şimdi yeniden başlat ve kur** ile ya da program kapanınca kurulur.

Ayarlar ve günlük: `%AppData%\MYG TECH\DriveAssistant\`

## Henüz yok
- PID basınç (pompa) tarifi
- Model kimliğinden otomatik seri tanıma
- Gerçek sürücüde doğrulama (bkz. yukarıdaki uyarı)

## Geliştirme
```
dotnet build MyG.DriveAssistant.slnx
dotnet test --solution MyG.DriveAssistant.slnx
```
.NET 10, WPF, CommunityToolkit.Mvvm, System.IO.Ports, Velopack. Modbus RTU/ASCII katmanı [MyG Com Manager](https://github.com/nicewo/MyG.ComManager)'dan alınmıştır (testleriyle).

| Proje / klasör | İçerik |
|---|---|
| `src/MyG.DriveAssistant.Core` | Arayüzden bağımsız mantık: Modbus RTU/ASCII master, algılama, toplu okuma/yazma, sürücü planı, bağlantı çizimi ve Modbus ile yedek/yazma (`Link`) |
| `src/MyG.DriveAssistant.Core/Data` | Sürücü profilleri (`profiles/<marka>/<seri>.json`) ve tarifler (`recipes/*.json`) |
| `src/MyG.DriveAssistant` | WPF uygulaması, oto güncelleme |
| `src/MyG.DriveAssistant.Ui` | Paylaşılan Blazor ekranları (sürücü, kılavuz, sihirbaz) |
| `src/MyG.DriveAssistant.Web` | Blazor WebAssembly uygulaması (PWA), GitHub Pages'e yayınlanır |
| `src/MyG.DriveAssistant.Mobile` | Android uygulaması (.NET MAUI, USB-OTG RS485 ile Modbus); CI'da çözüme eklenmez |
| `araclar/apk.ps1` | Release APK üretir, `yayin/MyG.DriveAssistant.apk` olarak kopyalar |
| `tests/MyG.DriveAssistant.Core.Tests` | xUnit v3 (Linux'ta da koşar) |

`main`'e her push'ta `src/` değiştiyse GitHub Actions `0.1.<çalıştırma no>` sürümünü yayınlar; kurulu programlar otomatik alır. Elle yayın: *Actions → build → Run workflow*.

## Lisans
Bu program **GPL-3.0-or-later** lisansıyla dağıtılır; ayrıntı için [LICENSE](LICENSE). Üçüncü taraf bileşenler: [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).

© 2026 Muhammed Yusuf Gültekin (MYG TECH)
