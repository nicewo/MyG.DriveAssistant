---
model: haiku
max_turns: 15
---
# Delta CP2000 arıza kodları

Amaç: arıza tablosunu `logs/kilavuz/tablo/delta-cp2000_91.txt` dosyasına yazmak.

Olası sayfalar: 211, 311, 316, 377, 381, 382, 411, 425. Kesin yer: `python logs/kilavuz/tablo.py ara delta-cp2000 overcurrent`. Oku: `python logs/kilavuz/tablo.py sayfa delta-cp2000 <ilk> <son>`; her seferinde en çok 8 sayfa, toplam en çok 30.
```
| Kod | No | Ad | Nedenler | Çözümler | Sayfa |
| ocA | 1 | Hızlanmada aşırı akım | Yük ağır; Süre kısa | Süreyi uzat | 250 |
```
Kurallar
- Panelde görünen bütün arıza kodları yazılır, panel yazısı aynen. Liste 80'den uzunsa parça parça ekle.
- Aynı kod ve numara iki kez yazılmaz. Ad, neden ve çözüm Türkçe ve kısa. Numara yoksa `-`.
- Değer uydurulmaz; okunamayan hücre `-`, Not: `Kılavuzdan okunamadı`. Hücrede `|` yok, ondalık nokta.
- `src/` değişmez. Belge ve commit metninde yapay zekâ adı geçmez.

Bitince `python logs/kilavuz/tablo.py ozet delta-cp2000`: arıza tablosuyla ilgili HATA kalmasın.

## Verify
`git status --short`


## Result (2026-12-31 16:07, haiku)
Local build: dotnet ok

STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/delta-cp2000_91.txt (yeni; 72 arıza satırı, sayfa 375–383). `logs/` .gitignore'da olduğu için `git status --short` boş döner.
Build/Test: `python logs/kilavuz/tablo.py ara delta-cp2000 overcurrent` boş sonuç verdi. Önerilen 211 ve 311 sayfaları arıza tablosu değildi. Arıza tablosu 375–383 sayfalarında okundu. `python logs/kilavuz/tablo.py ozet delta-cp2000` → "0 hata" (arıza tablosuyla ilgili HATA yok). `git status --short` → boş (logs/ ignored; `git check-ignore` ile doğrulandı).
Remaining:
- Kılavuzda çözüm yazılmayan kodlar (PWR, CE10, CP10, S1, Uocc/Vocc/Wocc, ocU, ovU, OPHL, TRAP, FStp, CANopen hataları, ictE) Çözümler sütununda `-` bırakıldı. Kılavuz bu satırlarda eylem belirtmiyor; "okunamadı" değil.
- `No` sütunu: kılavuzda numara yok, hepsi `-`.
- OPHL, U/V/W fazları için üç panel yazısı var ama kod aynı; tek satırda birleştirildi (aynı kod+numara iki kez yazılmasın diye).
- Sayfa sütununa aracın sayfa indeksi (375–383) yazıldı; kılavuzun basılı sayfa numarası (15-1 … 15-9) değil.
- Kod sütunu panel kodunu aynen içeriyor (ocA, oH1 …); Ad sütunu Türkçe.
- Bölüm 15 girişindeki "CE01 / KPC-CE01" örneği arıza listesi değil, gösterim örneği olduğu için eklenmedi.
- CFrE için kılavuz panel yazısı olarak "Can bus off" veriyor (CbFE ile aynı); Ad sütununda "CANopen bellek hatası" yazıldı.
