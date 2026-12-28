using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using MyG.DriveAssistant.ViewModels;

namespace MyG.DriveAssistant.Views;

/// <summary>Kılavuz ekranı. Mantık <see cref="ManualViewModel"/>'de; burada yalnız odak, kaydırma ve pano vardır.</summary>
public partial class ManualView : UserControl
{
    private readonly Dictionary<ManualPage, ListBox> _lists;
    private ManualViewModel? _vm;
    private IInputElement? _focusBefore;
    private bool _jumping;

    public ManualView()
    {
        InitializeComponent();
        _lists = new()
        {
            [ManualPage.Parameters] = ParameterList,
            [ManualPage.Diagrams] = DiagramList,
            [ManualPage.Registers] = RegisterList,
            [ManualPage.Faults] = FaultList,
        };
        DataContextChanged += (_, e) => Attach(e.NewValue as ManualViewModel);
        IsVisibleChanged += OnVisibleChanged;
    }

    private void Attach(ManualViewModel? vm)
    {
        if (_vm is not null)
        {
            _vm.ScrollRequested -= OnScrollRequested;
            _vm.PropertyChanged -= OnViewModelChanged;
            foreach (var p in _vm.Pages) p.PropertyChanged -= OnPageChanged;
        }
        _vm = vm;
        if (vm is null) return;
        vm.ScrollRequested += OnScrollRequested;
        vm.PropertyChanged += OnViewModelChanged;
        foreach (var p in vm.Pages) p.PropertyChanged += OnPageChanged;
    }

    /// <summary>Açılınca odak aramada; kapanınca sihirbazda kaldığı yerde.</summary>
    private void OnVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (IsVisible)
        {
            _focusBefore = Keyboard.FocusedElement;
            Dispatcher.BeginInvoke(() => SearchBox.Focus(), DispatcherPriority.Input);
        }
        else
        {
            var target = _focusBefore;
            _focusBefore = null;
            Dispatcher.BeginInvoke(() => target?.Focus(), DispatcherPriority.Input);
        }
    }

    private void OnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Escape:
                // Yazılıp henüz (150 ms) aktarılmamış arama da "dolu" sayılsın; Esc'i pencere işler
                SearchBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
                break;
            case Key.PageDown or Key.PageUp when _vm?.SelectedPage is { } page && ScrollerOf(_lists[page.Kind]) is { } scroller:
                if (e.Key == Key.PageDown) scroller.PageDown();
                else scroller.PageUp();
                e.Handled = true;
                break;
        }
    }

    private void OnPageChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ManualPageViewModel.Rows) && sender is ManualPageViewModel page) ScrollerOf(_lists[page.Kind])?.ScrollToTop();
    }

    private void OnViewModelChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ManualViewModel.ActiveGroup) && _vm?.ActiveGroup is { } group)
        {
            (GroupList.ItemContainerGenerator.ContainerFromItem(group) as FrameworkElement)?.BringIntoView();
        }
    }

    private void OnScrollRequested(ManualPage page, ManualRow row)
    {
        _jumping = true;
        // Sayfa görünür olup yerleşsin
        Dispatcher.BeginInvoke(() => Jump(_lists[page], row), DispatcherPriority.Loaded);
    }

    /// <summary>Satırı listenin en üstüne getirir. Sanallaştırmada yükseklikler tahminidir; birkaç kez düzeltilir.</summary>
    private void Jump(ListBox list, ManualRow row)
    {
        list.SelectedItem = row is ManualGroupRow ? null : row;
        list.UpdateLayout();
        for (var i = 0; i < 5; i++)
        {
            if (list.ItemContainerGenerator.ContainerFromItem(row) is not FrameworkElement container || ScrollerOf(list) is not { } scroller)
            {
                list.ScrollIntoView(row);
                list.UpdateLayout();
                continue;
            }
            var y = container.TranslatePoint(default, scroller).Y;
            if (Math.Abs(y) < 1) break;
            scroller.ScrollToVerticalOffset(scroller.VerticalOffset + y);
            list.UpdateLayout();
        }
        // Listenin sonundaki kısa grup üste çıkamaz; tıklanan grup yine de işaretli kalsın
        Dispatcher.BeginInvoke(() => _jumping = false, DispatcherPriority.ContextIdle);
    }

    private void OnParametersScrolled(object sender, ScrollChangedEventArgs e)
    {
        if (_jumping || _vm is null || !ParameterList.IsVisible || e.OriginalSource is not ScrollViewer scroller) return;
        if (Find<VirtualizingStackPanel>(scroller) is not { } panel) return;
        foreach (UIElement child in panel.Children)
        {
            // İlk 24 pikselde yalnız bir önceki satırın kuyruğu görünüyorsa sıradaki satır esas alınır
            if (child.TranslatePoint(new Point(0, child.RenderSize.Height), scroller).Y <= 24) continue;
            if (ParameterList.ItemContainerGenerator.ItemFromContainer(child) is ManualRow row) _vm.ShowTopRow(row);
            return;
        }
    }

    /// <summary>Adrese tıklama; metin seçildiyse gitmez.</summary>
    private void OnFactClick(object sender, MouseButtonEventArgs e)
    {
        if (sender is TextBox { SelectionLength: 0, DataContext: ManualFact { LinkCode: { } code } }) _vm?.GoToRegisterCommand.Execute(code);
    }

    private void OnCanCopyRows(object sender, CanExecuteRoutedEventArgs e) =>
        e.CanExecute = RegisterList.SelectedItems.OfType<ManualRow>().Any(r => r.CopyText.Length > 0);

    private void OnCopyRows(object sender, ExecutedRoutedEventArgs e)
    {
        var selected = RegisterList.SelectedItems.OfType<ManualRow>().ToHashSet();
        var lines = RegisterList.Items.OfType<ManualRow>().Where(r => r.CopyText.Length > 0 && selected.Contains(r)).Select(r => r.CopyText);
        try
        {
            Clipboard.SetText(string.Join(Environment.NewLine, lines));
        }
        catch (ExternalException)
        {
            // Pano başka programda açık kalmış olabilir
            MessageBox.Show("Pano şu an başka bir programda. Tekrar dene.", "MyG Drive Assistant", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private static ScrollViewer? ScrollerOf(ListBox list) => Find<ScrollViewer>(list);

    private static T? Find<T>(DependencyObject root) where T : DependencyObject
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            if (child is T hit || (hit = Find<T>(child)!) is not null) return hit;
        }
        return null;
    }
}
