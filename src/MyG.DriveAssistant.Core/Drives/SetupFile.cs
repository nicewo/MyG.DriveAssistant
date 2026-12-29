using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;

namespace MyG.DriveAssistant.Core.Drives;

/// <summary>İşaretli satır: parametre kodu ve işaretlendiği andaki değer.</summary>
public sealed record SetupMark(string Code, decimal Value);

/// <summary>
/// Devreye alma ayar dosyası (.mygdrive). Web ve masaüstü aynı biçimi kullanır.
/// Yalnız girişleri taşır: plan her açılışta yeniden hesaplanır, "sürücüde doğrulandı" bilgisi yazılmaz.
/// </summary>
public sealed record SetupFile
{
    public const int CurrentSchema = 1;
    public const string Extension = ".mygdrive";
    public const int MaxBytes = 1024 * 1024;

    // Türkçe harfler kaçışsız yazılır
    private static readonly SetupFileJson Json = new(new JsonSerializerOptions
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
    });

    // Kaynak üretimli serileştirme "init" alanlarda varsayılanları ezdiği için "set" kullanılır
    public int Schema { get; set; }
    public string DriveId { get; set; } = "";
    public string SupplyId { get; set; } = "";
    public string RecipeId { get; set; } = "";

    public string MotorPower { get; set; } = "";
    public string MotorVoltage { get; set; } = "";
    public string MotorCurrent { get; set; } = "";
    public string MotorFrequency { get; set; } = "";
    public string MotorSpeed { get; set; } = "";
    public bool ForcedCooling { get; set; }
    public Dictionary<string, string> Inputs { get; set; } = [];

    public string Customer { get; set; } = "";
    public string Machine { get; set; } = "";
    public string DriveSerial { get; set; } = "";
    public string Technician { get; set; } = "";

    public List<SetupMark> Done { get; set; } = [];

    public string ToJson() => JsonSerializer.Serialize(this, Json.SetupFile);

    /// <summary>Metni okur; bozuk, çok büyük veya tanınmayan şemada Türkçe iletili <see cref="FormatException"/> atar.</summary>
    public static SetupFile Parse(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        if (Encoding.UTF8.GetByteCount(json) > MaxBytes) throw new FormatException("Ayar dosyası 1 MB sınırını aşıyor.");

        SetupFile? file;
        try
        {
            file = JsonSerializer.Deserialize(json.TrimStart('﻿'), Json.SetupFile);
        }
        catch (JsonException e)
        {
            throw Broken(e);
        }

        if (file is null) throw Broken();
        if (file.Schema != CurrentSchema)
        {
            throw file.Schema > CurrentSchema
                ? new FormatException("Ayar dosyası programın daha yeni bir sürümüyle kaydedilmiş; programı güncelle.")
                : Broken();
        }

        string?[] texts =
        [
            file.DriveId, file.SupplyId, file.RecipeId,
            file.MotorPower, file.MotorVoltage, file.MotorCurrent, file.MotorFrequency, file.MotorSpeed,
            file.Customer, file.Machine, file.DriveSerial, file.Technician,
        ];
        if (texts.Contains(null) || file.Inputs is null || file.Inputs.Values.Any(v => v is null)
            || file.Done is null || file.Done.Any(m => m?.Code is null)) throw Broken();

        return file;
    }

    private static FormatException Broken(Exception? inner = null) => new("Ayar dosyası bozuk veya bu programa ait değil.", inner);
}

[JsonSerializable(typeof(SetupFile))]
internal sealed partial class SetupFileJson : JsonSerializerContext;
