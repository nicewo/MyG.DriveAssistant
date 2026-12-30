using System.Globalization;
using System.IO.Ports;
using System.Text;
using System.Windows;
using Microsoft.Win32;
using MyG.DriveAssistant.Core.Link;
using MyG.DriveAssistant.Core.Modbus;
using MyG.DriveAssistant.ViewModels;

namespace MyG.DriveAssistant.Services;

public sealed class DriveLinkHost(AppLog log) : IDriveLinkHost
{
    public async Task<IReadOnlyList<PortChoice>> GetPortsAsync() =>
        [.. (await Task.Run(PortCatalog.GetPorts)).Select(p => new PortChoice(p.Name, p.Display))];

    public async Task<DriveLine> OpenAsync(string port, ScanCombo combo, Action<string> lost)
    {
        var options = new SerialOptions(port, combo.BaudRate, combo.DataBits,
            combo.Parity switch { SerialParity.Even => Parity.Even, SerialParity.Odd => Parity.Odd, _ => Parity.None },
            combo.StopBits == 2 ? StopBits.Two : StopBits.One, Handshake.None, Dtr: true, Rts: true);
        var session = await Task.Run(() => SerialSession.Open(options));
        var master = new ModbusMaster { Ascii = combo.Protocol == ScanProtocol.Ascii, SkipEcho = true };
        session.DataReceived += data => master.Feed(data);
        session.Faulted += reason => Application.Current?.Dispatcher.BeginInvoke(() => lost(reason));
        return new DriveLine(combo, master, session.WriteAsync, session.DisposeAsync);
    }

    private static string BackupFolder => Path.Combine(AppPaths.DataFolder, "yedek");

    public Task<string?> OpenBackupAsync()
    {
        var dialog = new OpenFileDialog { Title = "Yedekten yükle", Filter = "Sürücü yedeği (*.json)|*.json", InitialDirectory = BackupFolder };
        return Task.FromResult(dialog.ShowDialog() == true ? File.ReadAllText(dialog.FileName) : null);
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

    /// <summary>Arayüz denetiminde (--smoke) pencere açılmasın.</summary>
    public bool AutoConfirm { get; init; }

    public Task<bool> ConfirmAsync(string title, string text) =>
        Task.FromResult(AutoConfirm || MessageBox.Show(text, title, MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) == MessageBoxResult.Yes);

    public void Log(string text, bool error)
    {
        if (error) log.Error(text);
        else log.Info(text);
    }
}
