---
model: sonnet
max_turns: 22
---
# Danfoss FC 51 klemens ve register

Amaç: iki tabloyu `logs/kilavuz/tablo/danfoss-fc51_90.txt` dosyasına yazmak.

Yer bul: `python logs/kilavuz/tablo.py ara danfoss-fc51-isletme <kelime>` (sayfa listesi verir). Oku: `python logs/kilavuz/tablo.py sayfa danfoss-fc51-isletme <ilk> <son>`, toplam en çok 16 sayfa.
Olası klemens sayfaları: 12, 15, 18, 19, 21, 27, 28, 29. Olası register sayfaları (belge `danfoss-fc51`): 67.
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
- Bu tabloların sayfa numaraları `danfoss-fc51-isletme` belgesinindir; dosyanın başına ekle: `| Başlık | Revizyon | Adresleme |` ve `| Danfoss FC 51 | - | Klemens, register ve şekil sayfaları işletme / hızlı kılavuzdandır. |`
- Değer uydurulmaz; okunamayan hücre `-`, Not: `Kılavuzdan okunamadı`. Hücrede `|` yok, ondalık nokta.
- `src/` değişmez. Belge ve commit metninde yapay zekâ adı geçmez.

Bitince `python logs/kilavuz/tablo.py ozet danfoss-fc51`: bu tablolarla ilgili HATA kalmasın.

## Verify
`git status --short`
