---
model: haiku
max_turns: 15
---
# Delta VFD-EL-W parametreleri, sayfa 46-48 (1/7)

Amaç: bu sayfalardaki yaklaşık 35 parametrenin hepsini tabloya geçirmek.

1. Oku (bir kez): `python logs/kilavuz/tablo.py sayfa delta-vfd-el-w 46 48`
2. Yaz: `logs/kilavuz/tablo/delta-vfd-el-w_101.txt`
```
| Grup | Ad | Açıklama |
| 01 | Temel parametreler | - |
| Grup | Kod | Ad | Sınır | Fabrika | Birim | Çalışırken | Seçenekler | Açıklama | Not | Adres | Sayfa |
| 01 | 01-12 | Hızlanma süresi 1 | 0.00-600.00 | 10.00 | s | evet | - | 0'dan en yüksek frekansa çıkış süresi. | - | - | 141 |
```
3. Denetle: `python logs/kilavuz/tablo.py kontrol delta-vfd-el-w 46 48`; eksik, HATA, SUPHELI satırları düzelt. En çok 2 tur; kılavuzda gerçekten öyleyse bırak.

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


## Result (2026-12-31 16:40, haiku)
Local build: dotnet ok

Sayfa 46-48 için 35 parametre (00.00-00.16 ve 01.00-01.17) `logs/kilavuz/tablo/delta-vfd-el-w_101.txt` dosyasına yazıldı. Kontrol komutu "beklenen 35, eksik 0" dönüyor, HATA veya SUPHELI satır yok.
Dikkat edilmesi gereken iki nokta:
- **Çalışırken sütunu:** Grup 00 ve 01 başlıklarındaki "You can set this parameter during operation" notunu grup geneline uyguladım ve parametrelerin çoğunu `evet` yazdım. Kılavuz metninde parametre başına işaretler (ok/üçgen) çıkarılmamış. Bu yüzden 00.02, 00.10 gibi bazı satırlarda `evet` değeri kılavuzun parametre bazındaki gerçek işaretiyle uyuşmayabilir. Kesin değer için sayfa 46-48'in görsel işaretlerine bakılmalı.
- **Birim:** Akım (A) ve 00.00-00.16 arasındaki birimsiz parametreler için birim kılavuz metninde yazmadığından `-` bırakıldı.
Adres sütunu tüm satırlarda `-`. `git status --short` çıktısı boş; dosya `logs/` altında olduğu için git tarafından izlenmiyor görünüyor. Commit yapılmadı.
STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/delta-vfd-el-w_101.txt
Build/Test: `python logs/kilavuz/tablo.py sayfa delta-vfd-el-w 46 48` (okuma), `python logs/kilavuz/tablo.py kontrol delta-vfd-el-w 46 48` → "beklenen 35, eksik 0"; `git status --short` → çıktı yok.
Remaining: Çalışırken sütunu grup notundan türetildi, parametre başına doğrulanmadı (yukarıda). Birim ve Adres sütunları kılavuz metninde olmadığı için `-`.
