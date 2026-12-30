---
model: sonnet
max_turns: 28
---
# VFD-EL bağlantı şekilleri ve son denetim (8/8)

Amaç: önceki parçaların doğruluğunu ölçmek, şekilleri eklemek ve veriyi yayına almak.

## Dosyalar
- `logs/kilavuz/parca/vfd-el-*.json` (tamamını açma, python ile seç); kılavuz: `python logs/kilavuz/kapsam.py sayfa vfd-el <ilk> <son>`

## Yapılacak
1. `kapsam.py denetle vfd-el` ve `kapsam.py deger vfd-el` çalıştır, kalanları düzelt.
2. Her gruptan 3 parametre seç (toplam 33; önce 01.00-01.10, 02.00, 02.01, 04.05, 07.00, 09.01, 09.04). Ad, sınır, fabrika değeri, seçenekler ve `runChange`'i özet tabloyla (sayfa 31-50) karşılaştır. Hataları düzelt; hatalı çıkan grubun tamamını denetle.
3. `vfd-el-ek.json` içine `diagrams`: ana devre, kumanda NPN ve PNP, analog giriş, röle, RS-485. Kaynak sayfa 20-24. Klemens adları `terminals` ile aynı. Metinden kesin çıkmayan bağlantı yazılmaz; `notes`: "kılavuz sayfa N'deki şekille karşılaştır". Biçim: `vfd-e-ek.json` içindeki ilk şekil.
4. `kapsam.py birlestir vfd-el`: çıktı "tam" olmalı.
5. Sonuçta yaz: 33 örnekte kaç hata vardı, hangi tür. Bu sayı öteki seriler için model seçiminde kullanılacak.

## Kabul
- `Data/manuals/delta/vfd-el.json` `complete: true`, testler geçer.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo` ve `dotnet test --solution MyG.DriveAssistant.slnx --no-build`
