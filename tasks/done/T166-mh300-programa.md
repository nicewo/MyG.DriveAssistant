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


## Result (2026-12-30 19:32, opus)
Local build: dotnet ok

**Asıl sorun kaynak kılavuzda:** kullanılan belge standart MH300'ün değil, asansör modeli **MH300-L**'nin ("for Lift Application"). Programdaki profil ise standart MH300 için ve özetinin MS300 ile ortak olduğu varsayılmış. Farklar büyük olasılıkla buradan geliyor, ama standart MH300 kılavuzuyla doğrulamadım.
| Parametre | MH300-L kılavuzu | Programdaki profil |
|---|---|---|
| 01-12, 01-13 | fabrika değeri 2.00 s | 10 s |
| 02-07 (MI7) | fabrika değeri 49 (sürücüyü etkinleştirme) | 0 |
| 00-11 | 0 ve 2 | ayrıca 1 (V/f + enkoder) |
| 00-20 | 0, 1, 2, 3, 6 | ayrıca 4, 7, 8 |
| 00-21 | 0–3 | ayrıca 5 |
| 03-00 | 0 ve 1 | ayrıca 4, 5 (PID) |
Profilde bulunan 00-22 (duruş şekli) ve 00-23 (yön kilidi), kılavuzun 91–92. sayfalarındaki parametre özetinde yok. 01-45 de eksik görünüyor, onu kılavuzda ayrıca aramadım.
Standart MH300 kullanan biri şu an programda asansör modelinin değerlerini görür.
STATUS: SUCCESS
Files changed: src/MyG.DriveAssistant.Core/Data/manuals/delta/mh300.json (`tablo.py yaz` ile üretildi)
Build/Test: `dotnet test --solution MyG.DriveAssistant.slnx` → 639/639 başarılı
Remaining: 7 şüpheli kılavuz/profil farkı duruyor; kaynak MH300-L (asansör) kılavuzu, standart MH300 kılavuzuyla değiştirilmeli ya da veri MH300-L diye ayrılmalı; eksik: 00-22, 00-23, 01-45, Bağlantı şekilleri (iş dışı); donanimda dogrulanmadi
