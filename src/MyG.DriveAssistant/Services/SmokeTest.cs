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
            ManualFlow();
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

        // "Tüm parametreler": önce gerçek seri, sonra dört sayfası da dolu uydurma sürücü
        void ManualFlow()
        {
            var step = vm.SelectedStep;
            var current = vm.Wizard.MotorCurrent;
            vm.Manual.OpenCommand.Execute(null);
            if (!vm.Manual.IsOpen) report.Add("kılavuz: ekran açılmadı");
            Pages(vm.Manual, "4-kilavuz");
            vm.Manual.OnlySetup = true;
            Capture("4-kilavuz_kurulum");
            vm.Manual.OnlySetup = false;

            var sample = SmokeManual.Create(vm.Wizard);
            sample.OpenCommand.Execute(null);
            window.ManualHost.DataContext = sample;
            Pages(sample, "5-kilavuz-dolu");
            sample.GoToGroupCommand.Execute(sample.Groups[7]);
            Capture("5-kilavuz-dolu_grup");
            if (sample.ActiveGroup != sample.Groups[7]) report.Add($"kılavuz: etkin grup {sample.ActiveGroup?.Code}, 07 olmalı");
            sample.SelectCommand.Execute(sample.Faults);
            Capture("5-kilavuz-dolu_ara-sayfa");
            sample.SelectCommand.Execute(sample.Parameters);
            Capture("5-kilavuz-dolu_geri");
            if (sample.ActiveGroup != sample.Groups[7]) report.Add("kılavuz: sayfa değişince kaydırma yeri kayboldu");
            sample.GoToRegisterCommand.Execute("07-42");
            Capture("5-kilavuz-dolu_adrese-git");
            sample.GoToParameterCommand.Execute("11-55");
            Capture("5-kilavuz-dolu_koda-git");
            if (sample.ActiveGroup != sample.Groups[11]) report.Add("kılavuz: koddan parametreye gidilmedi");

            var (width, height) = (window.Width, window.Height);
            (window.Width, window.Height) = (window.MinWidth, window.MinHeight);
            sample.Query = "0120";
            Capture("5-kilavuz-dolu_ara-kucuk-pencere");
            sample.Query = "bulunmayan";
            Capture("5-kilavuz-dolu_sonuc-yok");
            window.ManualHost.ClearValue(FrameworkElement.DataContextProperty);
            window.ManualHost.SetBinding(FrameworkElement.DataContextProperty, nameof(MainViewModel.Manual));
            vm.Manual.CloseCommand.Execute(null);
            Capture("6-kucuk-pencere");
            (window.Width, window.Height) = (width, height);
            if (vm.SelectedStep != step || vm.Wizard.MotorCurrent != current) report.Add("kılavuz: kapanınca adım ya da değer değişti");

            void Pages(ManualViewModel manual, string name)
            {
                foreach (var page in manual.Pages.Where(p => p.IsVisible))
                {
                    manual.SelectCommand.Execute(page);
                    Capture($"{name}_{page.Kind}");
                }
                manual.SelectCommand.Execute(manual.Parameters);
                manual.Query = "frekans";
                Capture($"{name}_ara");
                manual.Query = "";
            }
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
