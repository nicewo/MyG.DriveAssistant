---
model: haiku
max_turns: 28
---
# Mitsubishi FR-D700 verisini programa yaz

1. `python logs/kilavuz/tablo.py ozet mitsubishi-fr-d700`
2. HATA ve SUPHELI satırlarını kılavuza bakarak düzelt: `python logs/kilavuz/tablo.py sayfa mitsubishi-fr-d700 <n> <n>`; tablolar `logs/kilavuz/tablo/mitsubishi-fr-d700_*.txt` (tamamını açma, `grep -n` ile satırı bul). En çok 2 tur.
3. `python logs/kilavuz/tablo.py yaz mitsubishi-fr-d700`

Kurallar
- `src/` altındaki JSON elle düzenlenmez, yalnız 3. adım yazar. Şüpheliyi susturmak için değer uydurulmaz.
- YAZILMADI çıkarsa `ozet` çıktısını `logs/kilavuz/tablo/kalan-mitsubishi-fr-d700.md` dosyasına kaydet ve işi öyle bitir; sonuçta "yazılmadı" de.
- Belgede ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`
