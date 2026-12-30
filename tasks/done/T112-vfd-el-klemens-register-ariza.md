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


## Result (2026-12-30 13:50, haiku)
Local build: dotnet ok

STATUS: SUCCESS
Files changed: logs/kilavuz/parca/vfd-el-ek.json (yeni; terminals 26, registers 16, addressing, faults 36)
Build/Test: `python -I -c "import json; ..."` (JSON geçerli, dört alan dolu); `dotnet build MyG.DriveAssistant.slnx -v q -nologo` başarılı, 0 uyarı, 0 hata. Donanımda doğrulanmadı.
Remaining: Sayfa 21 tablosunda Frame A/B satır eşlemesi net değil, tork ve kablo değerleri doğrulanmalı. RS-485 pin ataması sayfa 20-24'te yok. Panel kodu metinde okunmayan arızalar (Low voltage, External Base Block, EEPROM, OV or LV, Temperature sensor error, PID arızaları) `? (ad)` olarak yazıldı. CF1.0, CF2.0, cF3.4, PtC1 ve cF3.3 için neden/çözüm sayfa 146-148'de yok ve notes'ta belirtildi. `page` değerleri kapsam aracının sayfa numarası (PDF sırası), basılı sayfa numarası değil.
