---
model: sonnet
max_turns: 25
---
# Fuji FRENIC-Mini C2: y parametreleri ve register adresleri

1. y01-y99: `python logs/kilavuz/tablo.py sayfa fuji-frenic-mini-c2 176 176`, 220, gerekirse 321-324. Yaz: `logs/kilavuz/tablo/fuji-frenic-mini-c2_130.txt`
```
| Grup | Ad | Açıklama |
| y | Haberleşme | - |
| Grup | Kod | Ad | Sınır | Fabrika | Birim | Çalışırken | Seçenekler | Açıklama | Not | Adres | Sayfa |
```
En az y01, y02, y04, y06, y08, y10 olsun. Seçenekler `0=...; 1=...`.
2. Register: ayrı kılavuz `fuji-frenic-mini-c2-rs485`. S (komut), M ve W (izleme) kodlarını bul: `python logs/kilavuz/tablo.py ara fuji-frenic-mini-c2-rs485 "output frequency"`; en çok 12 sayfa oku. Yaz: `logs/kilavuz/tablo/fuji-frenic-mini-c2_91.txt`
```
| Bölüm | Adres | Ad | Erişim | Ölçek | Birim | Açıklama | Bitler | Sayfa |
```
Modbus adresi = grup kodu × 256 + numara; grup kodları kılavuzun adres bölümündedir (S, M, W). Kılavuzda doğrula, `0x....` yaz; kodu Açıklama'ya koy.
3. `python logs/kilavuz/tablo.py ozet fuji-frenic-mini-c2`, HATA kalmasın; `python logs/kilavuz/tablo.py yaz fuji-frenic-mini-c2`.

Kurallar
- Bölüm: komut / izleme / arıza. Erişim R / W / RW. Bitler `0=...; 1=...`. Ölçek yalnız kılavuzda yazıyorsa. Çalıştırma komutu, frekans yazma, durum, çıkış frekansı, akım, gerilim, devir ve arıza kodu mutlaka olsun.
- Değer uydurulmaz. `src/` JSON'u elle düzenlenmez. Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`
