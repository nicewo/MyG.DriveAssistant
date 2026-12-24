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
