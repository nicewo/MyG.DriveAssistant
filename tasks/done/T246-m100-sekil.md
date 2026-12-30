---
model: sonnet
max_turns: 20
---
# LS M100 bağlantı şekilleri

Amaç: şekil tablosunu `logs/kilavuz/tablo/ls-m100_95.txt` dosyasına yazmak.

1. Yer bul: `python logs/kilavuz/tablo.py ara ls-m100 wiring` (ya da `terminal`, `sink`, `RS-485`).
2. Şekli gör: `python logs/kilavuz/tablo.py resim ls-m100 <sayfa>` PNG yolunu verir; Read ile aç. 8-75 arası sayfaların resmi hazır; en çok 6 sayfa.
3. Klemens adları: `logs/kilavuz/tablo/ls-m100_90.txt` dosyasını dosya okuma aracıyla aç (ilk 60 satır)
```
| Şekil | Nereden | Nereye | Bağlantı | Etiket | Not | Sayfa |
| Ana devre | R/L1 | Şebeke L1 | şalter | NFB, ardından MC | - | 43 |
```
Kurallar
- Şekiller: Ana devre; Dijital girişler NPN; Dijital girişler PNP; Analog giriş (potansiyometre); Analog çıkış; Röle çıkışı; RS-485; varsa Fren direnci ve Emniyet (STO). Kılavuzda olmayan şekil yazılmaz.
- Her kablo bir satır. Nereden: sürücü klemensi, klemens tablosundaki adla birebir aynı.
- Bağlantı: kablo, kontak, köprü, pot, röle, direnç, ekran, şalter, kontaktör.
- Net görünmeyen bağlantı yazılmaz, uydurulmaz. STO köprüsünün fabrikada takılı olup olmadığı Not'a yazılır.
- Değer uydurulmaz; okunamayan hücre `-`, Not: `Kılavuzdan okunamadı`. Hücre içinde `|` yok, ondalık nokta.
- `src/` değişmez. Belgede ve commit metninde yapay zekâ adı geçmez.

## Verify
`git status --short`


## Result (2026-12-31 00:16, sonnet)
Local build: dotnet ok

Şekil tablosu `logs/kilavuz/tablo/ls-m100_95.txt` dosyasına yazıldı. Değerler kılavuzdan alındı; bağlantılar donanimda dogrulanmadi.
- **Klemens tablosu yok:** `ls-m100_90.txt` bulunamadı. Klemens adlarını kılavuzun 34, 38, 39 ve 40. sayfalarından aldım.
- **Sayfa numaraları:** `Sayfa` sütunu PDF sayfa numarasıdır, basılı numara değil.
- **STO:** Açtığım sayfalarda STO klemensi görmedim, bu yüzden Emniyet şekli yazmadım.
- **RS-485:** Kılavuz SG toprağının bağlanmasını istiyor ama okuduğum sayfalarda SG pin numarası yok. Bunun için satır eklemedim.
- **Röle ve analog çıkış:** Karşı uçlar ("Harici arıza sinyal devresi", "Harici cihaz") genel adlandırmadır; kılavuz şekli bu dış bağlantıları göstermiyor.
- **Görsel sınırı:** Görevdeki en çok 6 sayfa sınırına uydum.
STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/ls-m100_95.txt
Build/Test: `git status --short` çalıştırıldı, çıktı boş; `src/` değişmediği için build/test yapılmadı
Remaining: `ls-m100_90.txt` yok, klemens adları onunla karşılaştırılamadı; RS-485 SG pin numarası bulunamadı
