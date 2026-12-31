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
