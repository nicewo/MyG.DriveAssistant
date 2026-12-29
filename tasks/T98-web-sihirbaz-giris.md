---
model: sonnet
max_turns: 28
---
# Web sihirbaz: uygulama ve motor (6/10)

Amaç: tarif seçimi ve motor etiketi girişi.

## Dosyalar
- `src/MyG.DriveAssistant.Ui/Pages/Wizard.razor` (`sihirbaz`), `src/MyG.DriveAssistant.Ui/Components/RecipeStep.razor`, `MotorStep.razor`
- `src/MyG.DriveAssistant/ViewModels/WizardViewModel.cs`: yalnız bak

## Yapılacak
- Yeni hesap yazma, `WizardViewModel` kullan. Adımlar: 1 Uygulama, 2 Motor, 3 Sonuç (bu görevde boş yer tutucu). Altta Geri / İleri. Tarayıcının geri tuşu önceki adıma döner.
- Uygulama: `Recipes` kartları → `SelectedRecipe`; altında `Inputs` (`IsVisible` olanlar): sayı, seçim (`Options`), evet/hayır (`Flag`), `Help`.
- Motor: `MotorPower` (kW), `MotorVoltage` (V), `MotorCurrent` (A), `MotorFrequency` (Hz), `MotorSpeed` (d/dk), `ForcedCooling`. `inputmode="decimal"`, virgül ve nokta kabul. Alanlar boş başlar, örnek değer doldurulmaz. `MotorSummary` canlı görünür.
- Motor adımında gerilimin yıldız/üçgen bağlantıya göre etiketten okunacağı kısa notu.
- `Problems` ve `Advice` ilgili adımda gösterilir; hata varken Sonuç'a geçilmez, neden yazılır.

## Ortak kurallar
- Masaüstü davranışı değişmez. Güvenlik: web sürücüye bağlanmaz, start komutu yok, STO'ya dokunulmaz.
- `Data/**/*.json`, `obj`, `bin` açılmaz; gerekirse `grep -n`.
- Belge ve commit metninde yapay zekâ adı geçmez.

## Verify
`dotnet build MyG.DriveAssistant.slnx -v q -nologo`
