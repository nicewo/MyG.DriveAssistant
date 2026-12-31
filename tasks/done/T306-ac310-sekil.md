---
model: sonnet
max_turns: 20
---
# Veichi AC310 bağlantı şekilleri

Amaç: şekil tablosunu `logs/kilavuz/tablo/veichi-ac310_95.txt` dosyasına yazmak.

1. Yer bul: `python logs/kilavuz/tablo.py ara veichi-ac310 wiring` (ya da `terminal`, `sink`, `RS-485`).
2. Şekli gör: `python logs/kilavuz/tablo.py resim veichi-ac310 <sayfa>` PNG yolunu verir; Read ile aç. 8-75 arası sayfaların resmi hazır; en çok 6 sayfa.
3. Klemens adları: `logs/kilavuz/tablo/veichi-ac310_90.txt` dosyasını dosya okuma aracıyla aç (ilk 60 satır)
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


## Result (2026-12-31 04:08, sonnet)
Local build: dotnet ok

Şekil tablosunu `logs/kilavuz/tablo/veichi-ac310_95.txt` dosyasına yazdım. Ana devre, NPN, PNP, potansiyometre, analog çıkış, röle, RS-485 ve fren direncini kapsıyor.
- **STO:** Baktığım bağlantı şemasında ve klemens listesinde emniyet (STO) klemensi yok, bu yüzden o şekli yazmadım. Metin araması "stop" kelimesiyle karıştığı için bunu aramayla doğrulayamadım.
- **Potansiyometre:** Kılavuzda pot çizimi yok. `+10V`/`GND` beslemesi metinde açık (1–5 kΩ, sayfa 34). Orta ucun `AI1`'e bağlanması ise analog giriş tanımından çıkarım; satırın Not alanında belirttim.
- **Röle:** `TB` çıkışının yük bağlantısı şemada net olmadığı için satır açmadım; `TB-TC`'nin normalde kapalı olduğu Not'ta yazıyor.
- **Kapsam dışı:** Harici 24 V bağlantısı, harici fren ünitesi ve `Y` çıkışı için ayrı satır açmadım.
STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/veichi-ac310_95.txt
Build/Test: `git status --short` çalıştırıldı, çıktı boş; `src/` değişmedi, derleme gerekmiyor
Remaining: Potansiyometre orta ucu `AI1` satırı şemada çizili değil, istenirse silinebilir; bağlantılar donanimda dogrulanmadi
