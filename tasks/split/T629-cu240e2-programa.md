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


## BLOCKED (2027-01-01 13:36)
CU240E-2 verisi programa **yazılmadı**. Yazma adımı `YAZILMADI: 5 hata, 3 şüpheli` ile çıktı ve `src/` değişmedi. Görevin bu durum için istediği `kalan-siemens-g120-cu240e2.md` dosyası zaten vardı ve `ozet` çıktısıyla aynı.
Devam etmek için şu kararlar gerekiyor:
1. **p0500, p1802, p1803:** Kılavuz bu parametreleri güç birimine göre (PM230, PM240, PM250-PM260) farklı sınır ve fabrika değeriyle veriyor. Program ise her parametre için tek satır bekliyor. CU240E-2 hangi PM modülüyle gösterilecek?
2. **p2020, p2021:** Fabrika değeri protokole göre değişiyor (USS: 8 ve 0, MODBUS: 7 ve 1). Varsayılan hangisi olacak?
3. **RS-485 şekli:** "Master hattı (pin 2 karşılığı)" klemens tablosunda yok. Şekil ve klemens eşlemesi kontrol edilmedi.
4. **Eksik kodlar:** 17 kod ile `p2031` bölümü listede yok. Sayı 15'ten az olmadığı için görev kuralı gereği ekleme yapılmadı.
STATUS: BLOCKED
Files changed: none
Build/Test: `python logs/kilavuz/tablo.py ozet siemens-g120-cu240e2` → 5 hata, 3 şüpheli; `python logs/kilavuz/tablo.py yaz siemens-g120-cu240e2` → YAZILMADI (exit 1); `dotnet test --solution MyG.DriveAssistant.slnx -v q --nologo` → 641 başarılı, 0 başarısız
Remaining: yazılmadı; PM modülü ve protokol kararı, RS-485 klemens eşlemesi, 17 eksik kod ve p2031 bölümü


## Yerine
T638-fc51-e700-cu240e2-programa
