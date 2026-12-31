---
model: haiku
max_turns: 15
---
# Mitsubishi FR-E700 arıza kodları

Amaç: arıza tablosunu `logs/kilavuz/tablo/mitsubishi-fr-e700_91.txt` dosyasına yazmak.

Olası sayfalar: 532, 535, 536, 538, 541, 544, 545, 546. Kesin yer: `python logs/kilavuz/tablo.py ara mitsubishi-fr-e700 overcurrent`. Oku: `python logs/kilavuz/tablo.py sayfa mitsubishi-fr-e700 <ilk> <son>`; her seferinde en çok 8 sayfa, toplam en çok 30.
```
| Kod | No | Ad | Nedenler | Çözümler | Sayfa |
| ocA | 1 | Hızlanmada aşırı akım | Yük ağır; Süre kısa | Süreyi uzat | 250 |
```
Kurallar
- Panelde görünen bütün arıza kodları yazılır, panel yazısı aynen. Liste 80'den uzunsa parça parça ekle.
- Aynı kod ve numara iki kez yazılmaz. Ad, neden ve çözüm Türkçe ve kısa. Numara yoksa `-`.
- Değer uydurulmaz; okunamayan hücre `-`, Not: `Kılavuzdan okunamadı`. Hücrede `|` yok, ondalık nokta.
- `src/` değişmez. Belge ve commit metninde yapay zekâ adı geçmez.

Bitince `python logs/kilavuz/tablo.py ozet mitsubishi-fr-e700`: arıza tablosuyla ilgili HATA kalmasın.

## Verify
`git status --short`


## Result (2026-12-31 21:22, haiku)
Local build: dotnet ok

Arıza tablosu `logs/kilavuz/tablo/mitsubishi-fr-e700_91.txt` yazıldı: 49 satır, sayfa 532–546 okundu. `ozet` çıktısında arıza tablosuyla ilgili HATA yok (0 hata). Listelenen şüpheli kayıtlar parametre tablosuna ait, bu dosyayla ilgili değil.
Seçimler:
- **Sayfa sütunu:** `tablo.py` indeksi (532–546) kullanıldı, kılavuzun `7-x` sayfa numarası değil.
- **Kod sütunu:** FR-PU04 ekranındaki yazı yazıldı. FR-PU04'te `Fault 14` gösteren kodlarda (E.ILF, E.PE2, E.IOH, E.AIE, E.USB, E.SAF) kod adı korunup Ad sütununa `(FR-PU04: Fault 14)` eklendi.
- **Tekilleştirme:** E.OP1 ve E.1 hem EC hem ENE modelinde geçtiği için birer satır yapıldı, sayfa sütununda iki sayfa yazıldı.
- **No sütunu:** Kılavuzda numara olmadığı için `-`.
- **FR-PU07 yazıları:** Tabloya alınmadı; yalnızca FR-PU04 kodları yazıldı.
`logs/` `.gitignore` içinde olduğu için `git status --short` boş çıkıyor. Dosya diskte mevcut, git'e girmiyor.
Files changed: logs/kilavuz/tablo/mitsubishi-fr-e700_91.txt (yeni, git-ignored)
Build/Test: `python logs/kilavuz/tablo.py sayfa mitsubishi-fr-e700 530 537`, `... 538 545`, `... 546 546`, `python logs/kilavuz/tablo.py ozet mitsubishi-fr-e700` (0 HATA), `git status --short` (boş, dosya ignore'da), `git check-ignore -v` ile ignore doğrulandı
Remaining: Yok. Yalnızca sayfa numaraları indeks olarak yazıldı; kılavuz sayfası (7-x) istenirse değiştirilebilir.
STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/mitsubishi-fr-e700_91.txt
Build/Test: tablo.py sayfa 530-546 okundu; tablo.py ozet mitsubishi-fr-e700 → 0 hata; git status --short boş (logs/ .gitignore'da), git check-ignore doğrulandı
Remaining: none
