---
model: sonnet
max_turns: 22
---
# Yaskawa V1000 klemens ve register

Amaç: iki tabloyu `logs/kilavuz/tablo/yaskawa-v1000_90.txt` dosyasına yazmak.

Yer bul: `python logs/kilavuz/tablo.py ara yaskawa-v1000 <kelime>` (sayfa listesi verir). Oku: `python logs/kilavuz/tablo.py sayfa yaskawa-v1000 <ilk> <son>`, toplam en çok 16 sayfa.
Olası klemens sayfaları: 55, 104, 185, 317, 321, 335, 395, 410. Olası register sayfaları: 8, 361, 365, 367, 376, 377, 410, 416.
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

Bitince `python logs/kilavuz/tablo.py ozet yaskawa-v1000`: bu tablolarla ilgili HATA kalmasın.

## Verify
`git status --short`
