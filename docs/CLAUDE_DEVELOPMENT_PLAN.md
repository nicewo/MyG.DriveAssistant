# MyG Drive Assistant — geliştirme planı

## Amaç
Sahadaki teknisyenin inverter devreye almasını hızlandırmak ve hatayı azaltmak. Çok markalı (Delta, Veichi, Siemens, ABB, Mitsubishi), Türkçe ve **uygulama odaklı**: kullanıcı "ne çalıştıracağını" seçer; program bağlantı şemasını, parametre tarifini ve adımları verir; istenirse RS485/Modbus ile sürücüye yazar. Üreticilerin kendi araçlarından farkı: tek marka/parametre listesi değil, çok marka + uygulama tarifi + şema + rapor.

## Kararlar
- Ayrı uygulama (MyG Com Manager'dan bağımsız). Modbus katmanı Com Manager'dan kopyalandı: `Core/Modbus` (RTU/ASCII master, otomatik algılama planı, toplu okuma/yazma, CSV yedek). Değişiklikler iki repoda ayrı yürür.
- WPF / .NET 10, MVVM (CommunityToolkit.Mvvm), Velopack + GitHub Releases ile oto güncelleme, tasarım MyG Com Manager / HMI VNC Paneli şablonu (koyu antrasit + elektrik mavisi + turuncu).
- Kılavuz PDF'leri gömülmez (telif). Parametre adresleri/aralıkları teknik veri olarak JSON'da, açıklamalar bizim Türkçe metnimiz, resmi kılavuza URL.

## Güvenlik ilkeleri (değiştirilemez)
1. Yazmadan önce ilgili parametreler otomatik yedeklenir (CSV/JSON).
2. Yazılacak fark (eski → yeni) gösterilir, onay alınır.
3. Yazılan her değer geri okunur ve doğrulanır; uyuşmayan işaretlenir.
4. Program asla start / run komutu göndermez; motoru kullanıcı çalıştırır.
5. STO ve emniyet fonksiyonları sihirbazla değiştirilmez, yalnız tarif edilir.
6. Fabrika ayarına döndürme gibi geri alınamaz işlemler ayrı ve açık onaylı.

## Veri modeli (taslak)
- **Sürücü profili** (`profiles/<marka>/<seri>.json`): marka, seri, model aralığı, haberleşme (protokol, varsayılan baud/format/slave, RS485'i panelden açmak için gereken parametreler), kimlik okuma (FC43 ya da register), parametreler [kod, ad, Modbus adresi, ölçek, birim, min/max, seçenekler, okunur/yazılır, yazmak için sürücü durması gerekir mi], klemensler [ad, tip (DI/AI/AO/DO/röle/24V/COM), açıklama], kılavuz URL'leri.
- **Uygulama tarifi**: ad, açıklama, gerekli girişler (motor etiketi, hız kaynağı, rampa süreleri…), parametre atamaları (sabit değer ya da motor etiketinden formül), klemens bağlantıları (şema çizimi için), adım adım yapılacaklar ve uyarılar.
- Profil ve tarifler JSON şema doğrulamalı; Core'da yükleyici + birim testleri (her profil dosyası şemaya uymalı, adresler çakışmamalı).

## MVP
- 2 sürücü serisi (kullanıcının elinde test edilebilen; ör. Delta MS300 / VFD-E, Siemens V20 ya da Veichi AC310 — sor).
- 3 tarif: 2 telli start + pot hız, çoklu sabit hız (3 hız), Modbus'tan kontrol.
- Akış: sürücü seç → tarif seç → motor etiketi → şema + parametre listesi (panelden girme modu) → Modbus'la yedekle/yaz/doğrula → PDF rapor.

## Sonra
- Daha çok marka/seri, PID pompa, fren direnci / DC fren tarifleri, encoder'lı vektör.
- Model kimliğinden otomatik profil seçimi, mevcut parametrelerden "bu sürücü nasıl ayarlanmış" özeti.
- Profil paketleri (topluluk katkısı / ücretli paket).

## Durum
- [x] Repo, iskelet uygulama, oto güncelleme, CI release (0.1.x)
- [ ] Profil/tarif veri modeli + yükleyici + testler
- [ ] İlk 2 profil, 3 tarif
- [ ] Sihirbaz ekranları
- [ ] Şema çizimi
- [ ] Modbus ile yedekle / yaz / doğrula
- [ ] PDF rapor
