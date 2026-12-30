---
model: haiku
max_turns: 18
---
# Fuji FRENIC-Mini C2 parametreleri, sayfa 215-219 (5/5)

Amaç: bu sayfalardaki yaklaşık 40 parametrenin hepsini tabloya geçirmek.

1. Oku (bir kez): `python logs/kilavuz/tablo.py sayfa fuji-frenic-mini-c2 215 219`
2. Yaz: `logs/kilavuz/tablo/fuji-frenic-mini-c2_105.txt`
```
| Grup | Ad | Açıklama |
| 01 | Temel parametreler | - |
| Grup | Kod | Ad | Sınır | Fabrika | Birim | Çalışırken | Seçenekler | Açıklama | Not | Adres | Sayfa |
| 01 | 01-12 | Hızlanma süresi 1 | 0.00-600.00 | 10.00 | s | evet | - | 0'dan en yüksek frekansa çıkış süresi. | - | - | 141 |
```
3. Denetle: `python logs/kilavuz/tablo.py kontrol fuji-frenic-mini-c2 215 219`; eksik, HATA ve SUPHELI satırları düzelt. En çok 2 tur; kılavuzda gerçekten öyleyse bırak.

Kurallar
- Bu seride: Kod `F14`. Grup kodun harfidir. Çalışırken: `Change when running` Y ve Y* → `evet`, N → `hayır`. Fabrika değeri AC / EU farklıysa EU yazılır, diğeri Not'a.
- İlk parametre önceki sayfadan sürüyorsa yazma; son parametre sonraki sayfaya taşıyorsa o sayfanın başını da oku.
- Satırlar metinde kayık olabilir: kod, adının ve seçeneklerinin dikey ortasında ya da ilk satırındadır.
- Ad ve açıklama Türkçe; açıklama her satırda tek kısa cümle.
- Seçenekler `0=...; 1=...`, hepsi yazılır, "vb." yok; metninde `=` ve `;` yok. Basamak basamak (birler / onlar) seçenek Seçenekler'e değil Açıklama'ya yazılır. Uzun ve aynı listeler için dosyayı python betiğiyle üret.
- Çalışırken: `evet` / `hayır` / `okunur`; okunmuyorsa `-`. Adres yoksa `-`. Sayfa: `##### sayfa N` içindeki N.
- Değer uydurulmaz; okunamayan hücre `-`, Not: `Kılavuzdan okunamadı`. Hücre içinde `|` yok, ondalık nokta.
- `src/` değişmez. Belgede ve commit metninde yapay zekâ adı geçmez.

## Verify
`git status --short`


## Result (2026-12-30 23:27, haiku)
Local build: dotnet ok

Sayfa 215-219 tablosu yazıldı ve kontrol temiz geçti: 40 beklenen parametrenin hepsi var, eksik ve HATA satırı kalmadı. Kontrol iki tur sürmedi; tek düzeltme, H69 satırında eksik olan Adres hücresinin eklenmesiydi.
Kapsam kararı: Sayfa 217-218'deki A kodları (Motor 2, A01-A52) yazılmadı. Kontrol 40 parametre bekliyor, H ve J kodları tam olarak 40 ediyor, önceki parçalarda da A kodu yok. Bu sayfalardaki A kodlarını eklemek istersen ayrı bir karar gerekir.
Yorum gerektiren iki satır:
- H95: AC için fabrika 0, E için 1, U için 0. Kuralı uygulayarak Fabrika'ya E değeri (1) yazıldı, Not'a A/C/U değeri (0) yazıldı.
- H94 (toplam çalışma süresi): Çalışırken `N` olduğu için `hayır` yazıldı. Salt okunur bir sayaç olduğu için `okunur` de olabilirdi.
Hardware'e dokunulmadı, `src/` değişmedi, commit yapılmadı. `git status --short` boş çıktı; `logs/` muhtemelen git tarafından yok sayılıyor.
Build/Test: `python logs/kilavuz/tablo.py kontrol fuji-frenic-mini-c2 215 219` → "beklenen 40, eksik 0"; `git status --short` → boş.
STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/fuji-frenic-mini-c2_105.txt
Build/Test: kontrol fuji-frenic-mini-c2 215 219 → beklenen 40, eksik 0, HATA yok; git status --short → boş
Remaining: Sayfa 217-218'deki A kodları (A01-A52, Motor 2) bu dosyada yok; kapsam kararı için yukarıdaki nota bak.
