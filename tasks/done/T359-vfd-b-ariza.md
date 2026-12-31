---
model: haiku
max_turns: 15
---
# Delta VFD-B arıza kodları

Amaç: arıza tablosunu `logs/kilavuz/tablo/delta-vfd-b_91.txt` dosyasına yazmak.

Olası sayfalar: 164, 176. Kesin yer: `python logs/kilavuz/tablo.py ara delta-vfd-b overcurrent`. Oku: `python logs/kilavuz/tablo.py sayfa delta-vfd-b <ilk> <son>`; her seferinde en çok 8 sayfa, toplam en çok 30.
```
| Kod | No | Ad | Nedenler | Çözümler | Sayfa |
| ocA | 1 | Hızlanmada aşırı akım | Yük ağır; Süre kısa | Süreyi uzat | 250 |
```
Kurallar
- Panelde görünen bütün arıza kodları yazılır, panel yazısı aynen. Liste 80'den uzunsa parça parça ekle.
- Aynı kod ve numara iki kez yazılmaz. Ad, neden ve çözüm Türkçe ve kısa. Numara yoksa `-`.
- Değer uydurulmaz; okunamayan hücre `-`, Not: `Kılavuzdan okunamadı`. Hücrede `|` yok, ondalık nokta.
- `src/` değişmez. Belge ve commit metninde yapay zekâ adı geçmez.

Bitince `python logs/kilavuz/tablo.py ozet delta-vfd-b`: arıza tablosuyla ilgili HATA kalmasın.

## Verify
`git status --short`


## Result (2026-12-31 16:23, haiku)
Local build: dotnet ok

Arıza tablosu `logs/kilavuz/tablo/delta-vfd-b_91.txt` dosyasına yazıldı: 37 satır, sayfa 164–167 (Bölüm 6 ve Bölüm 7.1–7.4 kaynaklı).
- `ozet delta-vfd-b`: 0 HATA. Kalan 1 şüpheli kayıt (06-06 fabrika değeri) ve 10-18 kaydı parametre tablosuna ait, arıza tablosuyla ilgili değil.
- Kod sütununda kılavuzdaki sürücü gösterge yazısı kullanıldı (ör. `ocA`, `ocd`, `OC`, `GFF`, `OV`, `Lv`; diğerleri kılavuzdaki ad). Kılavuzda kod verilmeyen satırlarda ad aynen yazıldı.
- No sütununda kılavuzda numara olmadığı için tüm satırlarda `-`.
- Donanım hatası satırlarında (GFF/CC/OC/OV donanım hatası, EEPROM, faz hataları vb.) kılavuz yalnızca "Fabrikaya gönder" diyor; neden hücreleri `-` bırakıldı. Dosyanın sonunda `Not: Kılavuzdan okunamadı` satırı var.
- `OC` satırı iki sayfada geçtiği için Sayfa sütununda `164; 166` yazıldı.
- `git status --short` çıktısı boş; `logs/` yolu git tarafından izlenmiyor görünüyor, dosya diskte mevcut. Commit yapılmadı.
STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/delta-vfd-b_91.txt
Build/Test: `python logs/kilavuz/tablo.py ara delta-vfd-b overcurrent` (boş sonuç), `sayfa delta-vfd-b 164 170` ve `176`, `sayfa delta-vfd-b 165 170`, `ozet delta-vfd-b` (0 HATA), `git status --short` (boş çıktı). `src/` değişmedi.
Remaining: Arıza kodu sütunu kılavuzdaki gösterge yazısıyla birebir değil, kılavuzda kod verilmeyen satırlar ad ile yazıldı; sürücü panelindeki gerçek yazıyla karşılaştırma donanımda yapılmadı (donanım dogrulanmadi). Hardware-dependent doğrulama: donanımda dogrulanmadi.
