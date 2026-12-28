model: sonnet
max_turns: 60

# ME300 kılavuz verisi: bağlantı şekilleri, klemensler, register'lar, arıza kodları

Kılavuz metni `logs/kilavuz/me300.txt`. Yerler: şekiller ve klemensler: kurulum bölümleri (yaklaşık bölüm 4-6); register: sayfa 314-322 çevresi (2000H, 2100H, 2200H); arıza kodları: sayfa 358-385 ve hemen öncesindeki uyarı kodları. Sayfa okuma: `python logs/kilavuz/kapsam.py sayfa me300 <ilk> <son>`; yer bulmak için dosyada ara.
Çıktı: `logs/kilavuz/parca/me300-ek.json`; içinde `terminals`, `diagrams`, `registers`, `addressing`, `faults` (alanlar: `src/MyG.DriveAssistant.Core/Drives/DriveManual.cs`).
- `terminals`: güç, kumanda ve haberleşme klemenslerinin hepsi; gerilim/akım sınırlarıyla.
- `diagrams`: ana devre, kumanda NPN ve PNP, analog giriş/çıkış, röle, RS-485 (RJ45 pinleri), varsa fren direnci ve emniyet girişi. Şekiller metinde görünmez: satırları klemens açıklamalarından ve metindeki etiketlerden kur, klemens adları `terminals` ile aynı olsun. Metinden kesin çıkmayan bağlantı yazılmaz, `notes`'a "kılavuz sayfa N'deki şekille karşılaştır" eklenir.
- `registers`: komut, izleme ve arıza register'larının hepsi, bit anlamlarıyla. `addressing`: GGnnH kuralı ve bir örnek.
- `faults`: bütün arıza VE uyarı kodları; panel yazısı, numarası, nedenleri, ne yapılacağı.
- En son: `python logs/kilavuz/kapsam.py birlestir me300`; çıktı "tam" olmalı, değilse eksik kalanı tamamla ya da sonuçta açıkça yaz.

## Ortak kurallar
- Yalnız kılavuzda görülen yazılır. Okunamayan ya da belirsiz değer UYDURULMAZ: `notes`'a "Kılavuzdan okunamadı, sayfa N" yazılır.
- Açıklamalar kendi Türkçe cümlelerimizle kısa ve teknik yazılır; kılavuz cümleleri çevrilip kopyalanmaz. Kod, sayı, birim, klemens ve panel yazıları aynen kalır.
- `logs/` git'e girmez; kılavuz metnini `logs/` dışına kopyalama. `src/**/*.cs` ve profil dosyaları değişmez.
- `page` PDF sayfa numarasıdır (`sayfa` komutunun yazdığı numara).
- Hiçbir belgede veya commit metninde Claude/Anthropic adı geçmez.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo` ve `dotnet test --solution MyG.DriveAssistant.slnx --no-build`


## Result (2026-12-28 18:29, sonnet)
Local build: dotnet ok

ME300 için klemens, şekil, register ve arıza verisi eklendi; `birlestir` çıktısı "tam". Veriler yalnız kılavuz metninden çıkarıldı, donanimda dogrulanmadi.
İçerik: 33 klemens, 11 şekil, 60 register ve 89 arıza/uyarı kodu (KPC-CC01 tuş takımı kodları dahil).
Seçimlerim:
- **oH3:** PTC ve PT100 varyantları aynı numarayı taşıdığı için tek kayıtta birleştirildi.
- **Klemensler:** metinde ME300 için `MI1`–`MI5`, tek analog giriş `AVI` ve tek transistör çıkışı `MO1` var. `MI6`/`MI7`, ayrı `ACI`, `MO2` ve `DFM` eklenmedi.
STATUS: SUCCESS
Files changed: `src/MyG.DriveAssistant.Core/Data/manuals/delta/me300.json` (ayrıca git dışında `logs/kilavuz/parca/me300-ek.json` ve üretici betik `_me300ek.py`)
Build/Test: `dotnet build MyG.DriveAssistant.slnx -v q -nologo` 0 hata, 0 uyarı; `dotnet test --solution MyG.DriveAssistant.slnx --no-build` 619/619 başarılı
Remaining:
- Şekiller metinde görünmediği için kılavuzdaki çizimlerle karşılaştırılmalı; her şeklin notunda sayfa numarası var.
- Harici 24 V bağlantısı, `AFM` akım modu, potansiyometre değeri ve RS-485 sonlandırma direnci okunamadı; ilgili notlara yazıldı.
- Kılavuz çelişkisi: sayfa 41 `+24V`'un yalnız STO için olduğunu söylüyor, sayfa 40 ise PNP (source) girişte `+24V` kullanıyor.
- `Pr.09-30` fabrika değeri 1 (6000H~60FFH), ama kılavuz bu yöntemin register'larını vermiyor. Komut yazmadan önce donanımda kontrol edilmeli.
- `birlestir` denetimi 13-02…13-49 kodları için "TABLODA BULUNAMADI" uyarısı veriyor. Bunlar bu görevden önce girilmiş grup 13 parametreleri; dokunmadım, kılavuzdan kontrol edilmeli.
