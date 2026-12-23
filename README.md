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
  <b>Delta, Veichi, Siemens, ABB, Mitsubishi inverterler için devreye alma sihirbazı</b><br>
  Uygulamayı seç → bağlantı şeması ve parametre tarifi hazır gelsin → istersen RS485/Modbus ile sürücüye otomatik yazsın.
</p>

<p align="center">
  <a href="https://github.com/nicewo/MyG.DriveAssistant/releases/latest"><b>⬇ İndir (Setup.exe)</b></a>
</p>

---

> **Durum:** Erken geliştirme (0.1.x). Bu sürüm iskelet: kurulum, otomatik güncelleme ve arayüz hazır; sürücü profilleri ve tarifler sonraki sürümlerde gelecek. Yol haritası: [docs/CLAUDE_DEVELOPMENT_PLAN.md](docs/CLAUDE_DEVELOPMENT_PLAN.md).

## Ne yapacak
1. **Sürücü:** marka/model seç ya da RS485 üzerinden otomatik bul (baud/parite/slave taraması, model kimliği okuma).
2. **Uygulama:** 2 telli start + potansiyometre hız, 3 telli, çoklu sabit hız, PID ile basınç (pompa), Modbus'tan kontrol…
3. **Motor etiketi:** kW, V, A, Hz, rpm → motor parametreleri hesaplanır, autotune tarif edilir.
4. **Bağlantı şeması:** uygulamaya göre klemens bağlantıları çizilir.
5. **Parametreler:** panelden girilecek liste ya da Modbus ile **yedekle → farkı gör → yaz → geri oku, doğrula**.
6. **Devreye alma raporu:** yapılan ayarlar, şema ve yedekle teslim belgesi.

## Güvenlik ilkeleri
- Yazmadan önce mevcut parametreler otomatik yedeklenir; fark gösterilip onay alınır; yazılanlar geri okunup doğrulanır.
- Program motoru **asla kendiliğinden çalıştırmaz** (start komutu göndermez).
- STO / emniyet fonksiyonları sihirbazla değiştirilmez, yalnız tarif edilir.
- Üretici kılavuzları programa gömülmez; parametre bilgisi kendi açıklamalarımızla veri dosyalarında tutulur, resmi kılavuza bağlantı verilir.

## Kurulum ve güncelleme
[Releases](https://github.com/nicewo/MyG.DriveAssistant/releases/latest) sayfasından **`MyG.DriveAssistant-win-Setup.exe`** — yönetici izni istemez, .NET gömülüdür. Açılışta yeni sürüm arka planda indirilir; turuncu banttaki **Şimdi yeniden başlat ve kur** ile ya da program kapanınca kurulur.

Ayarlar ve günlük: `%AppData%\MYG TECH\DriveAssistant\`

## Geliştirme
```
dotnet build MyG.DriveAssistant.slnx
dotnet test --solution MyG.DriveAssistant.slnx
```
.NET 10, WPF, CommunityToolkit.Mvvm, System.IO.Ports, Velopack. Modbus RTU/ASCII katmanı [MyG Com Manager](https://github.com/nicewo/MyG.ComManager)'dan alınmıştır (testleriyle).

| Proje | İçerik |
|---|---|
| `src/MyG.DriveAssistant.Core` | Arayüzden bağımsız mantık: Modbus RTU/ASCII master, algılama, toplu okuma/yazma; (gelecek) sürücü profilleri ve tarif motoru |
| `src/MyG.DriveAssistant` | WPF uygulaması, oto güncelleme |
| `tests/MyG.DriveAssistant.Core.Tests` | xUnit v3 (Linux'ta da koşar) |
| `profiles/` | (gelecek) sürücü profilleri ve uygulama tarifleri (JSON) |

`main`'e her push'ta `src/` değiştiyse GitHub Actions `0.1.<çalıştırma no>` sürümünü yayınlar; kurulu programlar otomatik alır. Elle yayın: *Actions → build → Run workflow*.
