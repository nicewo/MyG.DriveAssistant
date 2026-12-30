---
model: haiku
max_turns: 15
---
# VFD-EL klemens, register ve arıza kodları (7/8)

Amaç: kılavuzun klemens, haberleşme register'ı ve arıza tablolarını veri dosyasına geçirmek.

## Dosyalar
- Klemens: sayfa 20-24. Register: sayfa 109-112. Arıza: sayfa 146-148.
- Okuma: `python logs/kilavuz/kapsam.py sayfa vfd-el <ilk> <son>`
- Biçim örneği: `logs/kilavuz/parca/vfd-e-ek.json` (yalnız ilk 60 satır; değerleri ALMA, başka sürücü)
- Çıktı: `logs/kilavuz/parca/vfd-el-ek.json`: `terminals`, `registers`, `addressing`, `faults`

## Yapılacak
- `terminals`: güç, kumanda, haberleşme klemenslerinin hepsi, gerilim/akım sınırlarıyla.
- `registers`: 2000H, 2100H ve sonrası, bit anlamlarıyla. Ölçek yalnız kılavuzda yazıyorsa.
- `faults`: panel yazısı, ad, nedenler, çözümler. Panel yazısı metinde okunmuyorsa kod `? (ad)` yazılır, tahmin edilmez.
- Yalnız kılavuzda görülen yazılır. Okunamayan değer UYDURULMAZ: `notes`'a "Kılavuzdan okunamadı, sayfa N".
- Açıklama kendi Türkçe cümlemizle, 1-2 kısa cümle; kılavuz cümlesi çevrilip kopyalanmaz. Kod, sayı, birim, klemens ve panel yazısı aynen kalır.
- Yalnız `logs/kilavuz/parca/` altına yazılır; `src/` değişmez. Belgede ve commit metninde yapay zekâ adı geçmez.

## Kabul
- Dosya geçerli JSON, dört alan da dolu.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo`
