using MyG.DriveAssistant.Core.Drives;

namespace MyG.DriveAssistant.Core.Link;

public enum ChangeState
{
    /// <summary>Sürücüde zaten bu değer var.</summary>
    Same,
    Different,
    /// <summary>Haberleşmeden yazılmaz: hattı koparır ya da çalışma modunu değiştirir.</summary>
    PanelOnly,
    /// <summary>Hat ayarı: <see cref="LineChanger"/> ile yazılıp yeniden bağlanılır.</summary>
    LineChange,
    Unreadable,
}

public sealed record DriveChange(PlanItem Item, ushort? Current, ChangeState State)
{
    public string CurrentText => Current is { } raw ? Item.Parameter.Format(Item.Parameter.FromRaw(raw)) : "—";
}

public sealed record DriveComparison(IReadOnlyList<DriveChange> Changes, IReadOnlyList<PlanMessage> Messages)
{
    public bool Blocked => Messages.Any(m => m.Level == MessageLevel.Error);
}

public enum WriteResult { Verified, Rejected, Mismatch, Skipped }

public sealed record WriteStep(DriveParameter Parameter, ushort Raw);

public sealed record WriteOutcome(DriveParameter Parameter, WriteResult Result, ushort? ReadBack, string? Detail);

/// <summary>
/// Yedekle → karşılaştır → yaz → geri oku. Güvenlik ilkeleri burada uygulanır:
/// motor dönüyorsa yazılmaz, start komutu register'ına hiç yazılmaz, kumanda kaynağı ancak öncekilerin hepsi doğrulanınca yazılır.
/// </summary>
public static class DriveTuner
{
    private static readonly HashSet<string> LineRoles = ["commAddress", "commBaud", "commFormat", "commParity", "commStopBits", "commEnable"];
    private static readonly HashSet<string> SourceRoles = ["freqSource", "runSource"];

    public static bool IsPanelOnly(DriveParameter p)
    {
        ArgumentNullException.ThrowIfNull(p);
        return p.PanelOnly || p.RegisterAddress is null || LineRoles.Contains(p.Role);
    }

    public static async Task<DriveBackup> BackupAsync(IRegisterLink link, DriveProfile drive, string line, bool simulated, Action<int, int>? progress = null, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(link);
        ArgumentNullException.ThrowIfNull(drive);
        var list = drive.Parameters.Where(p => p.RegisterAddress is not null).ToList();
        var entries = new List<BackupEntry>();
        foreach (var p in list)
        {
            progress?.Invoke(entries.Count, list.Count);
            var address = $"{p.RegisterAddress:X4}H";
            try
            {
                var raw = await link.ReadAsync(p.RegisterAddress!.Value, ct);
                entries.Add(new(p.Code, p.Name, address, raw, p.Format(p.FromRaw(raw)), null));
            }
            catch (DriveRejectedException ex)
            {
                entries.Add(new(p.Code, p.Name, address, null, "", ex.Message));
            }
        }
        return new DriveBackup(1, drive.Id, drive.ToString(), DateTime.Now, line, simulated, entries);
    }

    /// <param name="current">Koda göre sürücüdeki ham değerler (yedek + sonradan yazılanlar).</param>
    public static DriveComparison Compare(SetupPlan plan, IReadOnlyDictionary<string, ushort> current)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(current);
        var messages = new List<PlanMessage>();

        // Yanlış seri seçildiyse adresler tutmaz: okunamayan ya da aralık dışı değer çoğalır
        var known = plan.Drive.Parameters.Where(p => p.RegisterAddress is not null).ToList();
        var odd = known.Where(p => !current.TryGetValue(p.Code, out var raw) || (!p.ReadOnly && p.Check(p.FromRaw(raw)) is not null)).Select(p => p.Code).ToList();
        if (odd.Count * 5 > known.Count)
        {
            messages.Add(new(MessageLevel.Error, $"{odd.Count} / {known.Count} parametre {plan.Drive} serisine uymuyor. 1. adımdaki seriyi sürücü etiketiyle karşılaştır; bu haliyle yazılmaz."));
        }
        else if (odd.Count > 0)
        {
            messages.Add(new(MessageLevel.Warning, $"Beklenmeyen ya da okunamayan değer: {string.Join(", ", odd)}. Bu parametreleri panelden kontrol et."));
        }

        if (plan.Drive.ParameterByRole("ratedCurrent") is { } rated && current.TryGetValue(rated.Code, out var ratedRaw) && ratedRaw > 0)
        {
            var amps = rated.FromRaw(ratedRaw);
            var ratio = plan.Motor.Current / amps;
            var text = $"Sürücü {amps:0.##} A, motor {plan.Motor.Current:0.##} A (%{ratio * 100:0}).";
            if (ratio > 1.2m) messages.Add(new(MessageLevel.Error, text + " Motor bu sürücüye büyük; akım satırını (yıldız / üçgen) ve sürücü seçimini kontrol et."));
            else if (ratio > 1m) messages.Add(new(MessageLevel.Warning, text + " Motor akımı sürücü anma akımını aşıyor."));
            else if (ratio < 0.3m) messages.Add(new(MessageLevel.Warning, text + " Motor sürücüye göre çok küçük; motor koruması zayıf kalabilir."));
            else messages.Add(new(MessageLevel.Info, text));
        }

        var changes = plan.Items.Select(i =>
        {
            ushort? now = current.TryGetValue(i.Code, out var raw) ? raw : null;
            var state = now == i.Raw ? ChangeState.Same : now is not null && LineChanger.IsLineSetting(i.Parameter) ? ChangeState.LineChange : IsPanelOnly(i.Parameter) ? ChangeState.PanelOnly : now is null ? ChangeState.Unreadable : ChangeState.Different;
            return new DriveChange(i, now, state);
        }).ToList();
        return new DriveComparison(changes, messages);
    }

    /// <summary>
    /// Yedekteki değerlerden sürücüde farklı olanları yazma sırasıyla verir (yedeğe dönme ya da aynı seri başka sürücüye kopyalama).
    /// Reset, haberleşme ve çalışma modu parametreleri kopyalanmaz.
    /// </summary>
    /// <exception cref="FormatException">Yedek bu sürücüye yüklenemez.</exception>
    public static IReadOnlyList<WriteStep> RestoreSteps(DriveProfile drive, DriveBackup backup, IReadOnlyDictionary<string, ushort> current, bool simulated)
    {
        ArgumentNullException.ThrowIfNull(drive);
        ArgumentNullException.ThrowIfNull(backup);
        ArgumentNullException.ThrowIfNull(current);
        if (backup.Schema != 1 || backup.Entries is null) throw new FormatException("Bu dosya MyG Drive Assistant yedeği değil.");
        if (backup.DriveId != drive.Id) throw new FormatException($"Yedek {backup.Drive} sürücüsünden alınmış; {drive} sürücüsüne yüklenmez.");
        if (backup.Simulated && !simulated) throw new FormatException("Bu yedek simülasyondan alınmış; gerçek sürücüye yüklenmez.");
        var saved = backup.Entries.Where(e => e.Raw is not null).GroupBy(e => e.Code, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.First().Raw!.Value, StringComparer.Ordinal);

        // Motor akımı ve koruma sürücü gücüne bağlı: farklı güçteki sürücüye kopyalanmaz
        if (drive.ParameterByRole("ratedCurrent") is { } rated
            && saved.TryGetValue(rated.Code, out var from) && current.TryGetValue(rated.Code, out var to) && from != to)
        {
            throw new FormatException($"Güçler farklı: yedek {rated.FromRaw(from):0.##} A, bağlı sürücü {rated.FromRaw(to):0.##} A. Bu yedek yüklenmez.");
        }
        return
        [
            .. drive.Parameters
                .Where(p => !p.ReadOnly && p.Role != "reset" && !IsPanelOnly(p))
                .Where(p => saved.TryGetValue(p.Code, out var raw) && current.TryGetValue(p.Code, out var now) && raw != now && p.Check(p.FromRaw(raw)) is null)
                .OrderBy(p => p.Role switch { "timeUnit" => 0, "freqSource" => 2, "runSource" => 3, _ => 1 })
                .Select(p => new WriteStep(p, saved[p.Code])),
        ];
    }

    public static async Task EnsureStoppedAsync(IRegisterLink link, DriveProfile drive, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(link);
        ArgumentNullException.ThrowIfNull(drive);
        var address = drive.Communication.StoppedCheck ?? throw new InvalidOperationException($"{drive} için haberleşme tanımlı değil.");
        ushort hz;
        try
        {
            hz = await link.ReadAsync(address, ct);
        }
        catch (DriveRejectedException ex)
        {
            throw new DriveLineException($"Motorun durduğu okunamadı, yazılmadı. {ex.Message}");
        }
        if (hz != 0) throw new DriveLineException("Motor dönüyor (çıkış frekansı sıfır değil). Yazma durduruldu; motoru durdurup tekrar dene.");
    }

    /// <summary>Verilen sırayla yazar. Hat koparsa ya da motor dönerse istisna atar; o ana kadarkiler <paramref name="report"/> ile bildirilmiştir.</summary>
    public static async Task WriteAsync(IRegisterLink link, DriveProfile drive, IReadOnlyList<WriteStep> steps, Action<WriteOutcome> report, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(drive);
        ArgumentNullException.ThrowIfNull(steps);
        ArgumentNullException.ThrowIfNull(report);
        if (steps.FirstOrDefault(s => IsPanelOnly(s.Parameter) || s.Parameter.ReadOnly) is { } bad)
        {
            throw new ArgumentException($"{bad.Parameter.Code} haberleşmeden yazılmaz.", nameof(steps));
        }
        var failed = false;
        var written = false;
        try
        {
            foreach (var s in steps)
            {
                ct.ThrowIfCancellationRequested();
                if (failed && SourceRoles.Contains(s.Parameter.Role))
                {
                    report(new(s.Parameter, WriteResult.Skipped, null, "önceki hata yüzünden yazılmadı"));
                    continue;
                }
                await EnsureStoppedAsync(link, drive, ct);
                var address = s.Parameter.RegisterAddress!.Value;
                try
                {
                    try
                    {
                        // Yazma başladıysa iptal onu yarıda kesmesin: geri okuma mutlaka yapılır
                        await link.WriteAsync((ushort)(address + drive.Communication.WriteOffsetValue), s.Raw, CancellationToken.None);
                    }
                    catch (DriveLineException)
                    {
                        // Cevap kaybolmuş olabilir; sonucu geri okuma söyler
                    }
                    written = true;
                    var back = await link.ReadAsync(address, CancellationToken.None);
                    var ok = back == s.Raw;
                    failed |= !ok;
                    report(new(s.Parameter, ok ? WriteResult.Verified : WriteResult.Mismatch, back, ok ? null : $"geri okunan {s.Parameter.Format(s.Parameter.FromRaw(back))}"));
                }
                catch (DriveRejectedException ex)
                {
                    failed = true;
                    report(new(s.Parameter, WriteResult.Rejected, null, ex.Message));
                }
            }
        }
        finally
        {
            if (written) await SaveAsync(link, drive);
        }
    }

    /// <summary>ABB: haberleşmeden yazılanlar ayrıca kaydedilmezse enerji kesilince kaybolur.</summary>
    internal static async Task SaveAsync(IRegisterLink link, DriveProfile drive)
    {
        if (drive.Communication.Save is not { } address) return;
        try
        {
            await link.WriteAsync(address, 1, CancellationToken.None);
            for (var i = 0; i < 20; i++)
            {
                if (await link.ReadAsync(address, CancellationToken.None) == 0) return;
                await Task.Delay(250);
            }
        }
        catch (DriveRejectedException ex)
        {
            throw new DriveLineException($"Değerler yazıldı ama kalıcı belleğe kaydedilemedi: {ex.Message}");
        }
        throw new DriveLineException("Değerler yazıldı ama kalıcı belleğe kayıt tamamlanmadı; enerji kesilirse kaybolabilir.");
    }
}
