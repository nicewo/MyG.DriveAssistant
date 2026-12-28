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


## Result (2026-12-28 18:06, sonnet)
Local build: dotnet ok

MS300 ek verisi `logs/kilavuz/parca/ms300-ek.json` dosyasına yazıldı ve birleştirildi; `birlestir ms300` çıktısı "tam". İçerik: 38 klemens, 12 bağlantı şekli, 71 register, 148 arıza ve uyarı kodu. Veri yalnız kılavuz metninden çıkarıldı, donanimda dogrulanmadi.
STATUS: SUCCESS
Files changed: `src/MyG.DriveAssistant.Core/Data/manuals/delta/ms300.json` (birleştirme çıktısı); git'e girmeyenler: `logs/kilavuz/parca/ms300-ek.json`, `logs/kilavuz/parca/_genek.py`
Build/Test: `dotnet build MyG.DriveAssistant.slnx -v q -nologo`: 0 uyarı, 0 hata. `dotnet test --solution MyG.DriveAssistant.slnx --no-build`: 618/618 başarılı
Remaining:
- **Uyarı panel yazıları:** kılavuz metninden yalnız `ANL` okunabildi. Diğer uyarılar `Uyarı <numara>` koduyla girildi ve nedenlerine "Panel yazısı okunamadı" notu eklendi.
- **Şekiller:** metinde görünmüyor, klemens açıklamalarından kuruldu; `notes` içindeki sayfa numaralarıyla PDF'ten karşılaştırılmalı. Harici 24 V beslemeli NPN/PNP bağlantısı, potansiyometre değeri, RS-485 sonlandırma direnci ve MO1/MO2 besleme kutupları metinden çıkmadı.
- **Kılavuz tutarsızlıkları:** 7-9 numaralı aşırı gerilim arızalarında bölüm 14 ile Pr. 06-17 listesi uyuşmuyor; Pr. 06-17 esas alındı. `2206H` adında hız, biriminde kW yazıyor.
- **Register kapsamı:** ayrılmış register'lar ve `6000H` bloğu (Decoding Method 2) listede yok; `addressing` içinde belirtildi.
- **Grup 13:** `birlestir` 13-02…13-49 için "TABLODA BULUNAMADI" uyarısı veriyor. Bu parametreler önceki görevin grup dosyasından geliyor, bu görevde dokunulmadı; kılavuzdan kontrol edilmeli.
- `tasks/T49-kilavuz-ekrani-denetim.md` izlenmeyen dosya olarak duruyor; bu görevde oluşturulmadı.
