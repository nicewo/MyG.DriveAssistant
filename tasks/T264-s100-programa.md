---
model: haiku
max_turns: 18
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
