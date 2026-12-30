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
- **Profil** (`profiles/<marka>/<seri>.json`): gerilim sınıfları, haberleşme, parametreler (kod, rol, adres, ondalık, aralık, fabrika değeri, seçenekler), klemensler, PLC register bilgisi, kılavuz URL'leri, `source` (verinin kaynağı ve sahada denenip denenmediği). İsteğe bağlı `fieldVerified` (`date`, `drive`, `note`): seri gerçek sürücüde denendiyse doldurulur; yoksa null ve arayüzde "Kılavuzdan, denenmedi" rozeti çıkar. Hiçbir profilde henüz dolu değil. Teknisyen "Bu seri çalıştı" derse kayıt profile değil `%AppData%\MYG TECH\DriveAssistant\dogrulananlar.json`'a yazılır (rozet "Bu PC'de doğrulandı"); bozuk dosya yok sayılır.
- **Tarif** (`recipes/*.json`): girişler, atamalar (`set` seçenek adı ya da `formula`), bağlantılar, adımlar, uyarılar; hepsinde `when` koşulu. `_motor.json` bütün tariflerin ortak parçası (`includes`).
- Metin yer tutucuları: `{t:rol}` klemens, `{p:rol}` parametre kodu, `{i:giriş}` girilen değer.
- Atama sırası = girme sırası. `runSource` hep en sonda (test bunu denetler).
- Yükleyici katıdır: tanınmayan/eksik alan, adres ya da rol çakışması, aralık dışı değer açılışta ve testte hatadır. Her tarif × her sürücü × her seçenek testte denenir.
- `alternative`: sürücüde rol yoksa başka rol/formül denenir (INVT sabit hız %, ABB 1201 tek parametreyle seçim, V20 parite + stop biti ayrı). `set: "ramp|coast"` ilk bulunan seçeneği alır.
- Seçenek `aliases`: aynı değere giden başka adlar. Sürücünün desteklemediği seçim ekranda gösterilmez (`SupportedOptions`).
- `enterFirst`: yazılınca başkalarını sıfırlayan parametre (V20 P0700) en öne alınır. `address` yoksa parametre yalnız panelden girilir (V20).
- Tek hata varsa plan boş döner; yarım parametre listesi gösterilmez.

### RS-485 (`Core/Link`)
- `DriveFinder`: tarifteki ayar → fabrika ayarı → genel tarama; yalnız FC03 okur. `DriveTuner`: yedek, karşılaştırma, yazma. `SimulatedDrive`: cihaz yokken deneme ve test.
- Güvenlik: her yazmadan önce çıkış frekansı 0 mı bakılır; her değer geri okunur; bir hata olursa `freqSource`/`runSource` yazılmaz; start komutu register'ına hiç yazılmaz (test bunu bütün seri × tariflerde denetler).
- `LineChanger`: format → hız → adres sırasıyla yazar; her yazmadan sonra sürücüyü eski ve yeni ayarda arar. Hemen geçmeyen sürücüde enerji kesip verme ister ve yeni ayarla bekler. Hedef adres doluysa hiç yazmaz. Farklar yazılmadan açılmaz.
- `panelOnly` parametreler (Pr.79/338/339/340, ABB 9902) haberleşmeden yazılmaz, "en son panelden gir" diye listelenir.
- `stoppedCheckAddress` olmayan seriye bağlanılmaz (V20, V1000, iG5A). `writeOffset`: Veichi 1xxxH kalıcı bellek. `saveAddress`: ABB 1607.
- Seri uyuşmazlığı: okunan parametrelerin %20'den fazlası okunamaz ya da aralık dışıysa yazma kilitlenir. Motor akımı sürücü akımının %120'sini aşarsa da kilitlenir.
- FR-D700/E700 parametre yazmayı yalnız ağ modunda ya da Pr.77 = 2 iken kabul edebilir; ilk bağlantıda bakılacak.

### Tüm parametreler (kılavuz verisi)
- `Data/manuals/<marka>/<seri>.json`, profilden ayrı ve salt okunur; kimlik yoldan gelir (`delta/ms300` → `delta-ms300`). Kod: `Drives/DriveManual`, `ManualCatalog` (seri istenince yükler), `ManualValidator`, `ManualSearch`.
- Dosya: `schema`, `driveId`, `source` (`title`, `revision`, `url`), `complete`, `missing`, `groups` (`code`, `name`, `description`, `parameters`). Parametre: `code`, `name`, `range`, `default` (metin), `unit`, `address`, `runChange`, `readOnly`, `options` (`value`, `text`), `description`, `notes`, `models`, `page` (PDF sayfa numarası).
- İsteğe bağlı: `diagrams` (`rows`: `from`, `to`, `via`, `label`), `terminals` (`section`: power|control|communication), `registers` (`section`: command|monitor|fault, `access`: r|w|rw, `bits`), `addressing`, `faults`.
- `complete: true` ise profildeki her kod listede olmalı; adres iki yerde de varsa her durumda aynı olmalı. Dosyası olmayan seri profilden üretilen temel listeyi gösterir (`BasicOnly`).
- Yalnız kılavuzda görülen veri yazılır; kılavuz resimleri kopyalanmaz, şekiller `WiringDrawing.From(ManualDiagram)` ile çizilir.
- Ekran: `ViewModels/ManualViewModel` (sayfalar, arama, kurulum süzgeci) + `Views/ManualView`. Sihirbaz altta gizlenir, durumu değişmez. Satır nesneleri seri başına bir kez kurulur; liste değişmedikçe yeniden verilmez, böylece kaydırma yeri korunur. `--smoke` dört sayfayı uydurma "Deneme X1" verisiyle de çizer (`Services/SmokeManual`).

### Arayüz denetimi
`MyG.DriveAssistant.exe --smoke <klasör>` bütün seri × tarif × adım ekranlarını açıp PNG'ye çizer; XAML/binding hatasında kod 1. CI yayından önce çalıştırır (artifact: `arayuz`).

### Sürücü verisinde dikkat
- Harici arıza (EF) giriş kodu MS300/ME300'de 10, VFD-E/VFD-EL'de 14.
- Hiçbir seri gerçek sürücüde denenmedi. Her profilin `source` alanı neyin ayrıca doğrulanacağını yazar.
- Kılavuzdan ikinci kez okunacak: V20 P1016 ikili seçim ve Modbus register'ları; FR-D700 Pr.24/79/192/340; ACS355 kontrol kelimesi sırası; C2000 klemens adları; GD20 röle klemens adları.
- **En sık saha kullanımı (kullanıcı):** ileri/geri/reset klemensten, frekans Modbus'tan, arıza NC röleden → `terminal-run-modbus-speed`, listede ilk sırada. Yeni profilde `di3`, `faultRelay`, `faultContact`, `faultCommon` rolleri bu yüzden zorunlu.
- Arıza kontağı: PLC her seride "sağlam = 1, arıza = 0" okur. ABB ve V20'de röle sağlamken çekili olduğundan NO kontak kullanılır (enerji kesilmesini de yakalar); diğerlerinde NC.
- MH300 parametre özeti MS300 ile, CP2000 C2000 ile, FR-E700 haberleşmesi FR-D700 ile ortak kabul edildi; Yaskawa V1000 H5-xx kodları ve register'lar, Veichi 2101H, LS adres kayması (−1) doğrulanacak.
- `hex: true`: değer panelde onaltılık görünür (Yaskawa H1/H2/H5-01, Veichi F07.05). `"resetInput|di3"`: ilk bulunan klemens; ayrı reset klemensi olan seride (V1000 S4, FR-E700 RES) o kullanılır.
- LS iG5A: haberleşme kopunca motor durur ama arıza rölesi açılmayabilir.
- FR-D700 Pr.122: 0 bırakılırsa ağ moduna geçince E.PUE; denetimsiz için 9999 (hatta 65535 → seçenek `raw`).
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
- [x] 39 profil (Delta CH2000, CT2000, C2000 Plus, CFP2000, VFD-B, VFD-M, VFD-S, VFD-L, VFD-F, VFD-VE, VFD-EL-W; Siemens G120 CU240E-2, G120C; Schneider ATV320, ATV12; ABB ACS310; LS S100; Yaskawa GA500; Danfoss FC 51; Fuji FRENIC-Mini C2; INVT GD200A; LS G100, M100; Delta MS300, MH300, ME300, C2000, CP2000, C200, VFD-E, VFD-EL; Siemens V20; ABB ACS355; Mitsubishi FR-D700, FR-E700; INVT GD20; Veichi AC310; Yaskawa V1000; LS iG5A), 4 tarif — kılavuzdan, gerçek sürücüde denenmedi
- [x] Sihirbaz ekranları (panelden girme modu, bağlantı listesi, HTML rapor)
- [ ] Sıradaki profiller: ABB ACS380 / ACS580 (grup 10, 20, 21, 30, 31 okundu; 28.11, 58, 96, 99 eksik: erişilen metin 500 bin karakterde kesiliyor), Mitsubishi FR-E800 (RS-485 bölümüne ulaşılamadı), Danfoss FC 101 / FC 280, Fuji FRENIC-Ace. GD200A dışındaki yenilerde RS-485 yazma kapalı; LS serisinde Modbus adresinin bir eksik olup olmadığı gerçek sürücüde ölçülünce G100 bağlantısı açılır (stoppedCheckAddress 0x000A, saveAddress 0x03E0)
- [ ] Delta’da eklenmeyenler: VFD-G ve VFD-V (eski), VFD-ED / VFD-VL / IED (asansör; bu tariflere uymaz)
- [x] Bağlantı çizimi: `WiringDrawing` plandan şekil üretir, ekran (`WiringView`) ve rapor (SVG) aynı şekilleri çizer. Yeni sürücü için ayrıca çizim yapılmaz; girişler köprü istiyorsa profile `inputJumper` yazılır
- [x] Modbus ile bul / yedekle / karşılaştır / yaz / doğrula / geri al (`Core/Link`) — simülasyonla test edildi, gerçek sürücüde denenmedi
- [x] PDF rapor (Edge headless ile doğrudan PDF; Edge yoksa HTML)
- [x] Yedek dosyasından yükleme / aynı seri ve güçteki sürücüye kopyalama (reset, hat ayarı ve `panelOnly` hariç)
- [ ] Model kimliğinden seriyi tanıma (bulma yalnız hat ayarı ve adresi bulur)
- [x] Web sürümü (https://nicewo.github.io/MyG.DriveAssistant/, sürücüye bağlanmaz). Yapı: `Core` (mantık) / `Ui` (paylaşılan Blazor ekranları; görünüm modelleri `src/MyG.DriveAssistant/ViewModels`) / `Web` (WebAssembly PWA). Telefonda denenmedi
- [x] MAUI Blazor Hybrid Android uygulaması (aynı `Ui`) + USB-OTG RS485 dönüştürücü ile Modbus; APK: `araclar/apk.ps1`. Kalan: USB'nin gerçek sürücüde denenmesi (donanımda doğrulanmadı), kalıcı imza anahtarı
