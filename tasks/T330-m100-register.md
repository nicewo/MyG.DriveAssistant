---
model: haiku
max_turns: 15
---
# LS M100 register tablosu (2/3)

Amaç: `logs/kilavuz/tablo/ls-m100_91.txt` dosyasına ortak alan register tablosunu yazmak.

Oku: `python logs/kilavuz/tablo.py sayfa ls-m100 198 200` (8.4 Compatible Common Area Parameter, 0x0000'dan başlar).
```
| Bölüm | Adres | Ad | Erişim | Ölçek | Birim | Açıklama | Bitler | Sayfa |
| izleme | 0x000A | Çıkış frekansı | R | 0.01 | Hz | - | - | 199 |
```
Bölüm: komut / izleme / arıza; erişim R / W / RW; bitler `B0=...; B1=...` biçiminde, sayfadaki anlamıyla. Adres aynen `0x....`. Bütün satırlar yazılır.

## Kurallar
- Değer uydurulmaz; okunamayan hücre `-`. Hücre içinde `|` yok, ondalık nokta. Ad ve açıklama Türkçe, panel yazısı aynen.
- Sayfa sütununa `##### sayfa N` başlığındaki N yazılır. Başka sayfa okuma.
- `src/` değişmez. Belgede ve commit metninde yapay zekâ adı geçmez.

Bitince `python logs/kilavuz/tablo.py ozet ls-m100`: yazdığın tabloyla ilgili HATA kalmasın.

## Verify
`git status --short`
