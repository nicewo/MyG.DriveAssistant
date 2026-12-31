---
model: haiku
max_turns: 15
---
# Delta VFD-VE arıza kodları

Amaç: arıza tablosunu `logs/kilavuz/tablo/delta-vfd-ve_91.txt` dosyasına yazmak.

Olası sayfalar: 248. Kesin yer: `python logs/kilavuz/tablo.py ara delta-vfd-ve overcurrent`. Oku: `python logs/kilavuz/tablo.py sayfa delta-vfd-ve <ilk> <son>`; her seferinde en çok 8 sayfa, toplam en çok 30.
```
| Kod | No | Ad | Nedenler | Çözümler | Sayfa |
| ocA | 1 | Hızlanmada aşırı akım | Yük ağır; Süre kısa | Süreyi uzat | 250 |
```
Kurallar
- Panelde görünen bütün arıza kodları yazılır, panel yazısı aynen. Liste 80'den uzunsa parça parça ekle.
- Aynı kod ve numara iki kez yazılmaz. Ad, neden ve çözüm Türkçe ve kısa. Numara yoksa `-`.
- Değer uydurulmaz; okunamayan hücre `-`, Not: `Kılavuzdan okunamadı`. Hücrede `|` yok, ondalık nokta.
- `src/` değişmez. Belge ve commit metninde yapay zekâ adı geçmez.

Bitince `python logs/kilavuz/tablo.py ozet delta-vfd-ve`: arıza tablosuyla ilgili HATA kalmasın.

## Verify
`git status --short`


## Result (2026-12-31 18:10, opus)
Local build: dotnet ok

STATUS: SUCCESS
Files changed: `logs/kilavuz/tablo/delta-vfd-ve_91.txt`. Önceki denemenin tablosu yeniden yazıldı: 62 arıza, panel kodu ve numarasıyla (s. 168-169), neden ve çözümler s. 205-206 ve 250-255'ten.
Build/Test: `python logs/kilavuz/tablo.py ozet delta-vfd-ve` → 0 hata, 0 şüpheli (önce 35 hata vardı). `git status --short` → boş; değişen dosya git'te görünmüyor, `logs/` büyük olasılıkla yok sayılıyor. `src/` değişmedi.
Remaining: 20 numaralı fan arızasının panel kodu kılavuz metninde yok, `-` yazıldı ve Not eklendi. Özetteki eksik "Bağlantı şekilleri" bölümü bu görevin kapsamı dışında.
