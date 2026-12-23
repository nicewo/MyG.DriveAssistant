using System.Windows;
using System.Windows.Threading;
using MyG.DriveAssistant.Services;
using MyG.DriveAssistant.ViewModels;

namespace MyG.DriveAssistant;

public partial class App : Application
{
    private AppLog? _log;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        _log = new AppLog();
        DispatcherUnhandledException += OnUnhandled;
        UiHangDetector.Start(Dispatcher, _log);

        var vm = new MainViewModel(_log, new UpdateService(_log), new DriveLinkHost(_log) { AutoConfirm = e.Args is ["--smoke", _] });
        var window = new MainWindow(vm);
        MainWindow = window;
        if (e.Args is ["--smoke", var folder])
        {
            Shutdown(SmokeTest.Run(window, vm, folder));
            return;
        }
        window.Show();
    }

    private void OnUnhandled(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        _log?.Error($"Beklenmeyen hata: {e.Exception}");
        e.Handled = true;
    }
}
