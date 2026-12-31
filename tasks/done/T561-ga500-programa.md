---
model: haiku
max_turns: 15
---
# Yaskawa GA500 verisini programa yaz

1. `python logs/kilavuz/tablo.py ozet yaskawa-ga500`
2. HATA ve SUPHELI satırlarını kılavuza bakarak düzelt: `python logs/kilavuz/tablo.py sayfa yaskawa-ga500 <n> <n>`; tablolar `logs/kilavuz/tablo/yaskawa-ga500_*.txt` (tamamını açma, `grep -n` ile satırı bul). `kılavuzda geçen, listede olmayan` kodlar 15'ten azsa `yaskawa-ga500_120.txt` dosyasına aynı sütunlarla ekle. En çok 2 tur.
3. `python logs/kilavuz/tablo.py yaz yaskawa-ga500`

Kurallar
- `src/` altındaki JSON elle düzenlenmez, yalnız 3. adım yazar. `tablo.py` değişmez. Şüpheliyi susturmak için değer uydurulmaz.
- YAZILMADI çıkarsa `ozet` çıktısını `logs/kilavuz/tablo/kalan-yaskawa-ga500.md` dosyasına kaydet ve işi öyle bitir; sonuçta "yazılmadı" de.
- Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`


## Result (2027-01-01 01:21, sonnet)
Local build: dotnet ok

GA500 verisi programa yazıldı: 981 parametre, 0 hata, 21 şüpheli. Arayüzde denetlenmedi.
- Tablo dosyalarında, aynı kodun doğru satırı da bulunan 42 bozuk tekrar satırını (açıklaması "-" ya da "okunamadı") sildim. Şüpheli sayısı böylece 63'ten 21'e indi.
- `src/` altındaki `ga500.json` yeni bir dosya ve henüz git'e eklenmedi. Elle düzenlemedim; `yaz` adımı oluşturdu. `tablo.py` değişmedi.
STATUS: SUCCESS
Files changed: `src/MyG.DriveAssistant.Core/Data/manuals/yaskawa/ga500.json` (yeni), `logs/kilavuz/tablo/yaskawa-ga500_*.txt` (42 bozuk tekrar satırı silindi), `logs/kilavuz/tablo/kalan-yaskawa-ga500.md`
Build/Test: `tablo.py ozet yaskawa-ga500` 0 hata, 21 şüpheli; `tablo.py yaz yaskawa-ga500` YAZILDI; `dotnet test --solution MyG.DriveAssistant.slnx` 641/641 başarılı
Remaining: `C3-15` ve `L8-64` eklenmedi (tanımları okunamadı); 21 şüpheli satır duruyor (`A1-02`, `H1-01/02/04/05/06`, `H3-01`, `F7-24`…`F7-41`); donanimda dogrulanmadi
