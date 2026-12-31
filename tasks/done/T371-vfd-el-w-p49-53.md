---
model: haiku
max_turns: 15
---
# Delta VFD-EL-W parametreleri, sayfa 49-53 (2/7)

Amaç: bu sayfalardaki yaklaşık 46 parametrenin hepsini tabloya geçirmek.

1. Oku (bir kez): `python logs/kilavuz/tablo.py sayfa delta-vfd-el-w 49 53`
2. Yaz: `logs/kilavuz/tablo/delta-vfd-el-w_102.txt`
```
| Grup | Ad | Açıklama |
| 01 | Temel parametreler | - |
| Grup | Kod | Ad | Sınır | Fabrika | Birim | Çalışırken | Seçenekler | Açıklama | Not | Adres | Sayfa |
| 01 | 01-12 | Hızlanma süresi 1 | 0.00-600.00 | 10.00 | s | evet | - | 0'dan en yüksek frekansa çıkış süresi. | - | - | 141 |
```
3. Denetle: `python logs/kilavuz/tablo.py kontrol delta-vfd-el-w 49 53`; eksik, HATA, SUPHELI satırları düzelt. En çok 2 tur; kılavuzda gerçekten öyleyse bırak.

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


## Result (2026-12-31 16:42, haiku)
Local build: dotnet ok

Sayfa 49-53 için 46 parametrenin tamamı tabloya geçirildi ve kontrolden geçti: eksik 0, HATA yok.
Yazılan dosya `logs/kilavuz/tablo/delta-vfd-el-w_102.txt`. Dosya `logs` altında olduğu için `git status --short` çıktısı boş; dosya repo tarafından görmezden geliniyor olabilir.
Kontrolde iki SUPHELI uyarı kaldı. İkisi de fabrika değeri 0 olarak yazıldı; betik 1 bekliyor. Kılavuz sayfa 50'de 02.00 ve 02.01 için 0 yazdığı için değerler bırakıldı.
Karar ve belirsizlikler:
- Sayfa 50, 52 ve 53'ün grup başlığındaki "You can set this parameter during operation" notu grubun tamamına uygulandı. Bu yüzden grup 02 ve 03'ün çoğu satırı `evet`. Salt okunur olanlar (02.16, 02.17, 02.19) `okunur`.
- Grup 01'de çalışma sırasında değiştirilebilirlik işareti metin çıktısında görünmediği için hepsi `hayır` yazıldı. Ok/üçgen işaretleri kayboluyor olabilir; bu satırlar kılavuz görseliyle doğrulanmalı.
- Üç `Ayrılmış` satırı (03.01, 03.03, 03.04) bulunduğu gibi girildi; sınır, fabrika ve birim alanları `-`.
- Adres bu sayfalarda metinde yok, tüm satırlarda `-`. Hiçbir hücre "Kılavuzdan okunamadı" olarak işaretlenmedi.
- Grup 02 ve 03 başlıklarını tabloya ekledim; üst tabloda 01, 02, 03 satırları var.
STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/delta-vfd-el-w_102.txt
Build/Test: `python logs/kilavuz/tablo.py sayfa delta-vfd-el-w 49 53` çalıştırıldı. `python logs/kilavuz/tablo.py kontrol delta-vfd-el-w 49 53` son durumda eksik 0, HATA yok, 2 SUPHELI (02.00 ve 02.01 fabrika değeri, kılavuza uygun bırakıldı). `git status --short` boş döndü.
Remaining: Grup 01'in çalışma sırasında değiştirilebilirlik işaretleri metin çıktısında yok, kılavuz görseliyle doğrulanmalı. 02.00 ve 02.01 SUPHELI uyarısı için kılavuzun 0 değeri ile betiğin 1 beklentisi arasındaki fark kontrol edilmeli.
