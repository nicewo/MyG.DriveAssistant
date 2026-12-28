model: sonnet
max_turns: 60

# VFD-E kılavuz verisi: bağlantı şekilleri, klemensler, register'lar, arıza kodları

Kılavuz metni `logs/kilavuz/vfd-e.txt`. Yerler: şekiller ve klemensler: bölüm 2; register: sayfa 196-206 çevresi (2000H, 2100H); arıza kodları: sayfa 251-262. Sayfa okuma: `python logs/kilavuz/kapsam.py sayfa vfd-e <ilk> <son>`; yer bulmak için dosyada ara.
Çıktı: `logs/kilavuz/parca/vfd-e-ek.json`; içinde `terminals`, `diagrams`, `registers`, `addressing`, `faults` (alanlar: `src/MyG.DriveAssistant.Core/Drives/DriveManual.cs`).
- `terminals`: güç, kumanda ve haberleşme klemenslerinin hepsi; gerilim/akım sınırlarıyla.
- `diagrams`: ana devre, kumanda NPN ve PNP, analog giriş/çıkış, röle, RS-485 (RJ45 pinleri), varsa fren direnci ve emniyet girişi. Şekiller metinde görünmez: satırları klemens açıklamalarından ve metindeki etiketlerden kur, klemens adları `terminals` ile aynı olsun. Metinden kesin çıkmayan bağlantı yazılmaz, `notes`'a "kılavuz sayfa N'deki şekille karşılaştır" eklenir.
- `registers`: komut, izleme ve arıza register'larının hepsi, bit anlamlarıyla. `addressing`: GGnnH kuralı ve bir örnek.
- `faults`: bütün arıza VE uyarı kodları; panel yazısı, numarası, nedenleri, ne yapılacağı.
- En son: `python logs/kilavuz/kapsam.py birlestir vfd-e`; çıktı "tam" olmalı, değilse eksik kalanı tamamla ya da sonuçta açıkça yaz.

## Ortak kurallar
- Yalnız kılavuzda görülen yazılır. Okunamayan ya da belirsiz değer UYDURULMAZ: `notes`'a "Kılavuzdan okunamadı, sayfa N" yazılır.
- Açıklamalar kendi Türkçe cümlelerimizle kısa ve teknik yazılır; kılavuz cümleleri çevrilip kopyalanmaz. Kod, sayı, birim, klemens ve panel yazıları aynen kalır.
- `logs/` git'e girmez; kılavuz metnini `logs/` dışına kopyalama. `src/**/*.cs` ve profil dosyaları değişmez.
- `page` PDF sayfa numarasıdır (`sayfa` komutunun yazdığı numara).
- Hiçbir belgede veya commit metninde Claude/Anthropic adı geçmez.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo` ve `dotnet test --solution MyG.DriveAssistant.slnx --no-build`


## Result (2026-12-28 22:37, sonnet)
Local build: dotnet ok

VFD-E için klemens, bağlantı şekli, register, adresleme ve arıza verisi yazıldı; `birlestir` çıktısı "tam" (309/309 parametre). 35 klemens, 11 şekil, 13 register ve 66 arıza/uyarı kaydı var. Hiçbiri donanımda doğrulanmadı.
Kullanmadan önce bilinmesi gerekenler:
- **Panel yazısı okunamayanlar:** Bunlar kılavuzda resim olarak kalmış (CANopen arızaları, bazı uyarılar, auto tuning hatası). Kodları `? (…)` biçiminde yazıldı ve sayfa numarası eklendi.
- **Sıraya ve açıklamaya göre eşlenenler:** EEPROM, `cF3.3` ve `cF3.4` satırlarını 6. bölümle sıra üzerinden eşledim. `CE01`–`CE04` uyarı eşlemesi istisna kodu açıklamalarından çıkarıldı.
- **Arıza numaraları:** Kılavuz `2100H` için sayı listesi vermiyor. Numaralar `Pr. 06.08` listesinden alındı.
- **Frekans ölçeği:** `2001H`, `2102H` ve `2103H` için kılavuzda ölçek belirtilmemiş, boş bırakıldı.
- **Şekiller:** Metinde görünmedikleri için her şekle "kılavuz sayfa N'deki şekille karşılaştır" notu düşüldü. Harici 24 V'lu NPN/PNP bağlantısı yazılmadı.
- **Emniyet girişi:** Kılavuz metninde VFD-E için STO klemensine rastlamadım, bu yüzden emniyet şekli eklenmedi.
STATUS: SUCCESS
Files changed: src/MyG.DriveAssistant.Core/Data/manuals/delta/vfd-e.json (git dışı: logs/kilavuz/parca/vfd-e-ek.json, logs/kilavuz/parca/_vfde_ek.py)
Build/Test: `dotnet build MyG.DriveAssistant.slnx -v q -nologo` başarılı (0 uyarı, 0 hata); `dotnet test --solution MyG.DriveAssistant.slnx --no-build` 619/619 başarılı
Remaining: okunamayan panel yazıları ve şekiller kılavuz PDF'iyle karşılaştırılmalı; register ölçekleri ve arıza numaraları donanımda doğrulanmadı
