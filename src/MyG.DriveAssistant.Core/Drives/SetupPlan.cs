namespace MyG.DriveAssistant.Core.Drives;

public enum MessageLevel { Info, Warning, Error }

public sealed record PlanMessage(MessageLevel Level, string Text);

/// <summary>Sürücüye girilecek bir parametre.</summary>
public sealed record PlanItem(DriveParameter Parameter, decimal Value, string? Note)
{
    public string Code => Parameter.Code;
    public string Name => Parameter.Name;
    public ushort Raw => Parameter.ToRaw(Value);
    public string ValueText => $"{Parameter.Format(Value)} {Parameter.Unit}".TrimEnd();
    public string Meaning => Parameter.OptionByValue(Value)?.Text ?? "";
    public string DefaultText => Parameter.Default is { } d ? Parameter.Format(d) : "—";
    /// <summary>Fabrika değerinden farklı mı (fabrika değeri modele göre değişiyorsa da true).</summary>
    public bool Changed => Parameter.Default != Value;
    public string AddressText => Parameter.RegisterAddress is { } a ? $"{a:X4}H" : "—";
}

/// <summary>Çizimdeki sembol.</summary>
public enum ConnectionKind { Contact, Bridge, Relay, Rs485, Pot }

public sealed record PlanConnection(string From, string? To, string Via, string? Note, ConnectionKind Kind);

/// <summary>Sürücü + tarif + motor etiketi + girişlerden çıkan iş listesi.</summary>
public sealed record SetupPlan(
    DriveProfile Drive, VoltageClass Supply, Recipe Recipe, MotorNameplate Motor,
    IReadOnlyList<PlanItem> Items, IReadOnlyList<PlanConnection> Connections,
    IReadOnlyList<string> Steps, IReadOnlyList<PlanMessage> Messages)
{
    /// <summary>PLC programcısına gösterilecek register'lar.</summary>
    public IReadOnlyList<DriveRegister> Registers =>
        !Recipe.ShowRegisters ? [] : [.. Drive.Registers.Where(r => !(r.RunCommand && Recipe.RunFromTerminals))];

    public const string ReadNote = "FC03 ile okunur. Cevap kaymış geliyorsa PLC'nin adresi 1 eksik ya da fazla isteyip istemediğine bak.";

    /// <summary>Anlık izlenen değerler: frekans, akım, devir sırasıyla.</summary>
    public IReadOnlyList<DriveRegister> LiveRegisters => [.. Registers.Where(r => r.Kind is not null).OrderBy(r => r.Kind)];

    public IReadOnlyList<DriveRegister> OtherRegisters => [.. Registers.Where(r => r.Kind is null)];

    /// <summary>Sürücüde devir register'ı yoksa devrin frekanstan nasıl hesaplanacağı.</summary>
    public string? SpeedHint =>
        Registers.Count == 0 || Registers.Any(r => r.Kind == RegisterKind.MotorSpeed) || Motor.Speed <= 0 || Motor.Frequency <= 0
            ? null
            : string.Create(System.Globalization.CultureInfo.GetCultureInfo("tr-TR"),
                $"Devir register'ı yok. Yaklaşık devir = çıkış frekansı (Hz) × {Motor.Speed / Motor.Frequency:0.0} (motor etiketi {Motor.Speed:0} d/dk, {Motor.Frequency:0.##} Hz)");

    public bool HasErrors => Messages.Any(m => m.Level == MessageLevel.Error);
}
