---
model: haiku
max_turns: 15
---
# Delta CP2000 verisini programa yaz

1. `python logs/kilavuz/tablo.py ozet delta-cp2000`
2. HATA ve SUPHELI satırlarını kılavuza bakarak düzelt: `python logs/kilavuz/tablo.py sayfa delta-cp2000 <n> <n>`; tablolar `logs/kilavuz/tablo/delta-cp2000_*.txt` (tamamını açma, `grep -n` ile satırı bul). `kılavuzda geçen, listede olmayan` kodlar 15'ten azsa `delta-cp2000_120.txt` dosyasına aynı sütunlarla ekle. En çok 2 tur.
3. `python logs/kilavuz/tablo.py yaz delta-cp2000`

Kurallar
- `src/` altındaki JSON elle düzenlenmez, yalnız 3. adım yazar. `tablo.py` değişmez. Şüpheliyi susturmak için değer uydurulmaz.
- YAZILMADI çıkarsa `ozet` çıktısını `logs/kilavuz/tablo/kalan-delta-cp2000.md` dosyasına kaydet ve işi öyle bitir; sonuçta "yazılmadı" de.
- Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`


## Result (2026-12-31 16:12, sonnet)
Local build: dotnet ok

CP2000 verisi programa yazıldı: `cp2000.json` içinde 481 parametre var, hata yok. Eksik görünen 9 kodu dosyaya eklemedim.
- **12-10..12-14:** Kılavuzda bunlar sayfa altı numarası ("12-10" = 12. bölüm, 10. sayfa) veya şema numarası ("Diagram 12-10"…"12-14") olarak geçiyor. 12 grubu özeti 12-08'de bitiyor.
- **08-25, 08-29, 08-30, 08-34:** Gördüğüm yerlerde yalnız 13. bölümün örnek uygulama tablolarında "Reserved" olarak geçiyorlar (sayfa 363, 365, 367). 08 grubu özetinde yoklar. Ayrılmış parametreler programda ayarlanabilir görünmesin diye eklemedim.
- **06-00 şüphesi:** Yanlış pozitif. Önceki denemede kılavuzdaki fabrika değerinin satıra bölündüğü, 400.0 değerinin doğru olduğu görülmüştü.
`cp2000.json` henüz git'te izlenmiyor; commit etmedim. Parametreler donanimda dogrulanmadi.
STATUS: SUCCESS
Files changed: src/MyG.DriveAssistant.Core/Data/manuals/delta/cp2000.json (`tablo.py yaz` ile önceki denemede yazıldı, untracked)
Build/Test: `python logs/kilavuz/tablo.py ozet delta-cp2000` → 481 parametre, 0 hata, 1 şüpheli; `dotnet test --solution MyG.DriveAssistant.slnx -v q` → 641/641 başarılı
Remaining: `ozet` 9 eksik kod ve 06-00 şüphesini göstermeye devam edecek (yukarıdaki nedenlerle yanlış pozitif sayıldı; `tablo.py` değiştirilmedi); donanimda dogrulanmadi
