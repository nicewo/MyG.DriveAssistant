model: sonnet
max_turns: 60

# MS300 kılavuz verisi: bağlantı şekilleri, klemensler, register'lar, arıza kodları

Kılavuz metni `logs/kilavuz/ms300.txt`. Yerler: şekiller ve klemensler: "Wiring" ve klemens bölümleri (yaklaşık bölüm 4-6); register: sayfa 318-326 çevresi (2000H, 2100H, 2200H); arıza kodları: sayfa 391-400 ve hemen öncesindeki uyarı kodları. Sayfa okuma: `python logs/kilavuz/kapsam.py sayfa ms300 <ilk> <son>`; yer bulmak için dosyada ara.
Çıktı: `logs/kilavuz/parca/ms300-ek.json`; içinde `terminals`, `diagrams`, `registers`, `addressing`, `faults` (alanlar: `src/MyG.DriveAssistant.Core/Drives/DriveManual.cs`).
- `terminals`: güç, kumanda ve haberleşme klemenslerinin hepsi; gerilim/akım sınırlarıyla.
- `diagrams`: ana devre, kumanda NPN ve PNP, analog giriş/çıkış, röle, RS-485 (RJ45 pinleri), varsa fren direnci ve emniyet girişi. Şekiller metinde görünmez: satırları klemens açıklamalarından ve metindeki etiketlerden kur, klemens adları `terminals` ile aynı olsun. Metinden kesin çıkmayan bağlantı yazılmaz, `notes`'a "kılavuz sayfa N'deki şekille karşılaştır" eklenir.
- `registers`: komut, izleme ve arıza register'larının hepsi, bit anlamlarıyla. `addressing`: GGnnH kuralı ve bir örnek.
- `faults`: bütün arıza VE uyarı kodları; panel yazısı, numarası, nedenleri, ne yapılacağı.
- En son: `python logs/kilavuz/kapsam.py birlestir ms300`; çıktı "tam" olmalı, değilse eksik kalanı tamamla ya da sonuçta açıkça yaz.

## Ortak kurallar
- Yalnız kılavuzda görülen yazılır. Okunamayan ya da belirsiz değer UYDURULMAZ: `notes`'a "Kılavuzdan okunamadı, sayfa N" yazılır.
- Açıklamalar kendi Türkçe cümlelerimizle kısa ve teknik yazılır; kılavuz cümleleri çevrilip kopyalanmaz. Kod, sayı, birim, klemens ve panel yazıları aynen kalır.
- `logs/` git'e girmez; kılavuz metnini `logs/` dışına kopyalama. `src/**/*.cs` ve profil dosyaları değişmez.
- `page` PDF sayfa numarasıdır (`sayfa` komutunun yazdığı numara).
- Hiçbir belgede veya commit metninde Claude/Anthropic adı geçmez.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo` ve `dotnet test --solution MyG.DriveAssistant.slnx --no-build`
