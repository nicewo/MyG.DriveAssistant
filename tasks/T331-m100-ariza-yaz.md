---
model: haiku
max_turns: 20
---
# LS M100 arıza tablosu ve programa yazma (3/3)

Amaç: `logs/kilavuz/tablo/ls-m100_92.txt` dosyasına arıza tablosunu yazmak, sonra M100 verisini programa aktarmak.

Oku: `python logs/kilavuz/tablo.py sayfa ls-m100 230 233` (230-231 kodlar ve anlamları, 232-233 neden ve çözümler).
```
| Kod | No | Ad | Nedenler | Çözümler | Sayfa |
| OLt | - | Aşırı yük | Yük motor gücünden büyük; ... | ... | 230 |
```
Birden çok neden/çözüm `;` ile ayrılır. No kılavuzda yoksa `-`. Bütün kodlar yazılır.

Sonra `python logs/kilavuz/tablo.py ozet ls-m100`: 0 hata olmalı. Ardından `python logs/kilavuz/tablo.py yaz ls-m100`; çıktı `YAZILDI` olmalı, değilse çıktıyı yazıp dur.

## Kurallar
- Değer uydurulmaz; okunamayan hücre `-`. Hücre içinde `|` yok. Ad ve açıklama Türkçe, panel yazısı aynen.
- Sayfa sütununa `##### sayfa N` başlığındaki N yazılır. Başka sayfa okuma. manuals altındaki JSON elle düzenlenmez, tablo.py değişmez.
- Belgede ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`
