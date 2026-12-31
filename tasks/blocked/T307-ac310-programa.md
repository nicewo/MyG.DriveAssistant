---
model: haiku
max_turns: 28
---
# Veichi AC310 verisini programa yaz

1. `python logs/kilavuz/tablo.py ozet veichi-ac310`
2. HATA ve SUPHELI satırlarını kılavuza bakarak düzelt: `python logs/kilavuz/tablo.py sayfa veichi-ac310 <n> <n>`; tablolar `logs/kilavuz/tablo/veichi-ac310_*.txt` (tamamını açma, `grep -n` ile satırı bul). En çok 2 tur.
3. `python logs/kilavuz/tablo.py yaz veichi-ac310`

Kurallar
- `src/` altındaki JSON elle düzenlenmez, yalnız 3. adım yazar. Şüpheliyi susturmak için değer uydurulmaz.
- YAZILMADI çıkarsa `ozet` çıktısını `logs/kilavuz/tablo/kalan-veichi-ac310.md` dosyasına kaydet ve işi öyle bitir; sonuçta "yazılmadı" de.
- Belgede ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`


## BLOCKED (2026-12-31 04:09)
STATUS: BLOCKED
`yaz` yazmadı. `ozet` 0 hata ve 233 şüpheli bildirdi, ve `yaz` bu şüpheliler varken çalışmayı reddetti. Şüpheliler bir karar gerektiriyor, bu yüzden düzeltemedim.
Kılavuz sayfaları (178, 186, 190) kontrol edildi:
- **F16 adres çatışması (ana sorun):** Kılavuz F16.01 = 0x5001, F16.48 = 0x5030, F16.54 = 0x5036 diyor. Tablo bunlarla uyumlu, ama kodun ürettiği adres 0x10xx. Hangisinin doğru olduğunu kılavuzla çözemedim. Değer uydurmadım. Cihaz register haritasını bilen kişinin karar vermesi gerekiyor.
- **F14.44:** Kılavuz 0x02C yazıyor, komşu adresler 0x0E29–0x0E2D. Muhtemelen 0x0E2C olmalı, ama kılavuz bunu doğrulamıyor.
- **F16.54 "sınır 200.00":** Kılavuz satırı bölünmüş ("200.\n00mm/s"), tablo 0.00–200.00 ile uyumlu. Ayrıştırıcı kaynaklı yanlış alarm.
- **Eksik 16 parametre:** F00.14, F00.29–F00.39, F02.47, F02.48, F03.14, F03.48 kılavuzda var, listede yok.
Üç adımın durumu:
1. `ozet` çalıştırıldı.
2. Şüpheliler incelendi, bir tur yapıldı (sayfa 186, 190). Sorun kararsız olduğu için düzeltme yapılmadı.
3. `yaz` çalıştırıldı, **YAZILMADI** döndü (0 hata, 233 şüpheli).
Files changed: `logs/kilavuz/tablo/kalan-veichi-ac310.md` (yeni, ozet çıktısı ve bulgular). `src/` değişmedi.
Build/Test: `dotnet test --solution MyG.DriveAssistant.slnx -v q` → 640 başarılı, 0 başarısız.
Remaining: Sahibinin vermesi gereken üç karar var: (1) F16 için 0x5xxx mi 0x1xxx mi, (2) F14.44 için 0x02C mi 0x0E2C mi, (3) 16 eksik parametrenin eklenip eklenmeyeceği. Bunlar çözülmeden `yaz` 233 şüpheli yüzünden çalışmaz. Kararlardan sonra tekrar `ozet` ve `yaz` gerekiyor.
