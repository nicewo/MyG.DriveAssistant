---
model: haiku
max_turns: 28
---
# Mitsubishi FR-D700 klemens, register, arıza

Amaç: üç tabloyu `logs/kilavuz/tablo/mitsubishi-fr-d700_90.txt` dosyasına yazmak.

Yer bul: `python logs/kilavuz/tablo.py ara mitsubishi-fr-d700 <kelime>` (sayfa listesi verir; ör. `control terminal`, `2103H`, `3000H`, `overcurrent`). Oku: `python logs/kilavuz/tablo.py sayfa mitsubishi-fr-d700 <ilk> <son>`, toplam en çok 20 sayfa.
```
| Ad | Bölüm | Açıklama | Sınır | Sayfa |
| MI1 | kumanda | Çok fonksiyonlu giriş 1 | 24 V DC | 30 |
| Bölüm | Adres | Ad | Erişim | Ölçek | Birim | Açıklama | Bitler | Sayfa |
| izleme | 2103H | Çıkış frekansı | R | 0.01 | Hz | - | - | 238 |
| Kod | No | Ad | Nedenler | Çözümler | Sayfa |
| ocA | 1 | Hızlanmada aşırı akım | Yük ağır; Süre kısa | Süreyi uzat | 250 |
```
Kurallar
- Klemens bölümü: güç / kumanda / haberleşme. Register bölümü: komut / izleme / arıza; erişim R / W / RW; bitler `0=...; 1=...`. Ölçek yalnız kılavuzda yazıyorsa.
- Üç tablonun bütün satırları yazılır. Ad ve açıklama Türkçe; panel yazısı aynen.
- Değer uydurulmaz; okunamayan hücre `-`, Not: `Kılavuzdan okunamadı`. Hücre içinde `|` yok, ondalık nokta.
- `src/` değişmez. Belgede ve commit metninde yapay zekâ adı geçmez.

Bitince `python logs/kilavuz/tablo.py ozet mitsubishi-fr-d700`: bu tablolarla ilgili HATA kalmasın.

## Verify
`git status --short`


## Result (2026-12-30 23:08, opus)
Local build: dotnet ok

Önceki denemeden kalan tabloyu baştan yazdım, çünkü üç sorun vardı:
- **Sayfa numaraları:** çoğu yanlış sayfayı gösteriyordu.
- **Adresler:** Modbus register'ları yerine Mitsubishi bilgisayar bağlantısı komut kodları (HED, H6F gibi) yazılmıştı.
- **Eksikler:** S1, S2, SO ve SC klemensleri yoktu; 19 arızanın neden ve çözümü boştu.
`tablo.py ozet` artık klemens, register ve arıza tablolarında hata vermiyor.
Kararlar:
- Arıza `No` sütununda kayıttaki kodun ondalık karşılığı var (H10 = 16), çünkü aktarma betiği `HC0` gibi kodları 0 okuyor.
- 40009 ve 40010, okuma ve yazma anlamları farklı olduğu için ikişer satır.
- Parametrelerin kendi adresleri (41000 + Pr) register tablosunda yok; bunlar parametre tablolarının konusu.
STATUS: SUCCESS
Files changed: logs/kilavuz/tablo/mitsubishi-fr-d700_90.txt (git status'ta görünmüyor)
Build/Test: `python logs/kilavuz/tablo.py ozet mitsubishi-fr-d700` → bu üç tabloda HATA yok; `git status --short` → yalnız önceden değişmiş `tasks/` dosyaları, `src/` değişmedi
Remaining: Parametre tablolarında 4 HATA var (Pr.902, 904, 922, 923 iki kez ve farklı yazılmış), bu görevin dışında ama `yaz` komutunu engeller. 40014/40015 ölçeği okunan sayfada yazmadığı için `-` bırakıldı. Register'lar donanimda dogrulanmadi.
