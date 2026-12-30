---
model: haiku
max_turns: 18
---
# Delta C2000 verisini programa yaz

1. `python logs/kilavuz/tablo.py ozet delta-c2000`
2. HATA ve SUPHELI satırlarını kılavuza bakarak düzelt: `python logs/kilavuz/tablo.py sayfa delta-c2000 <n> <n>`; tablolar `logs/kilavuz/tablo/delta-c2000_*.txt` (tamamını açma, `grep -n` ile satırı bul). En çok 2 tur.
3. `python logs/kilavuz/tablo.py yaz delta-c2000`

Kurallar
- `src/` altındaki JSON elle düzenlenmez, yalnız 3. adım yazar. Şüpheliyi susturmak için değer uydurulmaz.
- Bağlantı şekilleri bu işin dışında; "eksik: Bağlantı şekilleri" normaldir.
- YAZILMADI çıkarsa `ozet` çıktısını `logs/kilavuz/tablo/kalan-delta-c2000.md` dosyasına kaydet ve işi öyle bitir; sonuçta "yazılmadı" de.
- Belgede ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`


## Result (2026-12-30 18:48, haiku)
Local build: dotnet ok

Ozet çıktısında HATA ve ŞÜPHELİ satırı yoktu, bu yüzden 2. adım atlandı. Kılavuza bakılacak düzeltme kalmadı.
Yazma adımı (`yaz delta-c2000`) c2000.json dosyasını 542 parametreyle yazdı. Verify komutu 639 testin tamamının geçtiğini gösterdi.
Açık kalan: "2 parametre kılavuzda geçiyor, listede yok". Bu bir HATA ya da ŞÜPHELİ satırı değil, bu yüzden görevde düzeltilmesi istenmedi ve dokunulmadı. "Bağlantı şekilleri" eksikliği de görevin beklediği normal durum.
STATUS: SUCCESS
Files changed: c2000.json (`yaz` adımı tarafından, `src/` altında; elle düzenlenmedi)
Build/Test: `python logs/kilavuz/tablo.py ozet delta-c2000` (542 parametre, 0 hata, 0 şüpheli); `python logs/kilavuz/tablo.py yaz delta-c2000` (YAZILDI); `dotnet test --solution MyG.DriveAssistant.slnx --verbosity quiet` (639 başarılı, 0 başarısız)
Remaining: kılavuzda geçen ama listede olmayan 2 parametre; Bağlantı şekilleri (beklenen eksik)
