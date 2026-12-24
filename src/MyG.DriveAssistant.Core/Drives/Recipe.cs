namespace MyG.DriveAssistant.Core.Drives;

/// <summary>
/// Uygulama tarifi (Data/recipes/*.json). Marka bağımsızdır: parametre ve klemensleri rol adıyla anar.
/// <see cref="Fragment"/> olanlar listede görünmez, başka tariflerin <see cref="Includes"/> alanından çağrılır.
/// </summary>
public sealed record Recipe
{
    public required int Schema { get; init; }
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required string Description { get; init; }
    public int Order { get; init; }
    public bool Fragment { get; init; }
    public IReadOnlyList<string> Includes { get; init; } = [];
    public IReadOnlyList<RecipeInput> Inputs { get; init; } = [];
    public IReadOnlyList<RecipeAssignment> Assignments { get; init; } = [];
    public IReadOnlyList<RecipeConnection> Connections { get; init; } = [];
    public IReadOnlyList<RecipeText> Steps { get; init; } = [];
    public IReadOnlyList<RecipeText> Warnings { get; init; } = [];
    /// <summary>PLC için komut / durum register tablosu gösterilsin mi.</summary>
    public bool ShowRegisters { get; init; }
    /// <summary>Start klemensten: PLC tablosunda start komutu register'ı gizlenir.</summary>
    public bool RunFromTerminals { get; init; }

    public override string ToString() => Name;
}

public enum InputKind { Number, Choice, Bool }

public sealed record RecipeInput
{
    public required string Key { get; init; }
    public required string Label { get; init; }
    public required InputKind Kind { get; init; }
    public string? Unit { get; init; }
    public string? Help { get; init; }
    public string? When { get; init; }
    /// <summary>Yalnız bu rolü taşıyan seride sorulur (ör. motor akımını yüzde isteyen Delta VFD-B).</summary>
    public string? ForRole { get; init; }
    /// <summary>Sayı: "10" ya da formül "motor.frequency"; seçim: seçenek anahtarı; bool: "true"/"false".</summary>
    public required string Default { get; init; }
    public decimal? Min { get; init; }
    public decimal? Max { get; init; }
    public IReadOnlyList<InputOption> Options { get; init; } = [];
}

public sealed record InputOption
{
    public required string Key { get; init; }
    public required string Text { get; init; }
}

/// <summary>Bir role değer verir: <see cref="Set"/> (seçenek adı; "{baud}" gibi girişten gelebilir, "ramp|coast" ilk bulunanı seçer) ya da <see cref="Formula"/>.</summary>
public sealed record RecipeAssignment
{
    public required string Role { get; init; }
    public string? Set { get; init; }
    public string? Formula { get; init; }
    public string? When { get; init; }
    /// <summary>Sürücüde bu rol yoksa atlanır. Yoksa tarif o sürücüde desteklenmez.</summary>
    public bool Optional { get; init; }
    public string? Note { get; init; }
    /// <summary>Sürücüde <see cref="Role"/> yoksa bunun yerine denenir (ör. Hz yerine yüzde isteyen sabit hız).</summary>
    public RecipeAssignment? Alternative { get; init; }
}

public sealed record RecipeConnection
{
    public required string From { get; init; }
    /// <summary>Boşsa bağlantı sürücü dışındaki elemanda biter (pot ucu, PLC).</summary>
    public string? To { get; init; }
    /// <summary>Aradaki eleman: "Start/ileri anahtarı (NO)", "Köprü"…</summary>
    public required string Via { get; init; }
    /// <summary>İki klemens arasında kontak değil düz tel var.</summary>
    public bool Bridge { get; init; }
    public string? Note { get; init; }
    public string? When { get; init; }
    public bool Optional { get; init; }
}

/// <summary>Metinde {t:rol} klemens adına, {p:rol} parametre koduna, {i:giriş} girilen değere, {d:reset|pot|freqRegister|freqCommand|faultContact|faultLogic} sürücü bilgisine çevrilir.</summary>
public sealed record RecipeText
{
    public required string Text { get; init; }
    public string? When { get; init; }
}
