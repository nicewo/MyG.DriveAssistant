---
model: haiku
max_turns: 28
---
# LS G100 verisini programa yaz

1. `python logs/kilavuz/tablo.py ozet ls-g100`
2. HATA ve SUPHELI satırlarını kılavuza bakarak düzelt: `python logs/kilavuz/tablo.py sayfa ls-g100 <n> <n>`; tablolar `logs/kilavuz/tablo/ls-g100_*.txt` (tamamını açma, `grep -n` ile satırı bul). En çok 2 tur.
3. `python logs/kilavuz/tablo.py yaz ls-g100`

Kurallar
- `src/` altındaki JSON elle düzenlenmez, yalnız 3. adım yazar. Şüpheliyi susturmak için değer uydurulmaz.
- YAZILMADI çıkarsa `ozet` çıktısını `logs/kilavuz/tablo/kalan-ls-g100.md` dosyasına kaydet ve işi öyle bitir; sonuçta "yazılmadı" de.
- Belgede ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`


## Result (2026-12-30 23:59, sonnet)
Local build: dotnet ok

LS G100 verisi programa yazıldı: 398 parametre, 0 hata, eksik bölüm yok. Önceki 8 şüpheliden 1'i kaldı.
- **Klemens adları:** `P1–P5`, `A1/C1/B1`, `A2/C2`, `S+/S-`, `R/S/T` ve `U/V/W` birleşik satırlarını tek tek ayırdım.
- **B1 çakışması:** Fren direnci `B1`/`B2` satırlarını "güç" bölümüne ekledim; röle `B1` "kumanda" bölümünde kaldı. Bunu seçtim çünkü doğrulayıcı aynı klemens adının yinelenmesine izin veriyor ve iki açıklama da karışmamaları için birbirinden ayrılıyor.
- **CM-70:** Açıklamayı sayfa 228'deki `0322H` / `CM.70–CM.77` bilgisine dayanarak yazdım.
- **Cn-73:** Yanlış alarm. Kılavuzda fabrika değeri 600'e dipnot numarası yapışık, o yüzden tabloyu değiştirmedim.
Klemens şekilleri ve sürücü bağlantıları donanimda dogrulanmadi.
STATUS: SUCCESS
Files changed: `logs/kilavuz/tablo/ls-g100_90.txt`, `logs/kilavuz/tablo/ls-g100_104.txt`, `src/MyG.DriveAssistant.Core/Data/manuals/ls/g100.json` (`yaz` ile üretildi, untracked)
Build/Test: `python logs/kilavuz/tablo.py yaz ls-g100` (YAZILDI); `python logs/kilavuz/tablo.py ozet ls-g100` (0 hata, 1 şüpheli); `dotnet test --solution MyG.DriveAssistant.slnx -v q` (640 başarılı, 0 başarısız)
Remaining: Cn-73 uyarısı `ozet` çıktısında görünmeye devam ediyor (yanlış alarm).
