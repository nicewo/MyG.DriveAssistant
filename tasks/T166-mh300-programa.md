---
model: haiku
max_turns: 18
---
# Delta MH300 verisini programa yaz

1. `python logs/kilavuz/tablo.py ozet delta-mh300`
2. HATA ve SUPHELI satırlarını kılavuza bakarak düzelt: `python logs/kilavuz/tablo.py sayfa delta-mh300 <n> <n>`; tablolar `logs/kilavuz/tablo/delta-mh300_*.txt` (tamamını açma, `grep -n` ile satırı bul). En çok 2 tur.
3. `python logs/kilavuz/tablo.py yaz delta-mh300`

Kurallar
- `src/` altındaki JSON elle düzenlenmez, yalnız 3. adım yazar. Şüpheliyi susturmak için değer uydurulmaz.
- Bağlantı şekilleri bu işin dışında; "eksik: Bağlantı şekilleri" normaldir.
- YAZILMADI çıkarsa `ozet` çıktısını `logs/kilavuz/tablo/kalan-delta-mh300.md` dosyasına kaydet ve işi öyle bitir; sonuçta "yazılmadı" de.
- Belgede ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`
