---
model: haiku
max_turns: 15
---
# Delta VFD-EL-W parametreleri, sayfa 58-60 (4/7)

Amaç: bu sayfalardaki yaklaşık 42 parametrenin hepsini tabloya geçirmek.

1. Oku (bir kez): `python logs/kilavuz/tablo.py sayfa delta-vfd-el-w 58 60`
2. Yaz: `logs/kilavuz/tablo/delta-vfd-el-w_104.txt`
```
| Grup | Ad | Açıklama |
| 01 | Temel parametreler | - |
| Grup | Kod | Ad | Sınır | Fabrika | Birim | Çalışırken | Seçenekler | Açıklama | Not | Adres | Sayfa |
| 01 | 01-12 | Hızlanma süresi 1 | 0.00-600.00 | 10.00 | s | evet | - | 0'dan en yüksek frekansa çıkış süresi. | - | - | 141 |
```
3. Denetle: `python logs/kilavuz/tablo.py kontrol delta-vfd-el-w 58 60`; eksik, HATA, SUPHELI satırları düzelt. En çok 2 tur; kılavuzda gerçekten öyleyse bırak.

Kurallar
- Kod `00.00`. Grup ilk iki rakam. Baştaki ok/üçgen işareti ya da 'can be set during operation' varsa Çalışırken `evet`, yoksa `hayır`; salt okunursa `okunur`.
- İlk parametre önceki sayfadan sürüyorsa yazma; son parametre taşıyorsa sonraki sayfanın başını da oku.
- Satırlar kayık olabilir: kod, seçeneklerinin ortasında ya da ilk satırındadır.
- Ad ve açıklama Türkçe; açıklama tek kısa cümle.
- Seçenekler `0=...; 1=...`, hepsi yazılır; metninde `=` ve `;` yok. Uzun, aynı listeyi python betiğiyle üret.
- Adres yoksa `-`. Sayfa: `##### sayfa N` içindeki N.
- Değer uydurulmaz; okunamayan hücre `-`, Not: `Kılavuzdan okunamadı`. Hücrede `|` yok, ondalık nokta.
- `src/` değişmez. Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`git status --short`


## Result (2026-12-31 16:46, haiku)
Local build: dotnet ok

STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/delta-vfd-el-w_104.txt (yeni; 42 parametre satırı, 1 grup satırı). Geçici üretim betiği repo dışında: C:/Users/myusu/AppData/Local/Temp/t373_gen.py.
Build/Test: `python logs/kilavuz/tablo.py sayfa delta-vfd-el-w 58 60` (okundu); `python -I C:/Users/myusu/AppData/Local/Temp/t373_gen.py` (çıktı: 42); `python logs/kilavuz/tablo.py kontrol delta-vfd-el-w 58 60` → "beklenen 42, eksik 0", HATA/SUPHELI yok; `git status --short` → boş (çıktı dosyası git tarafından izlenmiyor görünüyor, Glob ile var olduğu doğrulandı).
Remaining:
- Çalışırken: sayfa 58 başındaki "You can set this parameter during operation." ibaresinin kapsamı metinde açık değil. 06.00–06.07 "evet" yapıldı, diğerleri "hayır" (kılavuzda işaret yoksa). Doğrulanmalı.
- Arıza kayıtları (06.08–06.12, 06.21–06.25) ve çıktı arıza kayıtları (06.26–06.41) salt okunur mu, metinde belirtilmiyor; "hayır" bırakıldı.
- Birim sadece kılavuzda yazılan yerlerde dolduruldu (Hz, %, V, s); diğerleri "-".
- Açıklamalar genel bilgiye dayalı kısa cümleler; kılavuz metninde ayrıntı yok.
- Donanımda doğrulanmadı.
