---
model: haiku
max_turns: 15
---
# Delta VFD-EL-W parametreleri, sayfa 61-62 (5/7)

Amaç: bu sayfalardaki yaklaşık 28 parametrenin hepsini tabloya geçirmek.

1. Oku (bir kez): `python logs/kilavuz/tablo.py sayfa delta-vfd-el-w 61 62`
2. Yaz: `logs/kilavuz/tablo/delta-vfd-el-w_105.txt`
```
| Grup | Ad | Açıklama |
| 01 | Temel parametreler | - |
| Grup | Kod | Ad | Sınır | Fabrika | Birim | Çalışırken | Seçenekler | Açıklama | Not | Adres | Sayfa |
| 01 | 01-12 | Hızlanma süresi 1 | 0.00-600.00 | 10.00 | s | evet | - | 0'dan en yüksek frekansa çıkış süresi. | - | - | 141 |
```
3. Denetle: `python logs/kilavuz/tablo.py kontrol delta-vfd-el-w 61 62`; eksik, HATA, SUPHELI satırları düzelt. En çok 2 tur; kılavuzda gerçekten öyleyse bırak.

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


## Result (2026-12-31 16:47, haiku)
Local build: dotnet ok

STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/delta-vfd-el-w_105.txt (yeni, 28 parametre: 06.42–06.51 ve 07.00–07.17)
Build/Test: `python logs/kilavuz/tablo.py sayfa delta-vfd-el-w 61 62` çalıştırıldı; `python logs/kilavuz/tablo.py kontrol delta-vfd-el-w 61 62` → "beklenen 28, eksik 0:" (HATA/SUPHELI yok, düzeltme turu gerekmedi). `git status --short` çıktısı boş (logs/ muhtemelen git'ten hariç tutuluyor; dosya diskte var).
Remaining:
- Sayfa 62'deki "You can set this parameter during operation." notu grup başlığında geçtiği için 07 grubundaki tüm parametrelere `evet` yazıldı. Bu notun yalnızca belirli parametreler için mi yoksa grubun tamamı için mi geçerli olduğu metinden kesin çıkmıyor; görsel kontrol gerekir (donanımda doğrulanmadı değil, kılavuz kontrolü).
- Çıkış metninde ok/üçgen işaretleri görünmüyor; 06 grubu parametrelerine `hayır` verildi. Sayfa görseliyle doğrulanmalı.
- Adres sütunu bu sayfalarda yok; tüm satırlarda `-`.
- 06.51 Sınır `0-1` seçeneklerden türetildi (sayfada açık aralık yok). Açıklamalar parametre adlarından yazıldı, kılavuzda birebir metin yok. Birim boş olan hata kayıtları ve sıcaklık için `-` bırakıldı.
