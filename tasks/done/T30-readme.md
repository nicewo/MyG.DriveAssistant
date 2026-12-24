# README güncel durumu anlatsın
model: haiku
max_turns: 15

README hâlâ "bu sürüm iskelet, sürücü profilleri sonraki sürümlerde gelecek" diyor. `docs/CLAUDE_DEVELOPMENT_PLAN.md` ve `src/MyG.DriveAssistant.Core/Data/profiles` klasörüne bakıp README'yi düzelt: durum, desteklenen marka ve seriler (profil dosyalarındaki `brand` ve `series`), mevcut tarifler, Modbus ile yedekle/karşılaştır/yaz/doğrula. Gerçek sürücüde henüz denenmediği açıkça yazsın. "(gelecek)" notlarından yapılmış olanları kaldır. Yalnız README.md değişir.

## Ortak kurallar
- Arayüz metinleri Türkçe, mevcut tema ve stil kaynakları kullanılır. Yeni NuGet paketi yalnız görev açıkça isterse.
- Kayıtlı ayar ve dosya biçimleri geriye uyumlu kalır (yeni alanlar isteğe bağlı).
- Yeni mantık arayüzden ayrı bir sınıfta olur ve test edilir.
- Kullanıcıya görünen yeni özellik README'ye 1-2 satırla eklenir. Uydurma teknik veri (register, sipariş no, arıza kodu) yazılmaz.

## Verify
Seri adlarını profil dosyalarıyla karşılaştır.


## Result (2026-12-24 21:36, haiku)
Local build: dotnet ok

README'yi güncelledim. Yalnız `README.md` değişti.
- **Durum:** "iskelet" ifadesi kaldırıldı. Profiller, tarifler, sihirbaz ve Modbus akışı var. Hiçbir seri gerçek sürücüde denenmedi ve bu açıkça yazıldı.
- **Markalar ve seriler:** 11 marka, 39 seri. Tablo, profil dosyalarındaki `brand` ve `series` alanlarından alındı. Sayı, 39 profil dosyasıyla eşleşiyor.
- **Tarifler:** Dört tarif listelendi (`recipes/*.json` içindeki `name` alanları). Ortak `_motor` ve `_modbus` parçaları da anıldı.
- **Modbus:** Yedekle, karşılaştır, yaz, doğrula ve geri al akışı anlatıldı. "Donanımda doğrulanmadı" etiketi konuldu.
- **Kaldırılan / düzeltilen iddialar:** "(gelecek)" notları kaldırıldı. README'deki "PID ile basınç" ve "model kimliği okuma" iddiaları, tarif ve kod olmadığı için çıkarıldı ve "Henüz yok" bölümüne taşındı. Geliştirme tablosundaki `profiles/` yolu gerçek konum olan `src/MyG.DriveAssistant.Core/Data` ile düzeltildi.
Doğrulama: Seri adları 39 profil dosyasıyla karşılaştırıldı. Kod değişmediği için build/test çalıştırılmadı. `git status` izni reddedildi, bu yüzden değişiklik listesini yalnız bu oturumdaki düzenlemelerden aldım. Commit yapılmadı.
STATUS: SUCCESS
Files changed: README.md
Build/Test: Build/Test: not run (yalnız README değişti). Seri adları için profil dosyaları Grep ile tarandı: 39 `"series"` alanı bulundu, README tablosu bunlarla eşleşiyor.
Remaining: Hiçbir sürücü serisi gerçek sürücüde denenmedi. Git durumu izin reddi nedeniyle kontrol edilemedi.
