using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;
using MyG.DriveAssistant.ViewModels;

namespace MyG.DriveAssistant;

public partial class MainWindow : Window
{
    private const int DwmwaUseImmersiveDarkMode = 20;
    private const int DwmwaWindowCornerPreference = 33;
    private const int DwmwcpRound = 2;

    [LibraryImport("dwmapi.dll")]
    private static partial int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

    private readonly MainViewModel _vm;
    private bool _cleanupDone;

    public MainWindow(MainViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        DataContext = vm;
        SourceInitialized += (_, _) => ApplyDwmStyle();
        StateChanged += (_, _) => UpdateMaximizedLook();
        ContentRendered += async (_, _) => await vm.InitializeAsync();
    }

    /// <summary>Windows 11: yuvarlak köşe + koyu sistem menüsü/çerçeve. Windows 10'da sessizce yok sayılır.</summary>
    private void ApplyDwmStyle()
    {
        var hwnd = new WindowInteropHelper(this).Handle;
        var round = DwmwcpRound;
        var dark = 1;
        _ = DwmSetWindowAttribute(hwnd, DwmwaWindowCornerPreference, ref round, sizeof(int));
        _ = DwmSetWindowAttribute(hwnd, DwmwaUseImmersiveDarkMode, ref dark, sizeof(int));
    }

    /// <summary>Ekranı kaplayınca Windows pencereyi kenar kalınlığı kadar taşırır; içerik kesilmesin diye iç boşluk verilir.</summary>
    private void UpdateMaximizedLook()
    {
        var max = WindowState == WindowState.Maximized;
        var f = SystemParameters.WindowResizeBorderThickness;
        RootBorder.Margin = max ? new Thickness(f.Left + 4, f.Top + 4, f.Right + 4, f.Bottom + 4) : new Thickness(0);
        RootBorder.BorderThickness = new Thickness(max ? 0 : 1);
        MaxButton.Content = max ? "\uE923" : "\uE922";
        MaxButton.ToolTip = max ? "Önceki boyut" : "Ekranı kapla";
    }

    private void OnMinimize(object sender, RoutedEventArgs e) => SystemCommands.MinimizeWindow(this);

    private void OnMaximizeRestore(object sender, RoutedEventArgs e)
    {
        if (WindowState == WindowState.Maximized) SystemCommands.RestoreWindow(this);
        else SystemCommands.MaximizeWindow(this);
    }

    private void OnCloseClick(object sender, RoutedEventArgs e) => Close();

    /// <summary>Kapanışta indirilmiş güncelleme kurulur. Close() Closing olayının içinden çağrılmaz (WPF hata verir).</summary>
    protected override async void OnClosing(CancelEventArgs e)
    {
        if (_cleanupDone)
        {
            base.OnClosing(e);
            return;
        }
        e.Cancel = true;
        ClosingOverlay.Visibility = Visibility.Visible;
        IsEnabled = false;
        try
        {
            await Task.WhenAny(_vm.ShutdownAsync(), Task.Delay(TimeSpan.FromSeconds(5)));
        }
        catch (Exception)
        {
            // Kapanışta hata olsa da pencere kapanmalı
        }
        finally
        {
            _cleanupDone = true;
            _ = Dispatcher.BeginInvoke(Close, DispatcherPriority.Background);
        }
    }
}
