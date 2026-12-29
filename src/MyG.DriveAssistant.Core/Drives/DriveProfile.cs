using System.Globalization;

namespace MyG.DriveAssistant.Core.Drives;

/// <summary>
/// Bir sürücü serisinin teknik tanımı (Data/profiles/&lt;marka&gt;/&lt;seri&gt;.json). Tarifler parametre kodunu bilmez;
/// yalnız <b>rol</b> adını kullanır ("freqSource", "accelTime"…). Rolü bu serinin koduna profil çevirir.
/// </summary>
public sealed record DriveProfile
{
    public required int Schema { get; init; }
    public required string Id { get; init; }
    public required string Brand { get; init; }
    public required string Series { get; init; }
    public required string Description { get; init; }
    /// <summary>Verinin hangi kılavuzdan alındığı ve neyin sahada henüz denenmediği.</summary>
    public required string Source { get; init; }
    public required IReadOnlyList<VoltageClass> VoltageClasses { get; init; }
    public required DriveCommunication Communication { get; init; }
    public required IReadOnlyList<DriveParameter> Parameters { get; init; }
    public required IReadOnlyList<DriveTerminal> Terminals { get; init; }
    /// <summary>Dijital girişlerin çalışması için takılması gereken köprü; kontak kullanılan her tarifte bağlantılara eklenir.</summary>
    public InputJumper? InputJumper { get; init; }
    public IReadOnlyList<DriveRegister> Registers { get; init; } = [];
    public IReadOnlyList<ManualLink> Manuals { get; init; } = [];
    public IReadOnlyList<string> Notes { get; init; } = [];
    /// <summary>Yalnız bu seriye özgü giriş adımları (ör. V20'de P0010 = 1 / 0).</summary>
    public IReadOnlyList<string> EntrySteps { get; init; } = [];
    /// <summary>Fabrika ayarına dönüş, ör. "00-02 = 9 (50 Hz)".</summary>
    public required string FactoryReset { get; init; }
    /// <summary>Hız potu değeri, ör. "5 kΩ". Sürücünün pot beslemesine göre değişir.</summary>
    public required string PotValue { get; init; }
    /// <summary>Arıza kontağının sağlam / arıza / enerjisiz durumdaki davranışı.</summary>
    public required string FaultContactNote { get; init; }
    /// <summary>Sürücüde yalnız NO kontak var: arızada kapanır (VFD-L). PLC girişinin anlamı tersine döner.</summary>
    public bool FaultContactClosesOnFault { get; init; }
    /// <summary>Seri gerçek bir sürücüde denendiyse kaydı. Yoksa null: profil yalnız kılavuza dayanır.</summary>
    public FieldVerification? FieldVerified { get; init; }

    /// <summary>Parametreleri RS-485 üzerinden okunup yazılabilir mi.</summary>
    public bool SupportsLink => Communication.StoppedCheckAddress is not null;

    public DriveParameter? ParameterByRole(string role) => Parameters.FirstOrDefault(p => p.Role == role);
    /// <summary>"resetInput|di3" gibi listede ilk bulunan klemens.</summary>
    public DriveTerminal? TerminalByRole(string role) =>
        role.Split('|').Select(r => Terminals.FirstOrDefault(t => t.Role == r)).FirstOrDefault(t => t is not null);
    public override string ToString() => $"{Brand} {Series}";
}

/// <summary>Besleme sınıfı. Motor gerilimi <see cref="MaxMotorVoltage"/> değerini aşamaz.</summary>
public sealed record VoltageClass
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required decimal MaxMotorVoltage { get; init; }
}

public sealed record DriveCommunication
{
    /// <summary>Fabrika çıkışı hat ayarı, ör. "9600 7N2 ASCII".</summary>
    public required string FactoryDefault { get; init; }
    public required byte FactorySlave { get; init; }
    public required string Connector { get; init; }
    public string? Note { get; init; }
    /// <summary>PLC'nin ilk okuma denemesi: çıkış frekansı register'ı, ör. "2103H".</summary>
    public required string OutputFrequencyRegister { get; init; }
    /// <summary>PLC frekansı nereye, hangi ölçekle yazar.</summary>
    public required string FrequencyCommand { get; init; }
    /// <summary>Çıkış frekansı register'ı: 0 = motor duruyor. Yoksa program bu seriye haberleşmeden bağlanmaz.</summary>
    public string? StoppedCheckAddress { get; init; }
    /// <summary>Kalıcı belleğe yazmak için adrese eklenen değer (Veichi: 0x1000).</summary>
    public string? WriteOffset { get; init; }
    /// <summary>Yazdıktan sonra 1 yazılan "kaydet" register'ı (ABB 1607).</summary>
    public string? SaveAddress { get; init; }

    internal ushort? StoppedCheck => Address(StoppedCheckAddress);
    internal ushort? Save => Address(SaveAddress);
    internal ushort WriteOffsetValue => Address(WriteOffset) ?? 0;

    private static ushort? Address(string? text) =>
        text is null ? null : DriveParameter.TryParseAddress(text, out var a) ? a : throw new FormatException($"Geçersiz adres '{text}'.");
}

public enum ParameterGroup { Motor, Ramp, Command, Input, Protection, Communication, Info }

public sealed record DriveParameter
{
    /// <summary>Paneldeki kod, ör. "00-20" ya da "02.00".</summary>
    public required string Code { get; init; }
    public required string Role { get; init; }
    public required string Name { get; init; }
    public required ParameterGroup Group { get; init; }
    /// <summary>Modbus adresi (0 tabanlı), "0x0014". Boşsa parametre yalnız panelden girilir.</summary>
    public string? Address { get; init; }
    /// <summary>Hattaki tam sayı = değer × 10^Decimals.</summary>
    public int Decimals { get; init; }
    public string? Unit { get; init; }
    public decimal? Min { get; init; }
    public decimal? Max { get; init; }
    public decimal? Default { get; init; }
    public bool ReadOnly { get; init; }
    /// <summary>Panelde onaltılık görünür (Yaskawa H1-xx, Veichi F07.05).</summary>
    public bool Hex { get; init; }
    /// <summary>Adlandırılmış değerler. Min/Max yoksa yalnız bunlar geçerlidir.</summary>
    public IReadOnlyList<ParameterOption> Options { get; init; } = [];
    public string? Note { get; init; }
    /// <summary>Yazılınca başka parametreleri sıfırlar (ör. V20 P0700): listede en öne alınır.</summary>
    public bool EnterFirst { get; init; }
    /// <summary>Haberleşmeden yazılmaz: çalışma modunu ya da başka parametreleri değiştirir (Pr.79, ABB 9902).</summary>
    public bool PanelOnly { get; init; }

    public ushort? RegisterAddress => Address is null ? null : TryParseAddress(Address, out var a) ? a : throw new FormatException($"{Code}: geçersiz adres '{Address}'.");

    public static bool TryParseAddress(string text, out ushort address)
    {
        address = 0;
        return text.StartsWith("0x", StringComparison.Ordinal)
            && ushort.TryParse(text.AsSpan(2), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out address);
    }

    public ParameterOption? OptionByKey(string key) => Options.FirstOrDefault(o => o.Key == key || o.Aliases.Contains(key));
    public ParameterOption? OptionByValue(decimal value) => Options.FirstOrDefault(o => o.Value == value);

    public decimal Round(decimal value) => Math.Round(value, Decimals, MidpointRounding.AwayFromZero);

    /// <summary>Değer uygun değilse Türkçe açıklama, uygunsa null.</summary>
    public string? Check(decimal value)
    {
        if (Round(value) != value) return $"{Code} en fazla {Decimals} ondalık basamak alır.";
        if (OptionByValue(value)?.Raw is not null) return null; // aralık dışındaki özel değer
        if (Min is null && Max is null && Options.Count > 0)
        {
            return OptionByValue(value) is null ? $"{Code} için {Format(value)} geçerli bir seçenek değil." : null;
        }
        if (value < Min || value > Max) return $"{Code} aralığı {Format(Min ?? 0)}–{Format(Max ?? 0)} {Unit}".TrimEnd() + $"; {Format(value)} olamaz.";
        var raw = value * Scale;
        return raw is < 0 or > ushort.MaxValue ? $"{Code}: {Format(value)} 16 bit register'a sığmıyor." : null;
    }

    public ushort ToRaw(decimal value) =>
        Check(value) is { } error ? throw new ArgumentOutOfRangeException(nameof(value), error) : OptionByValue(value)?.Raw ?? (ushort)(value * Scale);

    public decimal FromRaw(ushort raw) => Options.FirstOrDefault(o => o.Raw == raw)?.Value ?? raw / Scale;

    /// <summary>Panelde görüldüğü gibi (nokta ondalık ayraçlı).</summary>
    public string Format(decimal value) => OptionByValue(value)?.Panel ?? (Hex ? ((int)value).ToString("X", CultureInfo.InvariantCulture) : value.ToString("F" + Decimals.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture));

    private decimal Scale => Decimals switch { 0 => 1m, 1 => 10m, 2 => 100m, 3 => 1000m, _ => throw new InvalidOperationException("Decimals 0–3 olmalı.") };
}

public sealed record ParameterOption
{
    public required decimal Value { get; init; }
    /// <summary>Tarifin kullandığı marka bağımsız ad ("rs485", "multiStep1"…).</summary>
    public required string Key { get; init; }
    public required string Text { get; init; }
    /// <summary>Panel sayı yerine kısaltma gösteriyorsa o yazı (Schneider "Mdb", "SEP"). O zaman Value yalnız sıra numarasıdır; adres verilmez.</summary>
    public string? Panel { get; init; }
    /// <summary>Aynı değere giden başka adlar (ör. parite "yok" → rtu-8N1 ve rtu-8N2).</summary>
    public IReadOnlyList<string> Aliases { get; init; } = [];
    /// <summary>Hattaki değer ölçekten çıkmıyorsa (Mitsubishi 9999 → 65535).</summary>
    public ushort? Raw { get; init; }
}

public enum TerminalKind { DigitalInput, AnalogInput, Common, Supply, Relay, Rs485, Safety }

public sealed record DriveTerminal
{
    public required string Name { get; init; }
    public required string Role { get; init; }
    public required TerminalKind Kind { get; init; }
    public required string Description { get; init; }
}

public sealed record InputJumper
{
    public required string From { get; init; }
    public required string To { get; init; }
    public required string Note { get; init; }
}

public enum RegisterKind { OutputFrequency, OutputCurrent, MotorSpeed }

/// <summary>PLC programcısı için bilgi satırı. Program bu register'lara yazmaz.</summary>
public sealed record DriveRegister
{
    public required string Address { get; init; }
    public required string Name { get; init; }
    public required string Description { get; init; }
    /// <summary>Hex ve ondalık adres: "2104H · 8452".</summary>
    public string AddressText => DriveParameter.TryParseAddress(Address, out var a) ? $"{a:X4}H · {a}" : Address;
    /// <summary>PLC'ye yazılacak ondalık adres.</summary>
    public string DecimalAddress => DriveParameter.TryParseAddress(Address, out var a) ? $"{a}" : Address;
    /// <summary>Start / dur komutu: start klemensten verilen tariflerde gösterilmez.</summary>
    public bool RunCommand { get; init; }
    /// <summary>Canlı okunan değerin türü; diğer satırlarda boş.</summary>
    public RegisterKind? Kind { get; init; }
}

public sealed record ManualLink
{
    public required string Title { get; init; }
    public required string Url { get; init; }
}
