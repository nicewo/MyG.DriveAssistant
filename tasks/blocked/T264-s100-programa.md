---
model: haiku
max_turns: 28
---
# LS S100 verisini programa yaz

1. `python logs/kilavuz/tablo.py ozet ls-s100`
2. HATA ve SUPHELI satırlarını kılavuza bakarak düzelt: `python logs/kilavuz/tablo.py sayfa ls-s100 <n> <n>`; tablolar `logs/kilavuz/tablo/ls-s100_*.txt` (tamamını açma, `grep -n` ile satırı bul). En çok 2 tur.
3. `python logs/kilavuz/tablo.py yaz ls-s100`

Kurallar
- `src/` altındaki JSON elle düzenlenmez, yalnız 3. adım yazar. Şüpheliyi susturmak için değer uydurulmaz.
- YAZILMADI çıkarsa `ozet` çıktısını `logs/kilavuz/tablo/kalan-ls-s100.md` dosyasına kaydet ve işi öyle bitir; sonuçta "yazılmadı" de.
- Belgede ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`


## BLOCKED (2026-12-31 02:43)
STATUS: BLOCKED
Files changed: logs/kilavuz/tablo/kalan-ls-s100.md
Build/Test: `python logs/kilavuz/tablo.py yaz ls-s100` → **yazılmadı** (0 hata, 58 şüpheli; sınır 32). `dotnet test --solution MyG.DriveAssistant.slnx` → 640 başarılı, 0 başarısız.
Remaining:
- **Karar gerekiyor:** `tablo.py` parametreyi sayfadaki `0h1xxx` adresinden tanıyor, bu yüzden adresi `-` olan satırlar (ör. sayfa 121, bA-21..bA-35) şüpheli görünüyor. Denetimi adressiz satırları da tanıyacak şekilde genişletmek için ayrı bir görev açılmasını öneriyorum. Tablo satırlarını düzeltmek bu uyarıları kaldırmaz, aynı görevi yeniden çalıştırmak da sonucu değiştirmez.
- In-67 / In-68 için tablo doğru (sayfa 141: `5:BX`, `3:RST`). Programdaki 3 / 4 değerleri yanlış ve veri yazılana kadar öyle kalacak.
- Şüphelilerin hepsi sayfa sayfa karşılaştırılmadı. Cn-73'ün motor gücüne bağlı fabrika değeri (600 / 1200) ve eksik "Register adresleri" bölümü açık.
