---
model: haiku
max_turns: 15
---
# V20, VFD-S, C2000, C200 eksik parametreler

Amaç: listede olmayan parametreleri eklemek.

## Dosyalar ve kodlar
- `siemens-v20`: P0949, P2174, P2273. Oku: `python logs/kilavuz/tablo.py sayfa siemens-v20 <n> <n> ile 226, 243, 255`. Yaz: `logs/kilavuz/tablo/siemens-v20_130.txt`
- `delta-vfd-s`: 2-15, 2-16, 2-17, 2-21, 2-22, 2-24, 2-28, 5-17, 7-10. Oku: `python logs/kilavuz/tablo.py sayfa delta-vfd-s <n> <n> ile 6-8, 128, 149`. Yaz: `logs/kilavuz/tablo/delta-vfd-s_130.txt`
- `delta-c2000`: 00-41, 00-42. Oku: `python logs/kilavuz/tablo.py sayfa delta-c2000 223 223`. Yaz: `logs/kilavuz/tablo/delta-c2000_130.txt`
- `delta-c200`: 02-37. Oku: `python logs/kilavuz/tablo.py sayfa delta-c200 150 151`. Yaz: `logs/kilavuz/tablo/delta-c200_130.txt`

## Yapılacak
1. Her seri için yalnız eksik kodları şu tabloya yaz (grup zaten var; adını `grep -h '^| <grup> |' logs/kilavuz/tablo/<id>_1*.txt | head -2` ile al):
```
| Grup | Ad | Açıklama |
| Grup | Kod | Ad | Sınır | Fabrika | Birim | Çalışırken | Seçenekler | Açıklama | Not | Adres | Sayfa |
```
Seçenekler `0=...; 1=...`; Çalışırken `evet` / `hayır` / `okunur`; Açıklama Türkçe tek cümle; Sayfa PDF sayfası.
2. Kod kılavuzda yalnız başvuru olarak geçiyor, tanımı yoksa satır yazma; `## KILAVUZDA YOK` başlığı altına kodu yaz.
3. `python logs/kilavuz/tablo.py ozet <id>`: bu kodlarla ilgili HATA kalmasın. Sonra `python logs/kilavuz/tablo.py yaz <id>`.

## Kurallar
- `src/` altındaki JSON elle düzenlenmez, yalnız `yaz` komutu yazar. Değer uydurulmaz.
- Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`
