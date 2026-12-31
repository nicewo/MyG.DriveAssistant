---
model: haiku
max_turns: 15
---
# Delta CFP2000 verisini programa yaz

1. `python logs/kilavuz/tablo.py ozet delta-cfp2000`
2. HATA ve SUPHELI satırlarını kılavuza bakarak düzelt: `python logs/kilavuz/tablo.py sayfa delta-cfp2000 <n> <n>`; tablolar `logs/kilavuz/tablo/delta-cfp2000_*.txt` (tamamını açma, `grep -n` ile satırı bul). `kılavuzda geçen, listede olmayan` kodlar 15'ten azsa `delta-cfp2000_120.txt` dosyasına aynı sütunlarla ekle. En çok 2 tur.
3. `python logs/kilavuz/tablo.py yaz delta-cfp2000`

Kurallar
- `src/` altındaki JSON elle düzenlenmez, yalnız 3. adım yazar. `tablo.py` değişmez. Şüpheliyi susturmak için değer uydurulmaz.
- YAZILMADI çıkarsa `ozet` çıktısını `logs/kilavuz/tablo/kalan-delta-cfp2000.md` dosyasına kaydet ve işi öyle bitir; sonuçta "yazılmadı" de.
- Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`


## Result (2026-12-31 18:40, sonnet)
Local build: dotnet ok

`cfp2000.json` önceki denemede `yaz` adımıyla yazılmıştı (480 parametre, 0 hata). `ozet` çıktısındaki eksikler için `_120.txt` eklemedim; hiçbiri ayrı bir parametre satırı olarak eklenecek durumda değil:
- **00-10, 02-16, 02-17, 07-72:** Baktığım yerlerde yalnız metin içi atıf olarak geçiyorlar (ör. "Control Mode (P00-10)"). Ad, sınır ve fabrika değeri veren bir satır bulamadım.
- **10-10, 12-10, 12-12, 12-14:** 12-xx olanlar şema numarası. 10-10 da sayfa 159'da tek başına duran bir numara; parametre tanımı yok.
- **13-01, 13-99:** `13-01~13-99` aralık satırının uçları (sayfa 221). Bu satır tabloda zaten var.
Üç şüpheli kayıt açık kaldı; susturmak için değer uydurmadım:
- **03-00:** Sayfa 200'den çıkan tabloda yalnız 0 ve 1 seçenekleri var, program ise tabloda olmayan bir seçenek kullanıyor.
- **09-04:** Tabloda 1-17 arası seçenekler var, programda kullanılan bir seçenek bunların arasında yok.
- **13-01~13-99:** Aralık kodu sayfada bu yazımla geçmiyor.
STATUS: SUCCESS
Files changed: src/MyG.DriveAssistant.Core/Data/manuals/delta/cfp2000.json (önceki denemede `tablo.py yaz` ile oluşturuldu)
Build/Test: `dotnet test --solution MyG.DriveAssistant.slnx` → 641/641 başarılı; `tablo.py ozet delta-cfp2000` → 480 parametre, 0 hata, 3 şüpheli
Remaining: 03-00 ve 09-04 seçenek uyuşmazlığı ve 13-01~13-99 sayfa eşleşmesi çözülmedi; `ozet` 10 kodu hâlâ "listede yok" diye gösteriyor
