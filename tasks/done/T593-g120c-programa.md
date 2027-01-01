---
model: haiku
max_turns: 15
---
# Siemens G120C verisini programa yaz

1. `python logs/kilavuz/tablo.py ozet siemens-g120c`
2. HATA ve SUPHELI satırlarını kılavuza bakarak düzelt: `python logs/kilavuz/tablo.py sayfa siemens-g120c <n> <n>`; tablolar `logs/kilavuz/tablo/siemens-g120c_*.txt` (tamamını açma, `grep -n` ile satırı bul). `kılavuzda geçen, listede olmayan` kodlar 15'ten azsa `siemens-g120c_120.txt` dosyasına aynı sütunlarla ekle. En çok 2 tur.
3. `python logs/kilavuz/tablo.py yaz siemens-g120c`

Kurallar
- `src/` altındaki JSON elle düzenlenmez, yalnız 3. adım yazar. `tablo.py` değişmez. Şüpheliyi susturmak için değer uydurulmaz.
- YAZILMADI çıkarsa `ozet` çıktısını `logs/kilavuz/tablo/kalan-siemens-g120c.md` dosyasına kaydet ve işi öyle bitir; sonuçta "yazılmadı" de.
- Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`


## Result (2027-01-01 12:08, sonnet)
Local build: dotnet ok

G120C verisi programa yazıldı: `g120c.json`, 1015 parametre, 0 hata, 641 testin tamamı geçti.
- **Şüpheliler:** 5 satır duruyor, değer uydurmadım.
  - `p2020` ve `p2021`: fabrika değeri protokole bağlı. USS'te 8 ve 0, program ise Modbus değerleri olan 7 ve 1'i kullanıyor.
  - `p0730`: tablodaki seçenekler 98. sayfayla uyuşuyor. Programın kullandığı hangi seçeneğin eksik olduğunu belirleyemedim.
  - `p8542`: denetim 8540 değerini 310. sayfada bulamıyor. Tabloda `[n] 8540.n` yazıyor, bu satırın sayfasını açıp kontrol etmedim.
  - `Fren direnci PE`: bağlantı şeklinde var, klemens tablosunda yok.
- **Test değişikliği:** `Opens_with_selected_drive_and_says_the_list_is_basic`, G120C'nin tam listesi olmadığını varsayıyordu. Aynı davranışı artık `siemens-g120-cu240e2` ile sınıyor.
STATUS: SUCCESS
Files changed: `src/MyG.DriveAssistant.Core/Data/manuals/siemens/g120c.json` (yeni, `tablo.py yaz` ile), `tests/MyG.DriveAssistant.Core.Tests/ManualViewModelTests.cs`
Build/Test: `python logs/kilavuz/tablo.py yaz siemens-g120c` → YAZILDI; `dotnet test --solution MyG.DriveAssistant.slnx` → 641/641 başarılı
Remaining: 44 parametre listede yok (15 sınırının üstünde olduğu için eklenmedi); register adresleri eksik; 5 şüpheli satır
