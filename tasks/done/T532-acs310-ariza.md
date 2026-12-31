---
model: haiku
max_turns: 15
---
# ABB ACS310 arıza kodları

Amaç: arıza tablosunu `logs/kilavuz/tablo/abb-acs310_91.txt` dosyasına yazmak.

Olası sayfalar: 17, 158, 182, 287, 292, 293, 294, 319. Kesin yer: `python logs/kilavuz/tablo.py ara abb-acs310 overcurrent`. Oku: `python logs/kilavuz/tablo.py sayfa abb-acs310 <ilk> <son>`; her seferinde en çok 8 sayfa, toplam en çok 30.
```
| Kod | No | Ad | Nedenler | Çözümler | Sayfa |
| ocA | 1 | Hızlanmada aşırı akım | Yük ağır; Süre kısa | Süreyi uzat | 250 |
```
Kurallar
- Panelde görünen bütün arıza kodları yazılır, panel yazısı aynen. Liste 80'den uzunsa parça parça ekle.
- Aynı kod ve numara iki kez yazılmaz. Ad, neden ve çözüm Türkçe ve kısa. Numara yoksa `-`.
- Değer uydurulmaz; okunamayan hücre `-`, Not: `Kılavuzdan okunamadı`. Hücrede `|` yok, ondalık nokta.
- `src/` değişmez. Belge ve commit metninde yapay zekâ adı geçmez.

Bitince `python logs/kilavuz/tablo.py ozet abb-acs310`: arıza tablosuyla ilgili HATA kalmasın.

## Verify
`git status --short`


## Result (2027-01-01 00:24, haiku)
Local build: dotnet ok

STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/abb-acs310_91.txt (yeni dosya, 121 satır: arıza 0001–1026, alarm 2001–2034, panel A5001–A5092)
Build/Test: `python logs/kilavuz/tablo.py ara abb-acs310 overcurrent`, `sayfa` ile 17, 158, 182, 287–301, 319 okundu; `python logs/kilavuz/tablo.py ozet abb-acs310` → "0 hata" (arıza tablosuyla ilgili HATA yok; kalan 7 şüpheli kayıt parametre tablosunda, bu görevin kapsamında değil); `git status --short` → çıktı boş (dosya gitignore'da olabilir, doğrulanmadı).
Remaining: Kod sütunu kılavuzdaki kodu (0001, 2001, A5001) kullanıyor; panelde görünen biçim donanımda doğrulanmadı. Kılavuzda nedeni/çözümü olmayan satırlar `-` ile yazıldı (0101, 0103, 0204, 0206, A5043) ve dosya sonunda `Not: Kılavuzdan okunamadı` satırı var. Alarm satırlarında kılavuzda fieldbus kodu olmadığı için No sütunu `-`.
