---
model: haiku
max_turns: 18
---
# INVT GD200A verisini programa yaz

1. `python logs/kilavuz/tablo.py ozet invt-gd200a`
2. HATA ve SUPHELI satırlarını kılavuza bakarak düzelt: `python logs/kilavuz/tablo.py sayfa invt-gd200a <n> <n>`; tablolar `logs/kilavuz/tablo/invt-gd200a_*.txt` (tamamını açma, `grep -n` ile satırı bul). En çok 2 tur.
3. `python logs/kilavuz/tablo.py yaz invt-gd200a`

Kurallar
- `src/` altındaki JSON elle düzenlenmez, yalnız 3. adım yazar. Şüpheliyi susturmak için değer uydurulmaz.
- Bağlantı şekilleri bu işin dışında; "eksik: Bağlantı şekilleri" normaldir.
- YAZILMADI çıkarsa `ozet` çıktısını `logs/kilavuz/tablo/kalan-invt-gd200a.md` dosyasına kaydet ve işi öyle bitir; sonuçta "yazılmadı" de.
- Belgede ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`
