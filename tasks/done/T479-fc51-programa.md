---
model: haiku
max_turns: 15
---
# Danfoss FC 51 verisini programa yaz

1. `python logs/kilavuz/tablo.py ozet danfoss-fc51`
2. HATA ve SUPHELI satırlarını kılavuza bakarak düzelt: `python logs/kilavuz/tablo.py sayfa danfoss-fc51 <n> <n>`; tablolar `logs/kilavuz/tablo/danfoss-fc51_*.txt` (tamamını açma, `grep -n` ile satırı bul). `kılavuzda geçen, listede olmayan` kodlar 15'ten azsa `danfoss-fc51_120.txt` dosyasına aynı sütunlarla ekle. En çok 2 tur.
3. `python logs/kilavuz/tablo.py yaz danfoss-fc51`

Kurallar
- `src/` altındaki JSON elle düzenlenmez, yalnız 3. adım yazar. `tablo.py` değişmez. Şüpheliyi susturmak için değer uydurulmaz.
- YAZILMADI çıkarsa `ozet` çıktısını `logs/kilavuz/tablo/kalan-danfoss-fc51.md` dosyasına kaydet ve işi öyle bitir; sonuçta "yazılmadı" de.
- Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`


## Result (2026-12-31 22:02, haiku)
Local build: dotnet ok

Danfoss FC51 verisi programa yazıldı, testler geçti. Hata ve şüpheli satır yoktu, bu yüzden düzeltme turu gerekmedi.
- **Ozet:** 215 parametre, 0 hata, 0 şüpheli. Kılavuzda geçip listede olmayan 5 kod var: `0-20`, `0-99`, `1-99`, `4-20`, `8-12`.
- **Bu 5 kod parametre değil:** Kılavuzda sınır aralığı, birim veya süre olarak geçiyor (örn. `6-00` sınırı `1-99`, `16-10` sınırı `0-99`, `8-12 s` bir uyarı süresi, `4-20 mA` analog giriş aralığı). Bu yüzden `danfoss-fc51_120.txt` dosyasına ekleme yapılmadı. `0-20` için de kılavuzda ayrı bir parametre satırı bulunamadı.
- **Yazma:** `yaz` komutu `YAZILDI fc51.json 215 parametre` döndü. Çıktıdaki eksik uyarıları (5 kod ve "Register adresleri") aynen duruyor; bunlar yukarıdaki nedenlerle değer uydurularak kapatılmadı.
- **Yazılmadı:** Yok, kalan dosya kaydedilmedi.
`git status` yalnızca önceden var olan `src/MyG.DriveAssistant.Core/Data/manuals/danfoss/` klasörünü gösteriyor. JSON çıktısı bu klasörün içinde olduğu için takip edilen bir dosya değişmedi.
Testler: `dotnet test --solution MyG.DriveAssistant.slnx --verbosity quiet` — 641 başarılı, 0 başarısız.
STATUS: SUCCESS
Files changed: src/MyG.DriveAssistant.Core/Data/manuals/danfoss/ (fc51.json, yazıcı çıktısı; git'e takipsiz)
Build/Test: `python logs/kilavuz/tablo.py ozet danfoss-fc51` (0 hata, 0 şüpheli); `python logs/kilavuz/tablo.py yaz danfoss-fc51` (YAZILDI, 215 parametre); `dotnet test --solution MyG.DriveAssistant.slnx --verbosity quiet` (641/641 başarılı)
Remaining: Yazıcı "5 parametre kılavuzda geçiyor, listede yok" ve "Register adresleri" eksiklerini bildiriyor. Beş kodun parametre olmadığı yukarıda doğrulandı; "Register adresleri" bölümü ise bu görevde ele alınmadı.
