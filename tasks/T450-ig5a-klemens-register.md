---
model: sonnet
max_turns: 22
---
# LS iG5A klemens ve register

Amaç: iki tabloyu `logs/kilavuz/tablo/ls-ig5a_90.txt` dosyasına yazmak.

Yer bul: `python logs/kilavuz/tablo.py ara ls-ig5a <kelime>` (sayfa listesi verir). Oku: `python logs/kilavuz/tablo.py sayfa ls-ig5a <ilk> <son>`, toplam en çok 16 sayfa.
Olası klemens sayfaları: 22, 24, 26, 105, 106, 123, 125, 137. Olası register sayfaları: 65, 72, 73, 133, 157, 159, 160, 162.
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

Bitince `python logs/kilavuz/tablo.py ozet ls-ig5a`: bu tablolarla ilgili HATA kalmasın.

## Verify
`git status --short`
