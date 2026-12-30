---
model: haiku
max_turns: 18
---
# Fuji FRENIC-Mini C2 verisini programa yaz

1. `python logs/kilavuz/tablo.py ozet fuji-frenic-mini-c2`
2. HATA ve SUPHELI satırlarını kılavuza bakarak düzelt: `python logs/kilavuz/tablo.py sayfa fuji-frenic-mini-c2 <n> <n>`; tablolar `logs/kilavuz/tablo/fuji-frenic-mini-c2_*.txt` (tamamını açma, `grep -n` ile satırı bul). En çok 2 tur.
3. `python logs/kilavuz/tablo.py yaz fuji-frenic-mini-c2`

Kurallar
- `src/` altındaki JSON elle düzenlenmez, yalnız 3. adım yazar. Şüpheliyi susturmak için değer uydurulmaz.
- YAZILMADI çıkarsa `ozet` çıktısını `logs/kilavuz/tablo/kalan-fuji-frenic-mini-c2.md` dosyasına kaydet ve işi öyle bitir; sonuçta "yazılmadı" de.
- Belgede ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`
