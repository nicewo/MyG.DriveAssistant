using System.Globalization;
using System.Text;
using System.Text.Json;
using MyG.DriveAssistant.Core.Drives;

namespace MyG.DriveAssistant.Core.Link;

public sealed record BackupEntry(string Code, string Name, string Address, ushort? Raw, string Value, string? Error);

/// <summary>Yazmadan önce sürücüden okunan değerler.</summary>
public sealed record DriveBackup(int Schema, string DriveId, string Drive, DateTime Time, string Line, bool Simulated, IReadOnlyList<BackupEntry> Entries)
{
    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    public string ToJson() => JsonSerializer.Serialize(this, Json);

    public static DriveBackup FromJson(string json) => JsonSerializer.Deserialize<DriveBackup>(json) ?? throw new FormatException("Boş yedek dosyası.");

    /// <summary>Excel Türkçe ile açılır (';' ayraç, dosya UTF-8 BOM'lu yazılmalı).</summary>
    public string ToCsv()
    {
        var b = new StringBuilder();
        b.Append("# ").Append(Drive).Append("; ").Append(Time.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)).Append("; ").Append(Line).AppendLine(Simulated ? "; SİMÜLASYON" : "");
        b.AppendLine("Kod;Parametre;Değer;Adres;Ham;Not");
        foreach (var e in Entries)
        {
            b.AppendJoin(';', e.Code, e.Name, e.Value, e.Address, e.Raw?.ToString(CultureInfo.InvariantCulture) ?? "", e.Error ?? "").AppendLine();
        }
        return b.ToString();
    }
}
