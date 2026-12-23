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

    public bool HasErrors => Messages.Any(m => m.Level == MessageLevel.Error);
}
