---
model: sonnet
max_turns: 22
---
# Siemens G120C klemens ve register

Amaç: iki tabloyu `logs/kilavuz/tablo/siemens-g120c_90.txt` dosyasına yazmak.

Yer bul: `python logs/kilavuz/tablo.py ara siemens-g120c-isletme <kelime>` (sayfa listesi verir). Oku: `python logs/kilavuz/tablo.py sayfa siemens-g120c-isletme <ilk> <son>`, toplam en çok 16 sayfa.
Olası klemens sayfaları: 9, 62, 67, 69, 70, 80, 170, 386. Olası register sayfaları: ara (Modbus, register, 2103H).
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
- Bu tabloların sayfa numaraları `siemens-g120c-isletme` belgesinindir; dosyanın başına ekle: `| Başlık | Revizyon | Adresleme |` ve `| Siemens G120C | - | Klemens, register ve şekil sayfaları işletme / hızlı kılavuzdandır. |`
- Değer uydurulmaz; okunamayan hücre `-`, Not: `Kılavuzdan okunamadı`. Hücrede `|` yok, ondalık nokta.
- `src/` değişmez. Belge ve commit metninde yapay zekâ adı geçmez.

Bitince `python logs/kilavuz/tablo.py ozet siemens-g120c`: bu tablolarla ilgili HATA kalmasın.

## Verify
`git status --short`
