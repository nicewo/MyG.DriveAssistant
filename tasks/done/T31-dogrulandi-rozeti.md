# Sahada doğrulandı rozeti
model: sonnet
max_turns: 30

Kullanıcı hangi serinin gerçek sürücüde denendiğini görmeli.
- `src/MyG.DriveAssistant.Core/Drives/DriveProfile.cs`: isteğe bağlı `FieldVerified` (tarih, sürücü modeli, not). Profil JSON'unda alan yoksa null. Yükleyici ve `DriveDataValidator` katı olduğundan alanı tanıtman gerekir; `docs/CLAUDE_DEVELOPMENT_PLAN.md`'deki profil açıklamasına ekle.
- HİÇBİR profile bu alanı doldurma; henüz hiçbiri denenmedi.
- Sürücü seçiminde rozet: doluysa yeşil "Sahada doğrulandı", boşsa turuncu "Kılavuzdan, denenmedi". Bağlanıp yazma adımında denenmemiş seri için tek satır uyarı.
- Raporda (`SetupReport.cs`) aynı bilgi bir satır olarak yer alsın.
- "Bu seri çalıştı" düğmesi: doğrulama yazması hatasız bitince görünür; `%AppData%\MYG TECH\DriveAssistant\dogrulananlar.json` dosyasına seri, tarih ve sürüm yazar. O bilgisayarda rozet "Bu PC'de doğrulandı" olur.
- Testler: alansız profil yüklenir, dolu alan okunur, bozuk yerel dosya yok sayılır.

## Ortak kurallar
- Arayüz metinleri Türkçe, mevcut tema ve stil kaynakları kullanılır. Yeni NuGet paketi yalnız görev açıkça isterse.
- Kayıtlı ayar ve dosya biçimleri geriye uyumlu kalır (yeni alanlar isteğe bağlı).
- Yeni mantık arayüzden ayrı bir sınıfta olur ve test edilir.
- Kullanıcıya görünen yeni özellik README'ye 1-2 satırla eklenir. Uydurma teknik veri (register, sipariş no, arıza kodu) yazılmaz.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo` ve `dotnet test --solution MyG.DriveAssistant.slnx --no-build`


## Result (2026-12-24 21:39, sonnet)
Local build: dotnet ok

Rozet sistemi hazır. Build 0 hata/0 uyarı, 565 testin hepsi geçti. WPF ekranı çalıştırıp bakmadım; XAML ve rozet renkleri yalnızca derleme düzeyinde doğrulandı, ekranda sende denenmeli.
- **Profil alanı:** `FieldVerified` (tarih, sürücü modeli, not) isteğe bağlı, alan yoksa null. Yükleyici hâlâ katı: tanınmayan alanlar reddedilir, boş sürücü modeli de reddedilir. Hiçbir profile doldurulmadı.
- **Rozet:** sürücü seçimindeki her seri kartında yeşil "Sahada doğrulandı" ya da turuncu "Kılavuzdan, denenmedi" görünür. Seçili serinin ayrıntısı Source satırının altında yazar. Kart rozetleri bu oturumda yenilenmiyor. "Bu seri çalıştı" sonrası "Bu PC'de doğrulandı" rozeti, program yeniden açılınca kartlarda çıkar; seçili serinin ayrıntı satırı hemen güncellenir.
- **Uyarı:** denenmemiş seride bağlanınca, yazma adımının üstünde turuncu tek satır uyarı çıkar.
- **"Bu seri çalıştı" düğmesi:** yalnızca gerçek sürücüye hatasız yazılıp geri okunduktan sonra görünür. "Farkları yaz" ve "Yedekten yükle" bu düğmeyi açar. Geri alma ve simülasyon açmaz. Düğme `%AppData%\MYG TECH\DriveAssistant\dogrulananlar.json` dosyasına seri, tarih ve sürümü yazar.
- **Bozuk yerel dosya:** yok sayılır, ilk kayıtta yeniden yazılır.
- **Rapor:** "Veri durumu" satırı eklendi. `SetupReport.ToHtml`'e isteğe bağlı `badge` parametresi koydum, mevcut çağrılar bozulmadı.
- **Testler:** `VerificationTests.cs` alansız profil, dolu alan, boş model, tanınmayan alan, rapor satırı, dosya gidiş-dönüşü, bozuk dosya ve yok dosyayı kapsıyor. Ayrıca hiçbir gömülü profilde `FieldVerified` dolu olmadığını denetliyor.
- **Dokümanlar:** `docs/CLAUDE_DEVELOPMENT_PLAN.md` profil açıklamasına ve `README.md`'ye 1-2 satır eklendi.
STATUS: SUCCESS
Files changed: src/MyG.DriveAssistant.Core/Drives/DriveBadge.cs (yeni: FieldVerification, DriveBadge, VerificationStore), DriveProfile.cs, DriveDataValidator.cs, SetupReport.cs; src/MyG.DriveAssistant/ViewModels/WizardViewModel.cs, DriveLinkViewModel.cs, MainViewModel.cs; src/MyG.DriveAssistant/Views/DriveBadgeConverter.cs (yeni), WizardView.xaml; tests/MyG.DriveAssistant.Core.Tests/VerificationTests.cs (yeni); README.md; docs/CLAUDE_DEVELOPMENT_PLAN.md
Build/Test: `dotnet build MyG.DriveAssistant.slnx -v q -nologo` → 0 hata, 0 uyarı; `dotnet test --solution MyG.DriveAssistant.slnx` → 565/565 başarılı. WPF arayüzü çalıştırılmadı; rozet renkleri, düğme görünürlüğü ve MultiBinding ekranda denenmeli. Gerçek sürücü akışı donanımda doğrulanmadı.
Remaining: none
