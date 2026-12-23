namespace MyG.DriveAssistant.Core.Drives;

/// <summary>Motor etiketi. Gerilim ve akım, motorun <b>bağlandığı</b> şekle (yıldız/üçgen) ait değerlerdir.</summary>
public sealed record MotorNameplate
{
    public decimal Power { get; init; } = 0.75m;
    public decimal Voltage { get; init; } = 400m;
    public decimal Current { get; init; } = 1.9m;
    public decimal Frequency { get; init; } = 50m;
    public decimal Speed { get; init; } = 1410m;
    /// <summary>Harici (kendi beslemeli) soğutma fanı var mı. Yoksa düşük devirde termik korunma sıkılaşır.</summary>
    public bool ForcedCooling { get; init; }

    /// <summary>Kutup sayısı: senkron devir anma devrinin hemen üstündedir (50 Hz 1410 d/dk → 4 kutup).</summary>
    public int Poles => Speed > 0 && Frequency > 0 ? 2 * (int)Math.Floor(60m * Frequency / Speed) : 0;

    public decimal SynchronousSpeed => Poles > 0 ? 120m * Frequency / Poles : 0;

    /// <summary>Etiket güç × gerilim × akımdan çıkan η·cosφ. Asenkron motorda kabaca 0.4–0.95 olur.</summary>
    public decimal EfficiencyPowerFactor => Voltage > 0 && Current > 0 ? Power * 1000m / (1.7320508m * Voltage * Current) : 0;

    public IReadOnlyList<PlanMessage> Check(VoltageClass supply)
    {
        ArgumentNullException.ThrowIfNull(supply);
        var list = new List<PlanMessage>();
        void Error(string t) => list.Add(new(MessageLevel.Error, t));
        void Warn(string t) => list.Add(new(MessageLevel.Warning, t));

        if (Power <= 0) Error("Motor gücünü gir (kW).");
        if (Voltage <= 0) Error("Motor gerilimini gir (V).");
        if (Current <= 0) Error("Motor akımını gir (A).");
        if (Frequency is < 10 or > 599) Error("Motor frekansı 10–599 Hz olmalı.");
        if (Speed <= 0) Error("Motor devrini gir (d/dk).");
        if (list.Count > 0) return list;

        if (Voltage > supply.MaxMotorVoltage)
        {
            Error($"{supply.Name} sürücü {Voltage:0.#} V motoru süremez. Etikette 230 V üçgen (Δ) varsa motoru üçgen bağla, 230 V gerilimini ve o satırdaki akımı gir.");
        }
        else if (supply.MaxMotorVoltage > 300 && Voltage < 300)
        {
            Warn($"{supply.Name} sürücüye {Voltage:0.#} V motor girildi. 230/400 V etiketli motor bu sürücüde yıldız (Y) bağlanır: 400 V ve o satırdaki akımı gir. Yanlış bağlantı motoru yakar.");
        }
        if (Poles is < 2 or > 20)
        {
            Error($"{Speed:0} d/dk, {Frequency:0.##} Hz için tutarsız: devir senkron hızın altında olmalı (50 Hz: 3000 / 1500 / 1000 / 750).");
        }
        else if ((SynchronousSpeed - Speed) / SynchronousSpeed > 0.15m)
        {
            Warn($"Kayma %{(SynchronousSpeed - Speed) / SynchronousSpeed * 100m:0} çıkıyor; devir ve frekansı etiketten tekrar kontrol et.");
        }
        if (EfficiencyPowerFactor is < 0.3m or > 1m)
        {
            Warn($"Güç, gerilim ve akım birbirini tutmuyor (η·cosφ = {EfficiencyPowerFactor:0.00}). Akımı yıldız/üçgen satırından doğru aldığını kontrol et.");
        }
        return list;
    }
}
