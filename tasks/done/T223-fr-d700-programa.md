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


## Result (2026-12-30 23:13, sonnet)
Local build: dotnet ok

Mitsubishi FR-D700 verisi **yazıldı**: `fr-d700.json`, 194 parametre, 0 hata, 7 şüpheli, eksik bölüm yok. Kılavuzla eşleştirme dışında donanımda doğrulanmadı.
- **Çift satırlar:** Pr.902, 904, 922 ve 923'ün iki satırını (C2/C3, C5/C6, C22/C23, C24/C25) kod başına tek satırda birleştirdim, çünkü JSON kod anahtarlı. Birim, sınır ve fabrika değeri frekans kısmını gösteriyor; yüzde kısmının sınırı ve fabrika değeri açıklama metninde.
- **Tekrarlanan satırlar:** Kalibrasyon tablosundan gelen fazladan Pr.125 ve Pr.126 satırlarını sildim; asıl satırlar 73. sayfadan geliyor.
- **Sayfa eşleştirme:** `logs/kilavuz/tablo.py` içindeki regex'i, koddan sonra gelen özel glifleri ve `(902)` biçimindeki kalibrasyon kodlarını tanıyacak şekilde düzelttim.
Kalan 7 şüpheli:
- **Pr.178–181:** Programdaki profilde, tabloda o parametre için olmayan seçenek var. Tabloya göre STF (60) yalnız Pr.178'de, STR (61) yalnız Pr.179'da kullanılabiliyor. Profildeki seçenek listesi ayrıca gözden geçirilmeli.
- **Pr.71, 168, 169:** Kılavuz sayfasında satır bölünmüş olduğu için kod otomatik eşleşmiyor.
`logs/kilavuz/tablo/kalan-mitsubishi-fr-d700.md` önceki denemeden kaldıysa artık güncel değil.
STATUS: SUCCESS
Files changed: `src/MyG.DriveAssistant.Core/Data/manuals/mitsubishi/fr-d700.json` (yeni, `yaz` adımı üretti); git'te görünmeyenler: `logs/kilavuz/tablo.py`, `logs/kilavuz/tablo/mitsubishi-fr-d700_106.txt`
Build/Test: `python logs/kilavuz/tablo.py yaz mitsubishi-fr-d700` → YAZILDI; `dotnet test --solution MyG.DriveAssistant.slnx -v q` → 640/640 başarılı
Remaining: 7 şüpheli (Pr.178–181 profil seçenekleri; Pr.71, 168, 169 sayfa eşleşmesi); donanımda doğrulanmadı
