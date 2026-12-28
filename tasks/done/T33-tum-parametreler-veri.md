model: sonnet
max_turns: 40

# Tüm parametreler: kılavuz verisi altyapısı

Amaç: her sürücü serisinin kılavuzundaki BÜTÜN parametreleri, kurulum profilinden ayrı bir veri dosyasında tutmak. Bu görev yalnız Core tarafıdır; ekran T34'te.
Mevcut `Data/profiles/**` dosyaları kurulumda yazılan ~30 parametreyi içerir. Onların biçimini, içeriğini ve yazma mantığını DEĞİŞTİRME.

## Veri biçimi
`src/MyG.DriveAssistant.Core/Data/manuals/<marka>/<seri>.json` (csproj'daki `Data/**/*.json` kuralı zaten gömer; kaynak adı `manuals/...`).
- Dosya: `schema` (1), `driveId` (profil `id`'si), `source` (`title`, `revision`, `url`), `complete` (bool: kılavuzdaki bütün gruplar girildi mi), `missing` (metin listesi: eksik kalan bölümler; `complete` true ise boş), `groups`.
- Grup: `code`, `name`, isteğe bağlı `description`, `parameters`.
- Parametre: `code`, `name`, `range` (metin), `default` (metin; koşullu olabilir), isteğe bağlı `unit`, `address` ("0x0114"), `runChange` (çalışırken değişir mi; kılavuz belirtmiyorsa null), `readOnly`, `options` (`value` metin, `text`), `description`, `notes` (metin listesi), `models` (yalnız bazı modellerde varsa), `page` (kılavuz sayfası).
- Dosyada ayrıca, hepsi isteğe bağlı (kılavuzda yoksa hiç yazılmaz; `missing` bu bölümleri de kapsar):
  - `diagrams`: kılavuzdaki bağlantı şekilleri. `id`, `title` ("Ana devre", "Kumanda klemensleri NPN", "Kumanda klemensleri PNP", "Analog giriş/çıkış", "Röle çıkışları", "RS-485", "Fren direnci", "STO" gibi), `rows` (`from` klemens, `to` karşı uç, `via`: `wire|contact|bridge|pot|relay|resistor|shield|breaker|contactor`, `label`), `notes`, `page`.
  - `terminals`: bütün klemensler; `name`, `section` (güç / kumanda / haberleşme), `description`, `rating` (gerilim, akım), `page`.
  - `registers`: parametre dışındaki haberleşme register'ları; `section` (komut / izleme / arıza), `address`, `name`, `access` (`r|w|rw`), `scale`, `unit`, `description`, `bits` (`bit` metin ör. "1-0", `text`), `page`. Ayrıca `addressing`: parametre kodunun adrese nasıl çevrildiğini ve adresin 0 / 1 tabanlı olduğunu anlatan metin.
  - `faults`: arıza ve uyarı kodları; `code` (panelde görünen), `number` (register'dan okunan), `name`, `causes`, `remedies`, `page`.
- Aralık ve fabrika değeri metindir: kılavuzda "modele göre" ya da gerilim sınıfına göre değişen değerler var. Sayıya çevirmeye çalışma.

## Kod
- `Drives/DriveManual.cs`: kayıtlar. `Drives/ManualCatalog.cs`: seriye göre GEREKİNCE yükler ve bellekte tutar (39 dosya açılışta okunmasın; açılış yavaşlamamalı). JSON ayarları `DriveCatalog` ile aynı katılıkta (tanınmayan alan hatadır).
- Dosyası olmayan seri için: profildeki parametrelerden, `complete: false` olan temel bir liste üret (`ParameterGroup` adları Türkçe başlık olur). Ekran bu durumda "tam liste henüz eklenmedi" diyebilmeli; bunun için ayrı bir durum alanı ver (`Full`, `Partial`, `BasicOnly`).
- Dosyası olmayan seride klemens ve register listesi profildeki `terminals` / `registers` alanlarından gelir (yine `BasicOnly`).
- Şekil çizimi: `diagrams` satırlarından mevcut `DrawShape` kayıtlarıyla `WiringDrawing` üreten bir yol ekle; mevcut `From(SetupPlan)` çıktısı değişmesin. Yeni sembol (kesici, kontaktör, direnç) gerekiyorsa mevcut şekillerden kur.
- Doğrulayıcı: boş kod/ad, yinelenen kod, geçersiz adres, bilinmeyen `driveId`, `complete: true` iken dolu `missing` hatadır. Profildeki her parametre kodu tam listede de bulunmalı ve adres verilmişse aynı olmalı; uyuşmazlık testte görünür.
- Arama: kod, ad, açıklama ve seçenek metninde; Türkçe büyük/küçük harf (İ/ı) ve kod ayraçları önemsiz ("0120", "01-20", "01.20" aynı parametreyi bulur). Kod eşleşmesi önce gelir.

## Testler
Şekil çiziminde üst üste binen yazı olmaması, klemens / register / arıza verisi, yükleme, bozuk veri, yinelenen kod, temel liste, arama (Türkçe harf ve ayraç), gömülü bütün `manuals` dosyalarının geçerliliği. Örnek veri test içinde uydurma bir sürücüyle yazılır.

## Ortak kurallar
- Kılavuzdaki resimler kopyalanmaz; şekiller veriden kendi çizimimizle üretilir.
- HİÇBİR gerçek seri için `manuals` dosyası üretme; veri ayrıca kılavuzdan girilecek. Kılavuzda görülmeyen parametre, adres ya da değer yazılmaz.
- Yeni NuGet paketi eklenmez. `docs/CLAUDE_DEVELOPMENT_PLAN.md`'ye veri biçimini kısa ekle.
- Hiçbir belgede veya commit metninde Claude/Anthropic adı geçmez.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo` ve `dotnet test --solution MyG.DriveAssistant.slnx --no-build`


## Result (2026-12-28 17:44, sonnet)
Local build: dotnet ok

STATUS: SUCCESS
Files changed: src/MyG.DriveAssistant.Core/Drives/{DriveManual.cs, ManualCatalog.cs, ManualValidator.cs, ManualSearch.cs, WiringDrawing.Manual.cs} (yeni), Drives/{DriveCatalog.cs, WiringDrawing.cs}, tests/MyG.DriveAssistant.Core.Tests/ManualTests.cs (yeni), docs/CLAUDE_DEVELOPMENT_PLAN.md
Build/Test: `dotnet build MyG.DriveAssistant.slnx -v q -nologo` → 0 uyarı, 0 hata; `dotnet test --solution MyG.DriveAssistant.slnx --no-build` → 599/599 başarılı
Remaining: Engelleyen açık iş yok; gerçek seri için `manuals` dosyası üretilmedi. Seçtiğim yorumlar: "profildeki her kod listede olmalı" kuralı yalnız `complete: true` dosyada uygulanır (adres uyuşmazlığı her zaman hatadır); `page` tam sayıdır (PDF sayfa numarası); klemens adı yinelenebilir (bazı profillerde iki `GND` / `CM` var).
