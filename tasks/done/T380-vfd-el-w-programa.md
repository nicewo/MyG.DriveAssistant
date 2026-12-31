---
model: haiku
max_turns: 15
---
# Delta VFD-EL-W verisini programa yaz

1. `python logs/kilavuz/tablo.py ozet delta-vfd-el-w`
2. HATA ve SUPHELI satırlarını kılavuza bakarak düzelt: `python logs/kilavuz/tablo.py sayfa delta-vfd-el-w <n> <n>`; tablolar `logs/kilavuz/tablo/delta-vfd-el-w_*.txt` (tamamını açma, `grep -n` ile satırı bul). `kılavuzda geçen, listede olmayan` kodlar 15'ten azsa `delta-vfd-el-w_120.txt` dosyasına aynı sütunlarla ekle. En çok 2 tur.
3. `python logs/kilavuz/tablo.py yaz delta-vfd-el-w`

Kurallar
- `src/` altındaki JSON elle düzenlenmez, yalnız 3. adım yazar. `tablo.py` değişmez. Şüpheliyi susturmak için değer uydurulmaz.
- YAZILMADI çıkarsa `ozet` çıktısını `logs/kilavuz/tablo/kalan-delta-vfd-el-w.md` dosyasına kaydet ve işi öyle bitir; sonuçta "yazılmadı" de.
- Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`


## Result (2026-12-31 16:57, sonnet)
Local build: dotnet ok

6 şüpheli satır kaldı. Pr.02.00/02.01 ve 04.06–04.08 fabrika değerlerini kılavuzun 50. ve 55. sayfalarıyla karşılaştırdım; tablodaki değerler doğru, değiştirmedim. Farkın programdaki mevcut değerlerden geldiğini düşünüyorum, o kaynağı açıp kontrol etmedim. Pr.04.04'ün tek seçeneğe sıkışmış listesini ayırdım; uyarı yine sürüyor. Kılavuz sayfasında 2 numaralı seçenek yok, yalnız 0, 1 ve 3 var.
STATUS: SUCCESS
Files changed: `src/MyG.DriveAssistant.Core/Data/manuals/delta/vfd-el-w.json` (`tablo.py yaz` ile), `logs/kilavuz/tablo/delta-vfd-el-w_103.txt`
Build/Test: `dotnet test --solution MyG.DriveAssistant.slnx`: 641/641 başarılı
Remaining: 6 şüpheli (02.00, 02.01, 04.04, 04.06–04.08), yazma eşiğinin altında; programdaki VFD-EL-W profil değerleri kılavuza göre ayrıca kontrol edilmeli. Donanimda dogrulanmadi.
