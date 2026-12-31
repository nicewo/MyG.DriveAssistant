---
model: sonnet
max_turns: 22
---
# Schneider ATV320 klemens ve register

Amaç: iki tabloyu `logs/kilavuz/tablo/schneider-atv320_90.txt` dosyasına yazmak.

Yer bul: `python logs/kilavuz/tablo.py ara schneider-atv320 <kelime>` (sayfa listesi verir). Oku: `python logs/kilavuz/tablo.py sayfa schneider-atv320 <ilk> <son>`, toplam en çok 16 sayfa.
Olası klemens sayfaları: 28, 31, 181, 182, 189, 191, 192, 291. Olası register sayfaları: 58, 72, 73, 77, 78, 81, 82, 83.
```
| Ad | Bölüm | Açıklama | Sınır | Sayfa |
| MI1 | kumanda | Çok fonksiyonlu giriş 1 | 24 V DC | 30 |
| Bölüm | Adres | Ad | Erişim | Ölçek | Birim | Açıklama | Bitler | Sayfa |
| izleme | 2103H | Çıkış frekansı | R | 0.01 | Hz | - | - | 238 |
```
Kurallar
- Klemens bölümü: güç / kumanda / haberleşme; bütün klemensler yazılır.
- Bölüm: komut / izleme / arıza. Erişim R / W / RW. Bitler `0=...; 1=...`. Ölçek yalnız kılavuzda yazıyorsa. Çalıştırma komutu, frekans yazma, durum, çıkış frekansı, akım, gerilim, devir ve arıza kodu mutlaka olsun.
- Adres kılavuzda basıldığı gibi. Kılavuzda register listesi hiç yoksa o tabloyu yazma, sonuçta söyle; başka kaynaktan doldurma.
- Değer uydurulmaz; okunamayan hücre `-`, Not: `Kılavuzdan okunamadı`. Hücrede `|` yok, ondalık nokta.
- `src/` değişmez. Belge ve commit metninde yapay zekâ adı geçmez.

Bitince `python logs/kilavuz/tablo.py ozet schneider-atv320`: bu tablolarla ilgili HATA kalmasın.

## Verify
`git status --short`


## Result (2026-12-31 23:03, sonnet)
Local build: dotnet ok

Klemens tablosunu `logs/kilavuz/tablo/schneider-atv320_90.txt` dosyasına yazdım; register tablosunu yazmadım.
- **Register:** Bu programlama kılavuzunda genel bir register listesi bulamadım. Haberleşme parametreleri için ayrı "Communication Parameters Manual"a yönlendiriyor (s.180).
  - Aramada adres basılı tek sayfa s.313 çıktı. Orada yalnız TDC (zaman gecikmeli kontrol) parametrelerinin lojik adresleri var.
  - Çalıştırma komutu, frekans yazma, durum ve akım gibi zorunlu kalemlerin adresi bulunmadığı için tabloyu boş bıraktım. Başka kaynaktan doldurmadım.
  - Özet bu yüzden "Register adresleri"ni hâlâ eksik gösteriyor.
- **Klemensler:** Liste, kılavuzdaki PTC bağlantı çizimi (s.325), hat kontaktörü devresi (s.275) ve metinlerden derlendi; kılavuzda toplu bir klemens tablosu görmedim. Güç klemensleri eksik olabilir (örneğin fren direnci ucu incelediğim sayfalarda geçmiyor). Kurulum kılavuzuyla karşılaştırılmalı; donanimda dogrulanmadi.
STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/schneider-atv320_90.txt
Build/Test: `python logs/kilavuz/tablo.py ozet schneider-atv320`: 0 hata, 22 şüpheli (hiçbiri klemens tablosuyla ilgili değil), "Klemens tablosu" artık eksik değil. `git status --short`: çıktı boş.
Remaining: Register tablosu için Schneider ATV320 Communication Parameters Manual gerekli. Özetteki diğer eksikler (bazı parametreler, bağlantı şekilleri, arıza kodları) bu görevin dışında.
