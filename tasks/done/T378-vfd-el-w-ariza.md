---
model: haiku
max_turns: 15
---
# Delta VFD-EL-W arıza kodları

Amaç: arıza tablosunu `logs/kilavuz/tablo/delta-vfd-el-w_91.txt` dosyasına yazmak.

Olası sayfalar: 13, 26, 122, 144, 145, 184, 187, 188. Kesin yer: `python logs/kilavuz/tablo.py ara delta-vfd-el-w overcurrent`. Oku: `python logs/kilavuz/tablo.py sayfa delta-vfd-el-w <ilk> <son>`; her seferinde en çok 8 sayfa, toplam en çok 30.
```
| Kod | No | Ad | Nedenler | Çözümler | Sayfa |
| ocA | 1 | Hızlanmada aşırı akım | Yük ağır; Süre kısa | Süreyi uzat | 250 |
```
Kurallar
- Panelde görünen bütün arıza kodları yazılır, panel yazısı aynen. Liste 80'den uzunsa parça parça ekle.
- Aynı kod ve numara iki kez yazılmaz. Ad, neden ve çözüm Türkçe ve kısa. Numara yoksa `-`.
- Değer uydurulmaz; okunamayan hücre `-`, Not: `Kılavuzdan okunamadı`. Hücrede `|` yok, ondalık nokta.
- `src/` değişmez. Belge ve commit metninde yapay zekâ adı geçmez.

Bitince `python logs/kilavuz/tablo.py ozet delta-vfd-el-w`: arıza tablosuyla ilgili HATA kalmasın.

## Verify
`git status --short`


## Result (2026-12-31 16:53, haiku)
Local build: dotnet ok

STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/delta-vfd-el-w_91.txt (yeni; 32 satır, sayfa 188-192)
Build/Test: `python logs/kilavuz/tablo.py ara delta-vfd-el-w ocA`, `sayfa` ile 13, 26, 122, 144-145, 184, 187-192 okundu; `python logs/kilavuz/tablo.py ozet delta-vfd-el-w` sonrası 0 HATA, "Arıza kodları" eksik bölüm listesinden çıktı; `git status --short` çıktısı boş (dosya gitignore kapsamında olabilir, doğrulanmadı).
Remaining: ID 0 ("No fault record") bir arıza kodu olmadığı için yazılmadı. Görev örneğindeki ocA satırı (No 1, "Süreyi uzat") kılavuzla uyuşmuyor; kılavuzda ocA No 9, çözümler kılavuzdaki gibi yazıldı. codE satırında kılavuzda çözüm yok, Çözümler `-` bırakıldı. Sayfa sütununa aracın sayfa numarası yazıldı (basılı kılavuz numarası değil). Hiçbir hücre okunamadığı için `Kılavuzdan okunamadı` notu kullanılmadı.
