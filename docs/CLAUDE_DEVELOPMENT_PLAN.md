# MyG Drive Assistant — geliştirme planı

## Amaç
Sahadaki teknisyenin inverter devreye almasını hızlandırmak ve hatayı azaltmak. Çok markalı (Delta, Veichi, Siemens, ABB, Mitsubishi), Türkçe ve **uygulama odaklı**: kullanıcı "ne çalıştıracağını" seçer; program bağlantı şemasını, parametre tarifini ve adımları verir; istenirse RS485/Modbus ile sürücüye yazar. Üreticilerin kendi araçlarından farkı: tek marka/parametre listesi değil, çok marka + uygulama tarifi + şema + rapor.

## Kararlar
- Ayrı uygulama (MyG Com Manager'dan bağımsız). Modbus katmanı Com Manager'dan kopyalandı: `Core/Modbus` (RTU/ASCII master, otomatik algılama planı, toplu okuma/yazma, CSV yedek). Değişiklikler iki repoda ayrı yürür.
- WPF / .NET 10, MVVM (CommunityToolkit.Mvvm), Velopack + GitHub Releases ile oto güncelleme, tasarım MyG Com Manager / HMI VNC Paneli şablonu (koyu antrasit + elektrik mavisi + turuncu).
- Kılavuz PDF'leri gömülmez (telif). Parametre adresleri/aralıkları teknik veri olarak JSON'da, açıklamalar bizim Türkçe metnimiz, resmi kılavuza URL.

## Güvenlik ilkeleri (değiştirilemez)
1. Yazmadan önce ilgili parametreler otomatik yedeklenir (CSV/JSON).
2. Yazılacak fark (eski → yeni) gösterilir, onay alınır.
3. Yazılan her değer geri okunur ve doğrulanır; uyuşmayan işaretlenir.
4. Program asla start / run komutu göndermez; motoru kullanıcı çalıştırır.
5. STO ve emniyet fonksiyonları sihirbazla değiştirilmez, yalnız tarif edilir.
6. Fabrika ayarına döndürme gibi geri alınamaz işlemler ayrı ve açık onaylı.

## Veri modeli
Dosyalar Core'a gömülü: `src/MyG.DriveAssistant.Core/Data`. Kod: `Core/Drives`.
- **Rol yaklaşımı:** tarif parametre kodu bilmez, rol adı kullanır (`freqSource`, `accelTime`, `di3`…). Profil rolü kendi koduna, seçenek adını (`rs485`, `reset`…) kendi sayısına çevirir. Yeni sürücü = yalnız yeni profil JSON'u; bütün tarifler kendiliğinden çalışır.
- **Profil** (`profiles/<marka>/<seri>.json`): gerilim sınıfları, haberleşme, parametreler (kod, rol, adres, ondalık, aralık, fabrika değeri, seçenekler), klemensler, PLC register bilgisi, kılavuz URL'leri, `source` (verinin kaynağı ve sahada denenip denenmediği).
- **Tarif** (`recipes/*.json`): girişler, atamalar (`set` seçenek adı ya da `formula`), bağlantılar, adımlar, uyarılar; hepsinde `when` koşulu. `_motor.json` bütün tariflerin ortak parçası (`includes`).
- Metin yer tutucuları: `{t:rol}` klemens, `{p:rol}` parametre kodu, `{i:giriş}` girilen değer.
- Atama sırası = girme sırası. `runSource` hep en sonda (test bunu denetler).
- Yükleyici katıdır: tanınmayan/eksik alan, adres ya da rol çakışması, aralık dışı değer açılışta ve testte hatadır. Her tarif × her sürücü × her seçenek testte denenir.
- Tek hata varsa plan boş döner; yarım parametre listesi gösterilmez.

### Arayüz denetimi
`MyG.DriveAssistant.exe --smoke <klasör>` bütün seri × tarif × adım ekranlarını açıp PNG'ye çizer; XAML/binding hatasında kod 1. CI yayından önce çalıştırır (artifact: `arayuz`).

### Sürücü verisinde dikkat
- Harici arıza (EF) giriş kodu MS300/ME300'de 10, VFD-E/VFD-EL'de 14.
- VFD-E/EL: `01.19` rampa birimi ve `07.00` ondalığı (0.1 A) ilk gerçek bağlantıda doğrulanacak.

## MVP
- 2 sürücü serisi (kullanıcının elinde test edilebilen; ör. Delta MS300 / VFD-E, Siemens V20 ya da Veichi AC310 — sor).
- 3 tarif: 2 telli start + pot hız, çoklu sabit hız (3 hız), Modbus'tan kontrol.
- Akış: sürücü seç → tarif seç → motor etiketi → şema + parametre listesi (panelden girme modu) → Modbus'la yedekle/yaz/doğrula → PDF rapor.

## Sonra
- Daha çok marka/seri, PID pompa, fren direnci / DC fren tarifleri, encoder'lı vektör.
- Model kimliğinden otomatik profil seçimi, mevcut parametrelerden "bu sürücü nasıl ayarlanmış" özeti.
- Profil paketleri (topluluk katkısı / ücretli paket).

## Durum
- [x] Repo, iskelet uygulama, oto güncelleme, CI release (0.1.x)
- [x] Profil/tarif veri modeli + yükleyici + testler
- [x] İlk 4 profil (Delta MS300, ME300, VFD-E, VFD-EL), 3 tarif — kılavuzdan, gerçek sürücüde denenmedi
- [x] Sihirbaz ekranları (panelden girme modu, bağlantı listesi, HTML rapor)
- [ ] Şema çizimi
- [ ] Modbus ile yedekle / yaz / doğrula
- [ ] PDF rapor (şimdilik HTML → tarayıcıdan PDF)
- [ ] RS485’ten otomatik bulma
