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
