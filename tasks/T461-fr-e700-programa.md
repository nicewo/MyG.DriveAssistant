---
model: haiku
max_turns: 15
---
# Mitsubishi FR-E700 verisini programa yaz

1. `python logs/kilavuz/tablo.py ozet mitsubishi-fr-e700`
2. HATA ve SUPHELI satırlarını kılavuza bakarak düzelt: `python logs/kilavuz/tablo.py sayfa mitsubishi-fr-e700 <n> <n>`; tablolar `logs/kilavuz/tablo/mitsubishi-fr-e700_*.txt` (tamamını açma, `grep -n` ile satırı bul). `kılavuzda geçen, listede olmayan` kodlar 15'ten azsa `mitsubishi-fr-e700_120.txt` dosyasına aynı sütunlarla ekle. En çok 2 tur.
3. `python logs/kilavuz/tablo.py yaz mitsubishi-fr-e700`

Kurallar
- `src/` altındaki JSON elle düzenlenmez, yalnız 3. adım yazar. `tablo.py` değişmez. Şüpheliyi susturmak için değer uydurulmaz.
- YAZILMADI çıkarsa `ozet` çıktısını `logs/kilavuz/tablo/kalan-mitsubishi-fr-e700.md` dosyasına kaydet ve işi öyle bitir; sonuçta "yazılmadı" de.
- Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`
