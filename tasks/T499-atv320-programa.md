---
model: haiku
max_turns: 15
---
# Schneider ATV320 verisini programa yaz

1. `python logs/kilavuz/tablo.py ozet schneider-atv320`
2. HATA ve SUPHELI satırlarını kılavuza bakarak düzelt: `python logs/kilavuz/tablo.py sayfa schneider-atv320 <n> <n>`; tablolar `logs/kilavuz/tablo/schneider-atv320_*.txt` (tamamını açma, `grep -n` ile satırı bul). `kılavuzda geçen, listede olmayan` kodlar 15'ten azsa `schneider-atv320_120.txt` dosyasına aynı sütunlarla ekle. En çok 2 tur.
3. `python logs/kilavuz/tablo.py yaz schneider-atv320`

Kurallar
- `src/` altındaki JSON elle düzenlenmez, yalnız 3. adım yazar. `tablo.py` değişmez. Şüpheliyi susturmak için değer uydurulmaz.
- YAZILMADI çıkarsa `ozet` çıktısını `logs/kilavuz/tablo/kalan-schneider-atv320.md` dosyasına kaydet ve işi öyle bitir; sonuçta "yazılmadı" de.
- Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`
