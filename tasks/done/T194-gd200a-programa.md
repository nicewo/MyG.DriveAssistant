---
model: haiku
max_turns: 18
---
# INVT GD200A verisini programa yaz

1. `python logs/kilavuz/tablo.py ozet invt-gd200a`
2. HATA ve SUPHELI satırlarını kılavuza bakarak düzelt: `python logs/kilavuz/tablo.py sayfa invt-gd200a <n> <n>`; tablolar `logs/kilavuz/tablo/invt-gd200a_*.txt` (tamamını açma, `grep -n` ile satırı bul). En çok 2 tur.
3. `python logs/kilavuz/tablo.py yaz invt-gd200a`

Kurallar
- `src/` altındaki JSON elle düzenlenmez, yalnız 3. adım yazar. Şüpheliyi susturmak için değer uydurulmaz.
- Bağlantı şekilleri bu işin dışında; "eksik: Bağlantı şekilleri" normaldir.
- YAZILMADI çıkarsa `ozet` çıktısını `logs/kilavuz/tablo/kalan-invt-gd200a.md` dosyasına kaydet ve işi öyle bitir; sonuçta "yazılmadı" de.
- Belgede ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet test --solution MyG.DriveAssistant.slnx`


## Result (2026-12-30 20:38, sonnet)
Local build: dotnet ok

GD200A verisi yazıldı: `src/MyG.DriveAssistant.Core/Data/manuals/invt/gd200a.json`, 429 parametre, 0 hata, 0 şüpheli. 639 testin hepsi geçti.
- **Düzeltme:** 11 hatanın hepsi, birler/onlar basamağıyla kodlanan parametrelerde seçenek değerlerinin tekrar etmesiydi (P08.21, P08.40–42, P08.44, P08.47, P09.13, P11.05, P11.08, P11.13, P11.16).
- **Yöntem:** Bu satırlarda seçenek sütununu `-` yaptım. Seçenek metnini eksiltmeden açıklamaya "Basamak seçenekleri — …" olarak taşıdım; tablolarda daha önce de kullanılan bir biçim. Uydurma değer eklemedim.
- **Sonuç:** Bu 11 parametrede programda seçenek listesi çıkmayacak, basamak anlamları açıklama metninde görünecek.
STATUS: SUCCESS
Files changed: `src/MyG.DriveAssistant.Core/Data/manuals/invt/gd200a.json` (yeni); `logs/kilavuz/tablo/invt-gd200a_107.txt` ve `invt-gd200a_108.txt` (git durumunda görünmüyor)
Build/Test: `dotnet test --solution MyG.DriveAssistant.slnx -v q` → 639/639 başarılı
Remaining: "Bağlantı şekilleri" bölümü eksik (bu işin dışında)
