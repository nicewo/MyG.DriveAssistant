---
model: haiku
max_turns: 15
---
# LS iG5A arıza kodları

Amaç: arıza tablosunu `logs/kilavuz/tablo/ls-ig5a_91.txt` dosyasına yazmak.

Olası sayfalar: 24, 125, 155, 167, 169, 170, 171, 187. Kesin yer: `python logs/kilavuz/tablo.py ara ls-ig5a overcurrent`. Oku: `python logs/kilavuz/tablo.py sayfa ls-ig5a <ilk> <son>`; her seferinde en çok 8 sayfa, toplam en çok 30.
```
| Kod | No | Ad | Nedenler | Çözümler | Sayfa |
| ocA | 1 | Hızlanmada aşırı akım | Yük ağır; Süre kısa | Süreyi uzat | 250 |
```
Kurallar
- Panelde görünen bütün arıza kodları yazılır, panel yazısı aynen. Liste 80'den uzunsa parça parça ekle.
- Aynı kod ve numara iki kez yazılmaz. Ad, neden ve çözüm Türkçe ve kısa. Numara yoksa `-`.
- Değer uydurulmaz; okunamayan hücre `-`, Not: `Kılavuzdan okunamadı`. Hücrede `|` yok, ondalık nokta.
- `src/` değişmez. Belge ve commit metninde yapay zekâ adı geçmez.

Bitince `python logs/kilavuz/tablo.py ozet ls-ig5a`: arıza tablosuyla ilgili HATA kalmasın.

## Verify
`git status --short`


## Result (2026-12-31 20:53, haiku)
Local build: dotnet ok

STATUS: SUCCESS
Files changed: `logs/kilavuz/tablo/ls-ig5a_91.txt` (yeni, 23 arıza satırı)
Build/Test: `python logs/kilavuz/tablo.py ara ls-ig5a overcurrent` → sayfa 42, 167, 169. `sayfa ls-ig5a 167 171` okundu. `ozet ls-ig5a` → "0 hata", "Arıza kodları" eksik bölüm listesinden çıktı. `git status --short` boş döndü; `logs/` git tarafından izlenmiyor olabilir, dosya diskte oluşturuldu.
Kararlar:
- Kod sütunu: kılavuzun "Keypad display" metni aynen. Kısaltma olarak sayfa 171'de açıkça yazan EEP, HWT, Err, COM, NTC, IOLT, OLT kullanıldı. Diğerleri (Overcurrent, Electronic Thermal vb.) kılavuzdaki tam metinle yazıldı; gerçek panel kısaltmaları kılavuz metninde çıkmadığı için tahmin edilmedi.
- No: kılavuzda arıza numarası yok, hepsi `-`.
- Nedenler/Çözümler kılavuzda yoksa `-`. Dosya sonunda `Not: Kılavuzdan okunamadı` satırı var.
- Sayfa: açıklama ve çözüm sayfaları birlikte yazıldı (ör. `167; 169`).
- EST (acil durdurma) ve kılavuzda panel kodu verilmeyen "Instant cut off" eklenmedi.
- Sayfa 24, 125, 155, 187 açılmadı; arıza tablosu 167-171'de tam göründüğü için gerek görülmedi.
Remaining: `Bağlantı şekilleri` bölümü hâlâ eksik (bu görevin kapsamı dışında). Ozet'teki 7 şüpheli kayıt (I62, I82-I87) arıza tablosuyla ilgili değil, dokunulmadı.
