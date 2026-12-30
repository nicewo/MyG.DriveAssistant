---
model: haiku
max_turns: 18
---
# Delta C2000 klemens, register, arıza

Amaç: üç tabloyu `logs/kilavuz/tablo/delta-c2000_90.txt` dosyasına yazmak.

Yer bul: `python logs/kilavuz/tablo.py ara delta-c2000 <kelime>` (sayfa listesi verir; ör. `control terminal`, `2103H`, `3000H`, `overcurrent`). Oku: `python logs/kilavuz/tablo.py sayfa delta-c2000 <ilk> <son>`, toplam en çok 20 sayfa.
```
| Ad | Bölüm | Açıklama | Sınır | Sayfa |
| MI1 | kumanda | Çok fonksiyonlu giriş 1 | 24 V DC | 30 |
| Bölüm | Adres | Ad | Erişim | Ölçek | Birim | Açıklama | Bitler | Sayfa |
| izleme | 2103H | Çıkış frekansı | R | 0.01 | Hz | - | - | 238 |
| Kod | No | Ad | Nedenler | Çözümler | Sayfa |
| ocA | 1 | Hızlanmada aşırı akım | Yük ağır; Süre kısa | Süreyi uzat | 250 |
```
Kurallar
- Klemens bölümü: güç / kumanda / haberleşme. Register bölümü: komut / izleme / arıza; erişim R / W / RW; bitler `0=...; 1=...`. Ölçek yalnız kılavuzda yazıyorsa.
- Üç tablonun bütün satırları yazılır. Ad ve açıklama Türkçe; panel yazısı aynen.
- Değer uydurulmaz; okunamayan hücre `-`, Not: `Kılavuzdan okunamadı`. Hücre içinde `|` yok, ondalık nokta.
- `src/` değişmez. Belgede ve commit metninde yapay zekâ adı geçmez.

Bitince `python logs/kilavuz/tablo.py ozet delta-c2000`: bu tablolarla ilgili HATA kalmasın.

## Verify
`git status --short`


## Result (2026-12-30 18:47, sonnet)
Local build: dotnet ok

Delta C2000 için klemens, register ve arıza tabloları `logs/kilavuz/tablo/delta-c2000_90.txt` dosyasında tamamlandı. Kılavuzdan okunan bu değerler donanimda dogrulanmadi.
- **Korunanlar:** Önceki denemede yazılan klemens tablosu ve ilk register ve arıza satırları yerinde.
- **Registerlar:** 305. sayfadaki `2206H`–`221FH` izleme adresleri eklendi (ayrılmış `221BH` hariç).
- **Arızalar:** 342–345. sayfalardaki `PGF3`–`CFrE` arası kodlar eklendi. Arıza numaraları `Pr.06-17` listesinden (175–176. sayfalar) dolduruldu.
- **Kılavuz tutarsızlığı:** `2119H` Bit4, kılavuzda Bit3 ile aynı metinle ("REV command") yazılmış. Tabloya bu notla girildi.
STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/delta-c2000_90.txt (git'te izlenmiyor)
Build/Test: `python logs/kilavuz/tablo.py ozet delta-c2000` → 0 hata, 0 şüpheli; `git status --short` → boş çıktı
Remaining: `ozet` hâlâ eksik bölüm olarak "Bağlantı şekilleri" ve "2 parametre listede yok" gösteriyor; bunlar bu üç tabloyla ilgili değil. Kılavuzda nedeni, çözümü veya numarası okunamayan hücreler `-` bırakıldı.
