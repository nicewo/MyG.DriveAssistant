---
model: sonnet
max_turns: 22
---
# Siemens G120 CU240E-2 klemens ve register

Amaç: iki tabloyu `logs/kilavuz/tablo/siemens-g120-cu240e2_90.txt` dosyasına yazmak.

Yer bul: `python logs/kilavuz/tablo.py ara siemens-g120-cu240e2-isletme <kelime>` (sayfa listesi verir). Oku: `python logs/kilavuz/tablo.py sayfa siemens-g120-cu240e2-isletme <ilk> <son>`, toplam en çok 16 sayfa.
Olası klemens sayfaları: 7, 39, 47, 56, 66, 94, 124, 301. Olası register sayfaları: 142, 143, 144, 145, 146, 147, 148.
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
- Bu tabloların sayfa numaraları `siemens-g120-cu240e2-isletme` belgesinindir; dosyanın başına ekle: `| Başlık | Revizyon | Adresleme |` ve `| Siemens G120 CU240E-2 | - | Klemens, register ve şekil sayfaları işletme / hızlı kılavuzdandır. |`
- Değer uydurulmaz; okunamayan hücre `-`, Not: `Kılavuzdan okunamadı`. Hücrede `|` yok, ondalık nokta.
- `src/` değişmez. Belge ve commit metninde yapay zekâ adı geçmez.

Bitince `python logs/kilavuz/tablo.py ozet siemens-g120-cu240e2`: bu tablolarla ilgili HATA kalmasın.

## Verify
`git status --short`
