---
model: haiku
max_turns: 15
---
# Yaskawa V1000 verisini programa yaz

1. `python logs/kilavuz/tablo.py ozet yaskawa-v1000`
2. HATA ve SUPHELI satırlarını kılavuza bakarak düzelt: `python logs/kilavuz/tablo.py sayfa yaskawa-v1000 <n> <n>`; tablolar `logs/kilavuz/tablo/yaskawa-v1000_*.txt` (tamamını açma, `grep -n` ile satırı bul). `kılavuzda geçen, listede olmayan` kodlar 15'ten azsa `yaskawa-v1000_120.txt` dosyasına aynı sütunlarla ekle. En çok 2 tur.
3. `python logs/kilavuz/tablo.py yaz yaskawa-v1000`

Kurallar
- `src/` altındaki JSON elle düzenlenmez, yalnız 3. adım yazar. `tablo.py` değişmez. Şüpheliyi susturmak için değer uydurulmaz.
- YAZILMADI çıkarsa `ozet` çıktısını `logs/kilavuz/tablo/kalan-yaskawa-v1000.md` dosyasına kaydet ve işi öyle bitir; sonuçta "yazılmadı" de.
- Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`


## Result (2026-12-31 23:52, opus)
Local build: dotnet ok

V1000 verisi programa yazıldı: 587 parametre, 0 hata, 5 şüpheli (yazma sınırının altında).
- **Şüpheliler (H1-01, H1-02, H1-04, H1-05, H1-06):** Tablo ve kılavuz seçenekleri onaltılık, program ondalık yazıyor (örneğin 14 = 20, F = 15, 40 = 64). Denetim ikisini metin olarak karşılaştırdığı için uyarı veriyor. Tabloyu değiştirmedim.
- **A1-00:** Listeye eklemedim. Kılavuzda yalnız atıf olarak geçiyor, parametre tablosunda satırı yok. Bu yüzden dosyada "1 parametre kılavuzda geçiyor, listede yok" notu duruyor ve veri tam olarak işaretlenmiyor.
STATUS: SUCCESS
Files changed: src/MyG.DriveAssistant.Core/Data/manuals/yaskawa/v1000.json (`tablo.py yaz` ile üretildi)
Build/Test: `dotnet test --solution MyG.DriveAssistant.slnx` → 641 başarılı, 0 başarısız
Remaining: A1-00 kılavuzda tanımsız; 5 H1-0x uyarısı onaltılık/ondalık gösterim farkı; veriler donanimda dogrulanmadi
