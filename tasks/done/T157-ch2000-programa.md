---
model: haiku
max_turns: 18
---
# Delta CH2000 verisini programa yaz

1. `python logs/kilavuz/tablo.py ozet delta-ch2000`
2. HATA ve SUPHELI satırlarını kılavuza bakarak düzelt: `python logs/kilavuz/tablo.py sayfa delta-ch2000 <n> <n>`; tablolar `logs/kilavuz/tablo/delta-ch2000_*.txt` (tamamını açma, `grep -n` ile satırı bul). En çok 2 tur.
3. `python logs/kilavuz/tablo.py yaz delta-ch2000`

Kurallar
- `src/` altındaki JSON elle düzenlenmez, yalnız 3. adım yazar. Şüpheliyi susturmak için değer uydurulmaz.
- Bağlantı şekilleri bu işin dışında; "eksik: Bağlantı şekilleri" normaldir.
- YAZILMADI çıkarsa `ozet` çıktısını `logs/kilavuz/tablo/kalan-delta-ch2000.md` dosyasına kaydet ve işi öyle bitir; sonuçta "yazılmadı" de.
- Belgede ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`


## Result (2026-12-30 19:13, haiku)
Local build: dotnet ok

CH2000 parametre dosyası yazıldı: 600 parametre, 0 hata. Kalan tek şüpheli bir seçenek listesi farkı ve bu iş kapsamında düzeltilmedi.
- **Şüpheli 09-04 (COM1 iletişim protokolü):** Programda `0=7N1 (ASCII)` seçeneği var, ama CH2000 kılavuzunun 195. sayfasında seçenek listesi 1'den başlıyor (1=7N2 … 17=8O2 RTU). Tablodaki değer 1 (fabrika ayarı) kılavuzla uyuşuyor, bu yüzden değer değiştirilmedi. Fazla `0` seçeneği programın profil tanımından geliyor (`_kilavuz-aktar`); bu dosya bu görevin kapsamında değil, düzeltilmesi ayrı bir iş.
- **Eksik: Bağlantı şekilleri:** Görev kurallarına göre normal, işlem yapılmadı.
- `docs/AUDIT.md` ve `tasks/T157-ch2000-programa.md` dosyası okunmadı: AUDIT.md repoda yok, görev metni zaten görevde verildi.
- `yaz` eşiği (şüpheli sayısı ≤ max(3, %5)) nedeniyle tek şüpheli yazmayı engellemedi, `kalan-delta-ch2000.md` oluşturulmadı.
Files changed: `ch2000.json` (`yaz` komutu tarafından `src/` altına yazıldı; tam yol komut çıktısında yalnız dosya adı olarak geçti, elle düzenlenmedi)
Build/Test: `python logs/kilavuz/tablo.py ozet delta-ch2000` → 600 parametre, 0 hata, 1 şüpheli; `sayfa delta-ch2000 195 195` (kılavuz kontrolü); `ara delta-ch2000 7N2` → [195, 500, 502, 505]; `python logs/kilavuz/tablo.py yaz delta-ch2000` → YAZILDI; `dotnet test --solution MyG.DriveAssistant.slnx -v q` → 639 başarılı, 0 başarısız
Remaining: Şüpheli 09-04'teki `0=7N1` fazlalığının kaynağı `_kilavuz-aktar` profilinde düzeltilmeli (kılavuzda yok).
STATUS: SUCCESS
Files changed: ch2000.json (tablo.py yaz ile)
Build/Test: ozet, sayfa, ara, yaz (YAZILDI), dotnet test --solution MyG.DriveAssistant.slnx -v q (639/639 başarılı)
Remaining: 09-04 seçenek listesindeki fazla `0=7N1 (ASCII)` girişi (profil kaynağında düzeltilmeli; değer 1 doğru)
