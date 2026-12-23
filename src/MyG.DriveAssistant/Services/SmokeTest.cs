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
            var w = vm.Wizard;
            foreach (var drive in w.Drives)
            {
                foreach (var recipe in w.Recipes)
                {
                    w.SelectedBrand = drive.Brand;
                    w.SelectedDrive = drive;
                    w.SelectedSupply = w.Supplies[^1];
                    w.SelectedRecipe = recipe;
                    (w.MotorPower, w.MotorVoltage, w.MotorCurrent, w.MotorSpeed) = ("1.5", "400", "3.4", "1420");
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
