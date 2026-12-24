using System.Diagnostics;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using MyG.DriveAssistant.ViewModels;

namespace MyG.DriveAssistant.Services;

/// <summary>
/// CI denetimi: "MyG.DriveAssistant.exe --smoke klasör". Pencereyi örnek veriyle açar, her adımı gezip PNG'ye çizer.
/// XAML ya da binding hatasında çıkış kodu 1 olur; bozuk arayüz yayınlanmaz (açılmayan program kendini güncelleyemez).
/// </summary>
public static class SmokeTest
{
    private sealed class Collector : TraceListener
    {
        public List<string> Lines { get; } = [];
        public override void Write(string? message) { }
        public override void WriteLine(string? message) => Lines.Add(message ?? "");
    }

    public static int Run(MainWindow window, MainViewModel vm, string folder)
    {
        var bindings = new Collector();
        PresentationTraceSources.Refresh();
        PresentationTraceSources.DataBindingSource.Listeners.Add(bindings);
        PresentationTraceSources.DataBindingSource.Switch.Level = SourceLevels.Error;
        var report = new List<string>();
        try
        {
            Directory.CreateDirectory(folder);
            window.WindowState = WindowState.Normal;
            window.Show();
            Capture("0-bos");
            Wait(vm.Link.RefreshPortsAsync());
            LinkFlow();
            var w = vm.Wizard;
            foreach (var drive in w.Drives)
            {
                foreach (var recipe in w.Recipes)
                {
                    w.SelectedBrand = drive.Brand;
                    w.SelectedDrive = drive;
                    w.SelectedSupply = w.Supplies[^1];
                    w.SelectedRecipe = recipe;
                    (w.MotorPower, w.MotorVoltage, w.MotorCurrent, w.MotorSpeed) = ("1.5", w.SelectedSupply?.Id == "460" ? "400" : "230", "3.4", "1420");
                    if (w.Inputs.FirstOrDefault(i => i.Key == "driveCurrent") is { } rated) rated.Value = "4.2";
                    if (w.SelectedDrive != drive || w.SelectedSupply is null) report.Add($"{drive}: seçim ekranda kayboldu");
                    if (!w.IsReady) report.Add($"{drive} / {recipe}: plan hazır değil: {string.Join(" | ", w.Problems.Select(p => p.Text))}");
                    foreach (var step in vm.Steps)
                    {
                        vm.SelectedStep = step;
                        Capture($"{drive.Id}_{recipe.Id}_{step.Number}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            report.Add(ex.ToString());
        }
        report.AddRange(bindings.Lines.Distinct());
        File.WriteAllLines(Path.Combine(folder, "sonuc.txt"), report.Count == 0 ? ["TAMAM"] : report);
        return report.Count == 0 ? 0 : 1;

        // Simülasyon sürücüsüyle bağlan → karşılaştır → yaz; onay penceresi yerine otomatik evet
        void LinkFlow()
        {
            var w = vm.Wizard;
            w.SelectedDrive = w.Drives.First(d => d.Id == "delta-ms300");
            w.SelectedSupply = w.Supplies[^1];
            w.SelectedRecipe = w.Recipes[0];
            (w.MotorPower, w.MotorVoltage, w.MotorCurrent, w.MotorSpeed) = ("1.5", "400", "3.4", "1420");
            vm.SelectedStep = vm.Steps[4];
            vm.Link.SelectedPort = PortChoice.Simulation;
            Wait(vm.Link.ConnectCommand.ExecuteAsync(null));
            Wait(vm.Link.CompareCommand.ExecuteAsync(null));
            vm.Link.IsSafe = true;
            Capture("1-karsilastir");
            Wait(vm.Link.WriteCommand.ExecuteAsync(null));
            Capture("2-yazildi");
            vm.Link.IsSafe = true;
            if (!vm.Link.ChangeLineCommand.CanExecute(null)) report.Add("simülasyon: haberleşme değiştirme açılmadı");
            Wait(vm.Link.ChangeLineCommand.ExecuteAsync(null));
            Capture("3-yeniden-baglandi");
            if (!vm.Link.IsConnected || vm.Link.HasLineChange) report.Add($"simülasyon: yeni ayarla bağlanmadı ({vm.Link.Status})");
            if (vm.Link.SelectedPort is null) report.Add("port seçimi kayboldu");
            if (w.Rows.Any(r => r.LinkState == "yazılacak")) report.Add($"simülasyon: yazılmayan satır kaldı ({vm.Link.Status})");
            Wait(vm.Link.CloseAsync());
        }

        void Wait(Task task)
        {
            var frame = new DispatcherFrame();
            _ = task.ContinueWith(_ => frame.Continue = false, TaskScheduler.FromCurrentSynchronizationContext());
            Dispatcher.PushFrame(frame);
            task.GetAwaiter().GetResult();
        }

        void Capture(string name)
        {
            // Binding ve yerleşim kuyruğu boşalsın
            window.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
            var bmp = new RenderTargetBitmap((int)window.ActualWidth, (int)window.ActualHeight, 96, 96, PixelFormats.Pbgra32);
            bmp.Render(window);
            var png = new PngBitmapEncoder { Frames = { BitmapFrame.Create(bmp) } };
            using var file = File.Create(Path.Combine(folder, name + ".png"));
            png.Save(file);
        }
    }
}
