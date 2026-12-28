using System.Globalization;
using MyG.DriveAssistant.Core.Drives;
using MyG.DriveAssistant.ViewModels;

namespace MyG.DriveAssistant.Services;

/// <summary>
/// Yalnız arayüz denetimi içindir (--smoke): UYDURMA "Deneme X1" sürücüsüyle dolu bir kılavuz ekranı.
/// Gerçek hiçbir seriye ait veri yoktur; normal çalışmada kullanılmaz.
/// </summary>
internal static class SmokeManual
{
    public static ManualViewModel Create(WizardViewModel source)
    {
        var drive = source.Drives[0] with { Id = "deneme-x1", Brand = "Deneme", Series = "X1", Parameters = [] };
        var wizard = new WizardViewModel(DriveCatalog.Create([drive], [])) { SelectedDrive = drive };
        var json = System.Text.Json.JsonSerializer.Serialize(Data());
        return new ManualViewModel(wizard, new ManualCatalog([drive], new Dictionary<string, Func<string>> { [drive.Id] = () => json }));
    }

    private static object Data() => new
    {
        schema = 1,
        driveId = "deneme-x1",
        source = new { title = "Uydurma deneme kılavuzu", revision = "0", url = "" },
        complete = false,
        missing = new[] { "Grup 13", "Ek B" },
        groups = Enumerable.Range(0, 13).Select(g => new
        {
            code = g.ToString("00", CultureInfo.InvariantCulture),
            name = $"Uydurma grup {g}",
            description = g == 0 ? "Bu ekran görüntüsü uydurma veriyle üretilir." : null,
            // Son grup kısa: listenin sonunda üste çıkamayan grup da denensin
            parameters = Enumerable.Range(0, g == 12 ? 2 : 100).Select(i => new
            {
                code = string.Create(CultureInfo.InvariantCulture, $"{g:00}-{i:00}"),
                name = i % 9 == 0 ? $"Uydurma parametre {i}; uzun ad alt satıra geçmeli, kesilmemeli ve sağdaki alanı taşırmadan okunabilmeli, bir kez daha uzatılmış hâli" : $"Uydurma parametre {i}",
                range = i % 7 == 0 ? "modele göre; 230 V sınıfında bir değer, 460 V sınıfında başka bir değer, uzun aralık metni de alt satıra geçmelidir" : "0.0–600.0",
                @default = "10.0",
                unit = i % 7 == 0 ? null : "s",
                address = string.Create(CultureInfo.InvariantCulture, $"0x{(g * 256) + i:X4}"),
                runChange = i % 3 == 0 ? (bool?)null : i % 3 == 1,
                options = Enumerable.Range(0, i % 5 == 0 ? 6 : 0).Select(o => new { value = o.ToString(CultureInfo.InvariantCulture), text = $"Uydurma seçenek {o}" }),
                description = i % 2 == 0 ? "Uydurma açıklama metni. Gerçek bir sürücüye ait değildir." : null,
                notes = i % 11 == 0 ? new[] { "Birinci uydurma not.", "İkinci uydurma not." } : [],
                models = i % 13 == 0 ? new[] { "X1-A", "X1-B" } : [],
                page = 10 + i,
            }),
        }),
        diagrams = new[]
        {
            new
            {
                id = "ana", title = "Ana devre (uydurma)", page = 3, notes = new[] { "Uydurma şekil notu." },
                rows = new[]
                {
                    new { from = "R/L1", to = "Şebeke", via = "breaker", label = "Sigorta" },
                    new { from = "S/L2", to = "Şebeke", via = "contactor", label = "" },
                    new { from = "B1", to = "B2", via = "resistor", label = "Fren direnci" },
                },
            },
            new
            {
                id = "kumanda", title = "Kumanda (uydurma)", page = 4, notes = Array.Empty<string>(),
                rows = new[]
                {
                    new { from = "DI1", to = "COM", via = "contact", label = "Start" },
                    new { from = "AI1", to = "Pot", via = "pot", label = "" },
                    new { from = "SG+", to = "PLC A", via = "shield", label = "" },
                },
            },
        },
        terminals = new[]
        {
            new { name = "R/L1", section = "power", description = "Uydurma güç klemensi", rating = "230 V", page = 5 },
            new { name = "DI1", section = "control", description = "Uydurma giriş", rating = "24 V DC, 5 mA", page = 6 },
            new { name = "SG+", section = "communication", description = "Uydurma RS-485", rating = "", page = 6 },
        },
        addressing = "Uydurma: grup üst bayt, sıra alt bayt; 0 tabanlı.",
        registers = new[]
        {
            new { section = "command", address = "0x2000", name = "Uydurma komut", access = "w", scale = (string?)null, unit = (string?)null, bits = new[] { new { bit = "1-0", text = "dur / çalış" }, new { bit = "5-4", text = "yön" } } },
            new { section = "monitor", address = "0x2103", name = "Uydurma frekans", access = "r", scale = (string?)"0.01", unit = (string?)"Hz", bits = new[] { new { bit = "15-0", text = "değer" } } },
        },
        faults = Enumerable.Range(1, 30).Select(i => new
        {
            code = $"E{i:00}", number = i, name = $"Uydurma arıza {i}", causes = new[] { "Uydurma neden 1", "Uydurma neden 2" }, remedies = new[] { "Uydurma çözüm" }, page = 50,
        }),
    };
}
