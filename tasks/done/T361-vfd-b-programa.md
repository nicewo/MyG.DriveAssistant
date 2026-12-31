---
model: haiku
max_turns: 15
---
# Delta VFD-B verisini programa yaz

1. `python logs/kilavuz/tablo.py ozet delta-vfd-b`
2. HATA ve SUPHELI satırlarını kılavuza bakarak düzelt: `python logs/kilavuz/tablo.py sayfa delta-vfd-b <n> <n>`; tablolar `logs/kilavuz/tablo/delta-vfd-b_*.txt` (tamamını açma, `grep -n` ile satırı bul). `kılavuzda geçen, listede olmayan` kodlar 15'ten azsa `delta-vfd-b_120.txt` dosyasına aynı sütunlarla ekle. En çok 2 tur.
3. `python logs/kilavuz/tablo.py yaz delta-vfd-b`

Kurallar
- `src/` altındaki JSON elle düzenlenmez, yalnız 3. adım yazar. `tablo.py` değişmez. Şüpheliyi susturmak için değer uydurulmaz.
- YAZILMADI çıkarsa `ozet` çıktısını `logs/kilavuz/tablo/kalan-delta-vfd-b.md` dosyasına kaydet ve işi öyle bitir; sonuçta "yazılmadı" de.
- Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`


## Result (2026-12-31 16:25, haiku)
Local build: dotnet ok

Delta VFD-B verisi `yaz` ile programa yazıldı ve testler geçti. Önceki denemeden kalan bir değişiklik yoktu (`git diff --stat` boştu, yalnız `vfd-b.json` untracked duruyordu).
- **ozet (başlangıç):** 218 parametre, 0 hata, 1 şüpheli, 1 eksik kod (`10-18`).
- **Şüpheli 06-06:** Tablodaki `02` kılavuzun 69. sayfasıyla birebir uyuşuyor (Factory Setting 02, "02: Disabled"). Program tarafındaki `0` yanlıştı. Yazımdan sonra JSON'da `06-06` varsayılanı `02`. Tablo düzeltmesi gerekmedi.
- **Eksik 10-18:** Kılavuzda geçen bu "kod" bir parametre değil. 43 ve 44. sayfalardaki `10-18 AWG` kablo kesiti ifadesi (44. sayfada doğrulandı). VFD-B'nin 10. grubu 10-00 ile 10-16 arasında biter (sayfa 105). Bu yüzden `delta-vfd-b_120.txt` dosyasına satır eklemedim. Kuralın harfi "15'ten az ise ekle" diyor, ama burada eklemek uydurma bir parametre olurdu.
- **yaz:** `YAZILDI vfd-b.json 218 parametre; eksik: ['1 parametre kılavuzda geçiyor, listede yok']`. Kalan tek eksik, yukarıdaki kablo kesiti yanlış eşleşmesi. Yazım hatası olmadığı için `kalan-delta-vfd-b.md` oluşturulmadı.
- **Hardware:** Donanımda doğrulanmadı.
STATUS: SUCCESS
Files changed: src/MyG.DriveAssistant.Core/Data/manuals/delta/vfd-b.json (yaz ile üretildi, untracked, commit edilmedi)
Build/Test: `python logs/kilavuz/tablo.py ozet delta-vfd-b`, `python logs/kilavuz/tablo.py sayfa delta-vfd-b 44 44`, `python logs/kilavuz/tablo.py ara delta-vfd-b 10-18`, `python logs/kilavuz/tablo.py yaz delta-vfd-b` (YAZILDI), `dotnet test --solution MyG.DriveAssistant.slnx --verbosity quiet` (641 başarılı, 0 başarısız)
Remaining: `10-18` eşleşmesi kablo kesiti metnine ait; tablo.py'nin "kılavuzda geçen" tespitinde yanlış pozitif olarak kalıyor (tablo.py değiştirilmedi). Yazım tek eksik olarak bunu raporluyor.
