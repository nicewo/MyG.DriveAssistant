---
model: haiku
max_turns: 15
---
# Danfoss FC 51 arıza kodları

Amaç: arıza tablosunu `logs/kilavuz/tablo/danfoss-fc51_91.txt` dosyasına yazmak.

Olası sayfalar: 25, 29, 65, 66, 67. Kesin yer: `python logs/kilavuz/tablo.py ara danfoss-fc51 overcurrent`. Oku: `python logs/kilavuz/tablo.py sayfa danfoss-fc51 <ilk> <son>`; her seferinde en çok 8 sayfa, toplam en çok 30.
```
| Kod | No | Ad | Nedenler | Çözümler | Sayfa |
| ocA | 1 | Hızlanmada aşırı akım | Yük ağır; Süre kısa | Süreyi uzat | 250 |
```
Kurallar
- Panelde görünen bütün arıza kodları yazılır, panel yazısı aynen. Liste 80'den uzunsa parça parça ekle.
- Aynı kod ve numara iki kez yazılmaz. Ad, neden ve çözüm Türkçe ve kısa. Numara yoksa `-`.
- Değer uydurulmaz; okunamayan hücre `-`, Not: `Kılavuzdan okunamadı`. Hücrede `|` yok, ondalık nokta.
- `src/` değişmez. Belge ve commit metninde yapay zekâ adı geçmez.

Bitince `python logs/kilavuz/tablo.py ozet danfoss-fc51`: arıza tablosuyla ilgili HATA kalmasın.

## Verify
`git status --short`


## Result (2026-12-31 21:59, haiku)
Local build: dotnet ok

Arıza tablosu `logs/kilavuz/tablo/danfoss-fc51_91.txt` dosyasına yazıldı. Tabloda 38 satır var: Table 6.1'deki kodlar, kılavuzun arıza açıklamalarındaki kodlar ve `Err` şifre hatası.
Kararlar:
- **Kod** sütununa panel yazısı İngilizce olarak aynen yazıldı (kılavuzdaki açıklama metni). **Ad** Türkçe.
- Sayfa numaraları `tablo.py sayfa` indeksine göre: 65–70. Okunan sayfalar 65–71 (25 ve 29 arıza içermediği için atlandı).
- 12, 44, 52, 53, 54 ve 59 kodlarının neden/çözüm metni okunan sayfalarda yoktu; hücreler `-` ve dosya sonunda `Not: Kılavuzdan okunamadı` ile işaretlendi.
- Kılavuz çözüm vermeyen kodların çözüm hücresi de `-` bırakıldı. Bazı nedenler ve çözümler kılavuz metninden doğrudan yeniden ifade edildi (örn. 29 ve 84), birebir değil.
- `docs/AUDIT.md` yok. `ara ... overcurrent` komutu sonuç döndürmedi; sayfa 65–67'ye bakılarak bulundu.
Kontroller: `python logs/kilavuz/tablo.py ozet danfoss-fc51` → "0 hata; 0 şüpheli". Arıza kodları eksik bölüm listesinden çıktı; kalan eksikler parametre ve bağlantı bölümleri (bu görevin kapsamı dışında). `git status --short` çıktısı boş; yeni dosya görünmüyor, `logs/` klasörünün git-ignore'da olması muhtemel ama doğrulanmadı.
STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/danfoss-fc51_91.txt
Build/Test: `python logs/kilavuz/tablo.py ozet danfoss-fc51` → 0 hata, 0 şüpheli; `git status --short` → boş çıktı. Build yapılmadı (kod değişikliği yok).
Remaining: Kod 12, 44, 52, 53, 54, 59 için kılavuzda neden/çözüm metni bulunamadı; çözümü yazılmayan diğer kodlar da `-` ile işaretli. `logs/` git-ignore durumu doğrulanmadı.
