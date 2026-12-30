using System.Globalization;
using System.Text;
using MyG.DriveAssistant.Core.Link;
using MyG.DriveAssistant.Core.Modbus;
using MyG.DriveAssistant.ViewModels;

namespace MyG.DriveAssistant.Mobile.Services;

/// <summary>Ortak <see cref="DriveLinkViewModel"/> için USB-seri, dosya ve onay işlemleri.</summary>
public sealed class AndroidDriveLinkHost : IDriveLinkHost
{
    private const long MaxLogBytes = 1024 * 1024;
    private const string OtherFile = "Başka dosya";
    private const string Cancel = "Vazgeç";

    private readonly Lock _logGate = new();

    private static string BackupFolder => Path.Combine(FileSystem.AppDataDirectory, "yedek");
    private static string LogPath => Path.Combine(FileSystem.AppDataDirectory, "gunluk.txt");

    public async Task<IReadOnlyList<PortChoice>> GetPortsAsync() =>
        [.. (await UsbPortCatalog.GetPortsAsync()).Select(p => new PortChoice(p.Id, p.Name))];

    public async Task<DriveLine> OpenAsync(string port, ScanCombo combo, Action<string> lost)
    {
        var session = await UsbSerialSession.OpenAsync(port, combo.BaudRate, combo.DataBits, combo.Parity, combo.StopBits);
        var master = new ModbusMaster { Ascii = combo.Protocol == ScanProtocol.Ascii, SkipEcho = true };
        session.DataReceived += data => master.Feed(data);
        session.Faulted += reason => MainThread.BeginInvokeOnMainThread(() => lost(reason));
        return new DriveLine(combo, master, session.WriteAsync, session.DisposeAsync);
    }

    public string SaveBackup(DriveBackup backup)
    {
        var folder = BackupFolder;
        Directory.CreateDirectory(folder);
        var name = $"{backup.Time.ToString("yyyy-MM-dd_HH-mm-ss", CultureInfo.InvariantCulture)}_{backup.DriveId}{(backup.Simulated ? "_simulasyon" : "")}";
        var path = Path.Combine(folder, name);
        File.WriteAllText(path + ".json", backup.ToJson());
        File.WriteAllText(path + ".csv", backup.ToCsv(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        return path + ".csv";
    }

    public Task<string?> OpenBackupAsync() => MainThread.InvokeOnMainThreadAsync(async () =>
    {
        if (CurrentPage is not { } page) return null;

        // Ad tarih-saat ile başlar: ters sıra = en yeni üstte
        string[] names = Directory.Exists(BackupFolder)
            ? [.. Directory.EnumerateFiles(BackupFolder, "*.json").Select(f => Path.GetFileName(f)).OrderDescending(StringComparer.Ordinal)]
            : [];
        var choice = await page.DisplayActionSheetAsync("Yedekten yükle", Cancel, null, [.. names, OtherFile]);
        if (choice == OtherFile)
        {
            if (await FilePicker.Default.PickAsync(new PickOptions { PickerTitle = "Yedekten yükle" }) is not { } file) return null;
            await using var stream = await file.OpenReadAsync();
            using var reader = new StreamReader(stream);
            return await reader.ReadToEndAsync();
        }

        return choice is not null && names.Contains(choice)
            ? await File.ReadAllTextAsync(Path.Combine(BackupFolder, choice))
            : null;
    });

    // Android uyarı penceresi uzun metni kendisi kaydırır; geri tuşu / dışına dokunma "Vazgeç" sayılır
    public Task<bool> ConfirmAsync(string title, string text) => MainThread.InvokeOnMainThreadAsync(
        async () => CurrentPage is { } page && await page.DisplayAlertAsync(title, text, "Yaz", Cancel));

    public void Log(string text, bool error)
    {
        var line = $"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)} {(error ? "HATA" : "BİLGİ")} {text}{Environment.NewLine}";
        lock (_logGate)
        {
            try
            {
                var info = new FileInfo(LogPath);
                if (info.Exists && info.Length + Encoding.UTF8.GetByteCount(line) > MaxLogBytes) TrimLog();
                File.AppendAllText(LogPath, line);
            }
            catch (IOException) { /* günlük yazılamadı diye işlem durmaz */ }
            catch (UnauthorizedAccessException) { }
        }
    }

    // Eski yarıyı at, satır başından devam et
    private static void TrimLog()
    {
        var bytes = File.ReadAllBytes(LogPath);
        var start = Math.Max(0, bytes.Length - (int)(MaxLogBytes / 2));
        start = Array.IndexOf(bytes, (byte)'\n', start) + 1;
        File.WriteAllBytes(LogPath, start > 0 ? bytes[start..] : []);
    }

    private static Page? CurrentPage => Application.Current?.Windows.FirstOrDefault()?.Page;
}
