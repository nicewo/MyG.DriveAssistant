---
model: haiku
max_turns: 15
---
# Delta CFP2000 arıza kodları

Amaç: arıza tablosunu `logs/kilavuz/tablo/delta-cfp2000_91.txt` dosyasına yazmak.

Olası sayfalar: 93, 186, 187, 344, 349, 471, 472, 584. Kesin yer: `python logs/kilavuz/tablo.py ara delta-cfp2000 overcurrent`. Oku: `python logs/kilavuz/tablo.py sayfa delta-cfp2000 <ilk> <son>`; her seferinde en çok 8 sayfa, toplam en çok 30.
```
| Kod | No | Ad | Nedenler | Çözümler | Sayfa |
| ocA | 1 | Hızlanmada aşırı akım | Yük ağır; Süre kısa | Süreyi uzat | 250 |
```
Kurallar
- Panelde görünen bütün arıza kodları yazılır, panel yazısı aynen. Liste 80'den uzunsa parça parça ekle.
- Aynı kod ve numara iki kez yazılmaz. Ad, neden ve çözüm Türkçe ve kısa. Numara yoksa `-`.
- Değer uydurulmaz; okunamayan hücre `-`, Not: `Kılavuzdan okunamadı`. Hücrede `|` yok, ondalık nokta.
- `src/` değişmez. Belge ve commit metninde yapay zekâ adı geçmez.

Bitince `python logs/kilavuz/tablo.py ozet delta-cfp2000`: arıza tablosuyla ilgili HATA kalmasın.

## Verify
`git status --short`


## Result (2026-12-31 18:36, haiku)
Local build: dotnet ok

STATUS: SUCCESS
Arıza tablosu `logs/kilavuz/tablo/delta-cfp2000_91.txt` dosyasına yazıldı: kılavuzun 14. bölümündeki 79 arıza kodu (sayfa 410–418).
- Önceki denemede hiçbir değişiklik yoktu; `git status` ve `git diff --stat` boştu, sıfırdan yazıldı.
- Görevde verilen olası sayfaların çoğu arıza tablosu değildi. 93 (opsiyonel aksesuar), 186–187 (klavye kopyalama hataları) kontrol edildi ve eledi. 344, 349, 471, 472, 584 okunmadı. `ara ... overcurrent` boş döndü; tablo `over-current` ve `Corrective` aramalarıyla 410'da bulundu.
- Kod sütunu kılavuzdaki `ID / Abbreviate error code` yazımı. Ad, neden ve çözüm kılavuzdan alınıp kısaltılarak Türkçeye çevrildi; değer uydurulmadı.
- Kılavuzda neden/çözüm metni olmayan satırlar `-` ile işaretlendi, altına `Not: Kılavuzdan okunamadı` satırı eklendi. No 75 için kod yazısı kılavuzda yoktu; kod `-` bırakıldı.
- `python logs/kilavuz/tablo.py ozet delta-cfp2000`: 0 HATA. Çıkan 3 ŞÜPHELİ satırı parametre tablosuyla ilgili (03-00, 09-04, 13-01~13-99), arıza tablosuyla ilgili değil.
- `logs/` `.gitignore` dosyasında olduğu için `git status --short` çıktısı boş. Dosya `git check-ignore` ile doğrulandı; `src/` değişmedi, commit yapılmadı.
Files changed: logs/kilavuz/tablo/delta-cfp2000_91.txt (git-ignored)
Build/Test: `python logs/kilavuz/tablo.py ara delta-cfp2000 overcurrent` → []; `sayfa` 93, 186–187, 410–419; `ozet delta-cfp2000` → 0 HATA; `git status --short` → boş (logs/ ignored); `git check-ignore -v` → .gitignore:27 logs/
Remaining: Olası sayfalar 344, 349, 471, 472, 584 okunmadı, arıza tablosu olup olmadığı doğrulanmadı. Kılavuzda çözümü olmayan 26 satır `-` olarak bırakıldı; bunlar donanımda doğrulanmadı.
