---
model: haiku
max_turns: 15
---
# LS iG5A verisini programa yaz

1. `python logs/kilavuz/tablo.py ozet ls-ig5a`
2. HATA ve SUPHELI satırlarını kılavuza bakarak düzelt: `python logs/kilavuz/tablo.py sayfa ls-ig5a <n> <n>`; tablolar `logs/kilavuz/tablo/ls-ig5a_*.txt` (tamamını açma, `grep -n` ile satırı bul). `kılavuzda geçen, listede olmayan` kodlar 15'ten azsa `ls-ig5a_120.txt` dosyasına aynı sütunlarla ekle. En çok 2 tur.
3. `python logs/kilavuz/tablo.py yaz ls-ig5a`

Kurallar
- `src/` altındaki JSON elle düzenlenmez, yalnız 3. adım yazar. `tablo.py` değişmez. Şüpheliyi susturmak için değer uydurulmaz.
- YAZILMADI çıkarsa `ozet` çıktısını `logs/kilavuz/tablo/kalan-ls-ig5a.md` dosyasına kaydet ve işi öyle bitir; sonuçta "yazılmadı" de.
- Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`


## Result (2026-12-31 20:56, sonnet)
Local build: dotnet ok

iG5A verisi yazıldı ve testler geçti; son raporu veriyorum.
`yaz` komutu `src/MyG.DriveAssistant.Core/Data/manuals/ls/ig5a.json` dosyasını üretti (237 parametre, 0 hata, eksik kod yok). Kalan 9 ŞÜPHELİ satır aracın kabul sınırının içinde; kılavuza göre düzeltilecek bir tablo hatası bulmadığım için tabloları değiştirmedim.
- **I82–I87:** Sayfa 73 metninde kodlar "182"–"187" diye okunuyor ("I" yerine "1"). Adresler A452–A457 olarak tabloyla uyuşuyor.
- **I62:** Sayfa 71'de yalnız 0–2 seçenekleri var. `Data/profiles/ls/ig5a.json` ise 3. seçeneği ("I88 hızında devam") de içeriyor. `src/` altındaki JSON elle düzenlenmediği için dokunmadım.
- **Şekil (2 satır):** Potansiyometrenin 3. ucu ve analog çıkışın ortak ucu için tablo "Kılavuzdan okunamadı" diyor, klemens adı uydurmadım.
STATUS: SUCCESS
Files changed: src/MyG.DriveAssistant.Core/Data/manuals/ls/ig5a.json (yeni, henüz commit edilmedi; yalnız `yaz ls-ig5a` ile)
Build/Test: `python logs/kilavuz/tablo.py yaz ls-ig5a` → YAZILDI; `dotnet test --solution MyG.DriveAssistant.slnx -v q` → 641 başarılı, 0 başarısız
Remaining: 9 ŞÜPHELİ satır açık (yukarıda); profildeki I62 3. seçeneği kılavuzla doğrulanmalı. Donanımda doğrulanmadı.
