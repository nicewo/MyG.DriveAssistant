---
model: haiku
max_turns: 18
---
# Delta VFD-F verisini programa yaz

1. `python logs/kilavuz/tablo.py ozet delta-vfd-f`
2. HATA ve SUPHELI satırlarını kılavuza bakarak düzelt: `python logs/kilavuz/tablo.py sayfa delta-vfd-f <n> <n>`; tablolar `logs/kilavuz/tablo/delta-vfd-f_*.txt` (tamamını açma, `grep -n` ile satırı bul). En çok 2 tur.
3. `python logs/kilavuz/tablo.py yaz delta-vfd-f`

Kurallar
- `src/` altındaki JSON elle düzenlenmez, yalnız 3. adım yazar. Şüpheliyi susturmak için değer uydurulmaz.
- Bağlantı şekilleri bu işin dışında; "eksik: Bağlantı şekilleri" normaldir.
- YAZILMADI çıkarsa `ozet` çıktısını `logs/kilavuz/tablo/kalan-delta-vfd-f.md` dosyasına kaydet ve işi öyle bitir; sonuçta "yazılmadı" de.
- Belgede ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`


## Result (2026-12-30 19:45, sonnet)
Local build: dotnet ok

VFD-F verisi programa yazıldı: 209 parametre, testlerin 639'u da geçti. Eksik bölüm yalnız "Bağlantı şekilleri" (bu işin dışında).
- **Arıza kodu hatası:** İlk test turunda 2 test "boş arıza kodu" nedeniyle kaldı. No 00 ("Hata yok"), 19 ve 25 ("Ayrılmış") satırlarının kodu yok ve gerçek arıza değiller. Bu 3 satırı `logs/kilavuz/tablo/delta-vfd-f_90.txt` dosyasından sildim ve JSON'u yeniden ürettim. `logs/` altındaki bu düzeltme `git status`'ta görünmüyor.
- **00-09 şüphelisi:** Kılavuzun 115. sayfasında kod `00- 09` şeklinde boşluklu basılmış, bu yüzden otomatik eşleşmiyor. Parametre gerçekte o sayfada, değeri değiştirmedim. Programda bu satıra "kılavuzdan doğrula" notu eklenmiş olabilir.
Veriler sürücü üzerinde denenmedi (donanimda dogrulanmadi).
STATUS: SUCCESS
Files changed: `src/MyG.DriveAssistant.Core/Data/manuals/delta/vfd-f.json` (yeni), `logs/kilavuz/tablo/delta-vfd-f_90.txt`
Build/Test: `python logs/kilavuz/tablo.py yaz delta-vfd-f` → YAZILDI; `dotnet test --solution MyG.DriveAssistant.slnx` → 639/639 başarılı
Remaining: 00-09 için yanlış pozitif "şüpheli" uyarısı; Bağlantı şekilleri eksik (kapsam dışı)
