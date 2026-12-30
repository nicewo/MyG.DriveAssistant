---
model: haiku
max_turns: 18
---
# Siemens V20 verisini programa yaz

1. `python logs/kilavuz/tablo.py ozet siemens-v20`
2. HATA ve SUPHELI satırlarını kılavuza bakarak düzelt: `python logs/kilavuz/tablo.py sayfa siemens-v20 <n> <n>`; tablolar `logs/kilavuz/tablo/siemens-v20_*.txt` (tamamını açma, `grep -n` ile satırı bul). En çok 2 tur.
3. `python logs/kilavuz/tablo.py yaz siemens-v20`

Kurallar
- `src/` altındaki JSON elle düzenlenmez, yalnız 3. adım yazar. Şüpheliyi susturmak için değer uydurulmaz.
- YAZILMADI çıkarsa `ozet` çıktısını `logs/kilavuz/tablo/kalan-siemens-v20.md` dosyasına kaydet ve işi öyle bitir; sonuçta "yazılmadı" de.
- Belgede ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`
