---
model: haiku
max_turns: 15
---
# Siemens G120 CU240E-2 verisini programa yaz

1. `python logs/kilavuz/tablo.py ozet siemens-g120-cu240e2`
2. HATA ve SUPHELI satırlarını kılavuza bakarak düzelt: `python logs/kilavuz/tablo.py sayfa siemens-g120-cu240e2 <n> <n>`; tablolar `logs/kilavuz/tablo/siemens-g120-cu240e2_*.txt` (tamamını açma, `grep -n` ile satırı bul). `kılavuzda geçen, listede olmayan` kodlar 15'ten azsa `siemens-g120-cu240e2_120.txt` dosyasına aynı sütunlarla ekle. En çok 2 tur.
3. `python logs/kilavuz/tablo.py yaz siemens-g120-cu240e2`

Kurallar
- `src/` altındaki JSON elle düzenlenmez, yalnız 3. adım yazar. `tablo.py` değişmez. Şüpheliyi susturmak için değer uydurulmaz.
- YAZILMADI çıkarsa `ozet` çıktısını `logs/kilavuz/tablo/kalan-siemens-g120-cu240e2.md` dosyasına kaydet ve işi öyle bitir; sonuçta "yazılmadı" de.
- Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`
