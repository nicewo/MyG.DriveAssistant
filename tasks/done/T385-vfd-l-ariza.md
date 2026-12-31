---
model: haiku
max_turns: 15
---
# Delta VFD-L arıza kodları

Amaç: arıza tablosunu `logs/kilavuz/tablo/delta-vfd-l_91.txt` dosyasına yazmak.

Olası sayfalar: 72, 73. Kesin yer: `python logs/kilavuz/tablo.py ara delta-vfd-l overcurrent`. Oku: `python logs/kilavuz/tablo.py sayfa delta-vfd-l <ilk> <son>`; her seferinde en çok 8 sayfa, toplam en çok 30.
```
| Kod | No | Ad | Nedenler | Çözümler | Sayfa |
| ocA | 1 | Hızlanmada aşırı akım | Yük ağır; Süre kısa | Süreyi uzat | 250 |
```
Kurallar
- Panelde görünen bütün arıza kodları yazılır, panel yazısı aynen. Liste 80'den uzunsa parça parça ekle.
- Aynı kod ve numara iki kez yazılmaz. Ad, neden ve çözüm Türkçe ve kısa. Numara yoksa `-`.
- Değer uydurulmaz; okunamayan hücre `-`, Not: `Kılavuzdan okunamadı`. Hücrede `|` yok, ondalık nokta.
- `src/` değişmez. Belge ve commit metninde yapay zekâ adı geçmez.

Bitince `python logs/kilavuz/tablo.py ozet delta-vfd-l`: arıza tablosuyla ilgili HATA kalmasın.

## Verify
`git status --short`


## Result (2026-12-31 17:05, haiku)
Local build: dotnet ok

STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/delta-vfd-l_91.txt (new, 20 rows + Not line)
Build/Test: `python logs/kilavuz/tablo.py sayfa delta-vfd-l 72 73` and `... 74 81` read; `python logs/kilavuz/tablo.py ozet delta-vfd-l` → "0 hata; 0 şüpheli", "Arıza kodları" no longer listed as missing; `git status --short` → no output (logs/ appears to be ignored by git, so the new file doesn't show; not verified further)
Remaining: oL2 (kod 18) has no description in the manual, so its cells are `-`. cF1, cF2, cF3, HPF, codE, cFA and base block are matched to their descriptions by order in the 2100H table (page 66), not by a printed name, and the Not line in the file says so. The example row's page "250" was not used; Sayfa values are the tablo.py page indices (66, 73–76).
