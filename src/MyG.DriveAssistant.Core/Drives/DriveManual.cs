namespace MyG.DriveAssistant.Core.Drives;

/// <summary>
/// Bir serinin kılavuzundaki bütün parametreler (Data/manuals/&lt;marka&gt;/&lt;seri&gt;.json). Kurulum profilinden ayrıdır;
/// yalnız okunup gösterilir, yazma mantığı bu veriyi kullanmaz.
/// </summary>
public sealed record DriveManual
{
    public required int Schema { get; init; }
    /// <summary>Profil kimliği (<see cref="DriveProfile.Id"/>).</summary>
    public required string DriveId { get; init; }
    public required ManualSource Source { get; init; }
    /// <summary>Kılavuzdaki bütün gruplar girildi mi.</summary>
    public required bool Complete { get; init; }
    /// <summary>Eksik kalan bölümler; <see cref="Complete"/> ise boş.</summary>
    public IReadOnlyList<string> Missing { get; init; } = [];
    public required IReadOnlyList<ManualGroup> Groups { get; init; }
    public IReadOnlyList<ManualDiagram> Diagrams { get; init; } = [];
    public IReadOnlyList<ManualTerminal> Terminals { get; init; } = [];
    public IReadOnlyList<ManualRegister> Registers { get; init; } = [];
    /// <summary>Parametre kodunun adrese nasıl çevrildiği; adresin 0 / 1 tabanlı oluşu.</summary>
    public string? Addressing { get; init; }
    public IReadOnlyList<ManualFault> Faults { get; init; } = [];
}

public sealed record ManualSource
{
    public required string Title { get; init; }
    public required string Revision { get; init; }
    public required string Url { get; init; }
}

public sealed record ManualGroup
{
    public required string Code { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
    public required IReadOnlyList<ManualParameter> Parameters { get; init; }
}

public sealed record ManualParameter
{
    public required string Code { get; init; }
    public required string Name { get; init; }
    /// <summary>Metin: kılavuzda "modele göre" gibi sayı olmayan aralıklar var.</summary>
    public required string Range { get; init; }
    /// <summary>Fabrika değeri; koşullu olabilir.</summary>
    public required string Default { get; init; }
    public string? Unit { get; init; }
    /// <summary>"0x0114".</summary>
    public string? Address { get; init; }
    /// <summary>Çalışırken değiştirilebilir mi; kılavuz belirtmiyorsa null.</summary>
    public bool? RunChange { get; init; }
    public bool ReadOnly { get; init; }
    public IReadOnlyList<ManualOption> Options { get; init; } = [];
    public string? Description { get; init; }
    public IReadOnlyList<string> Notes { get; init; } = [];
    /// <summary>Yalnız bazı modellerde varsa o modeller.</summary>
    public IReadOnlyList<string> Models { get; init; } = [];
    /// <summary>Kılavuz PDF'inin sayfa numarası.</summary>
    public int? Page { get; init; }
}

public sealed record ManualOption
{
    public required string Value { get; init; }
    public required string Text { get; init; }
}

public enum DiagramVia { Wire, Contact, Bridge, Pot, Relay, Resistor, Shield, Breaker, Contactor }

public sealed record ManualDiagram
{
    public required string Id { get; init; }
    public required string Title { get; init; }
    public required IReadOnlyList<DiagramRow> Rows { get; init; }
    public IReadOnlyList<string> Notes { get; init; } = [];
    public int? Page { get; init; }
}

public sealed record DiagramRow
{
    /// <summary>Sürücü klemensi.</summary>
    public required string From { get; init; }
    /// <summary>Karşı uç.</summary>
    public required string To { get; init; }
    public required DiagramVia Via { get; init; }
    public string? Label { get; init; }
}

public enum TerminalSection { Power, Control, Communication }

public sealed record ManualTerminal
{
    public required string Name { get; init; }
    public required TerminalSection Section { get; init; }
    public required string Description { get; init; }
    /// <summary>Gerilim, akım.</summary>
    public string? Rating { get; init; }
    public int? Page { get; init; }
}

public enum RegisterSection { Command, Monitor, Fault }

public enum RegisterAccess { R, W, Rw }

public sealed record ManualRegister
{
    public required RegisterSection Section { get; init; }
    public required string Address { get; init; }
    public required string Name { get; init; }
    public required RegisterAccess Access { get; init; }
    public string? Scale { get; init; }
    public string? Unit { get; init; }
    public string? Description { get; init; }
    public IReadOnlyList<RegisterBit> Bits { get; init; } = [];
    public int? Page { get; init; }
}

public sealed record RegisterBit
{
    /// <summary>"3" ya da "1-0".</summary>
    public required string Bit { get; init; }
    public required string Text { get; init; }
}

public sealed record ManualFault
{
    /// <summary>Panelde görünen kod.</summary>
    public required string Code { get; init; }
    /// <summary>Register'dan okunan sayı.</summary>
    public int? Number { get; init; }
    public required string Name { get; init; }
    public IReadOnlyList<string> Causes { get; init; } = [];
    public IReadOnlyList<string> Remedies { get; init; } = [];
    public int? Page { get; init; }
}
