using System.Globalization;
using MyG.DriveAssistant.Core.Drives;
using MyG.DriveAssistant.Core.Modbus;

namespace MyG.DriveAssistant.Core.Link;

/// <summary>Hat ayarı + sürücü adresi.</summary>
public sealed record LineSetting(ScanCombo Combo, byte Slave)
{
    public override string ToString() => $"{Combo}, adres {Slave}";

    /// <summary>Bu parametre yazılınca hattın alacağı hal.</summary>
    public LineSetting With(DriveParameter p, ushort raw)
    {
        ArgumentNullException.ThrowIfNull(p);
        var value = p.FromRaw(raw);
        if (p.Role == "commAddress") return this with { Slave = (byte)value };
        var key = p.OptionByValue(value)?.Key ?? throw new DriveLineException($"{p.Code}: {p.Format(value)} hat ayarına çevrilemedi.");
        if (p.Role == "commBaud") return this with { Combo = Combo with { BaudRate = int.Parse(key, CultureInfo.InvariantCulture) } };
        var parts = key.Split('-');
        return this with { Combo = DriveFinder.Combo(Combo.BaudRate, parts[1], ascii: parts[0] == "ascii") };
    }
}

/// <summary>
/// Haberleşme ayarını değiştirip yeni ayarla yeniden bağlanır. Kimi sürücü yazar yazmaz yeni ayara geçer, kimi enerji
/// kesilip verilince; hangisi olduğu varsayılmaz, sürücü iki ayarda da aranır.
/// </summary>
public sealed class LineChanger(DriveProfile drive, Func<LineSetting, Task<IRegisterLink>> connect)
{
    private static readonly string[] Roles = ["commFormat", "commBaud", "commAddress"];

    /// <summary>Enerji kesip verme beklemesi (deneme sayısı ve arası).</summary>
    public int WaitAttempts { get; init; } = 90;
    public TimeSpan WaitDelay { get; init; } = TimeSpan.FromSeconds(1);
    /// <summary>Sürücünün yeni ayara geçmesi için kısa süre.</summary>
    public TimeSpan Settle { get; init; } = TimeSpan.FromMilliseconds(300);

    public static bool IsLineSetting(DriveParameter p)
    {
        ArgumentNullException.ThrowIfNull(p);
        return !p.PanelOnly && p.RegisterAddress is not null && Roles.Contains(p.Role);
    }

    /// <param name="start">Şu an bağlı olunan ayar.</param>
    /// <param name="status">Durum metni; enerji kesip verme isteği de buradan gelir.</param>
    /// <param name="verified">Geri okunup doğrulanan parametre.</param>
    /// <returns>Sürücünün cevap verdiği yeni ayar; <paramref name="connect"/> en son bununla çağrılmıştır.</returns>
    public async Task<LineSetting> ChangeAsync(LineSetting start, IReadOnlyList<WriteStep> steps, Action<string> status, Action<DriveParameter, ushort> verified, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(start);
        ArgumentNullException.ThrowIfNull(steps);
        ArgumentNullException.ThrowIfNull(status);
        ArgumentNullException.ThrowIfNull(verified);
        if (steps.FirstOrDefault(s => !IsLineSetting(s.Parameter)) is { } bad) throw new ArgumentException($"{bad.Parameter.Code} hat ayarı değil.", nameof(steps));

        // Adres en sonda: hat ayarı oturmadan adres değişirse sürücüyü aramak zorlaşır
        var ordered = steps.OrderBy(s => Array.IndexOf(Roles, s.Parameter.Role)).ToList();
        var target = ordered.Aggregate(start, (line, s) => line.With(s.Parameter, s.Raw));
        var active = start;
        var link = await connect(active);
        if (target.Slave != start.Slave) await EnsureAddressFreeAsync(start with { Slave = target.Slave }, ct);
        link = await connect(active);

        foreach (var s in ordered)
        {
            ct.ThrowIfCancellationRequested();
            await DriveTuner.EnsureStoppedAsync(link, drive, ct);
            status($"{s.Parameter.Code} yazılıyor…");
            try
            {
                await link.WriteAsync((ushort)(s.Parameter.RegisterAddress!.Value + drive.Communication.WriteOffsetValue), s.Raw, CancellationToken.None);
            }
            catch (DriveLineException)
            {
                // Hemen yeni ayara geçen sürücünün cevabı eski ayarda okunamaz
            }
            await Task.Delay(Settle, CancellationToken.None);
            (link, active) = await LocateAsync([active, active.With(s.Parameter, s.Raw), target], s, status, ct);
            await DriveTuner.SaveAsync(link, drive);
            verified(s.Parameter, s.Raw);
        }

        if (active != target)
        {
            // Hepsi yazıldı ama sürücü hâlâ eski ayarda: enerji kesilip verilince geçer
            (_, active) = await LocateAsync([target], ordered[^1], status, ct);
        }
        return active;
    }

    /// <summary>Hedef adreste başka cihaz varsa iki sürücü çakışır ve ikisine de ulaşılamaz.</summary>
    private async Task EnsureAddressFreeAsync(LineSetting other, CancellationToken ct)
    {
        try
        {
            var link = await connect(other);
            await link.ReadAsync(drive.Communication.StoppedCheck!.Value, ct);
        }
        catch (DriveLineException)
        {
            return; // cevap yok: adres boş
        }
        catch (DriveRejectedException)
        {
            // cevap verdi: dolu
        }
        throw new DriveLineException($"Hatta {other.Slave} adresinde başka bir cihaz cevap veriyor. Ayar değiştirilmedi; başka adres seç ya da o cihazı hattan çıkar.");
    }

    private async Task<(IRegisterLink Link, LineSetting Line)> LocateAsync(IEnumerable<LineSetting> candidates, WriteStep step, Action<string> status, CancellationToken ct)
    {
        var lines = candidates.Distinct().ToList();
        for (var i = 0; i <= WaitAttempts; i++)
        {
            ct.ThrowIfCancellationRequested();
            foreach (var line in lines)
            {
                try
                {
                    var link = await connect(line);
                    var back = await link.ReadAsync(step.Parameter.RegisterAddress!.Value, ct);
                    if (back == step.Raw) return (link, line);
                    throw new DriveRejectedException($"{step.Parameter.Code} değişmedi: geri okunan {step.Parameter.Format(step.Parameter.FromRaw(back))}. Ayar panelden girilmeli.");
                }
                catch (DriveLineException)
                {
                    // bu ayarda cevap yok, sıradakini dene
                }
            }
            status($"Sürücünün enerjisini kes, ekranı sönünce yeniden ver. Yeni ayarla bekleniyor: {lines[^1]}");
            await Task.Delay(WaitDelay, ct);
        }
        throw new DriveLineException($"Ayar yazıldı ama sürücü yeni ayarla cevap vermedi ({lines[^1]}). Enerjisini kesip ver, sonra “Bul ve bağlan” de.");
    }
}
