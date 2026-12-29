using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace MyG.DriveAssistant.Views;

public partial class WizardView : UserControl
{
    public WizardView() => InitializeComponent();

    // Motor alanına girince metnin tamamı seçilir: yazınca eskisi silinir
    private void OnMotorFieldFocus(object sender, KeyboardFocusChangedEventArgs e) => (e.NewFocus as TextBox)?.SelectAll();

    private void OnMotorFieldClick(object sender, MouseButtonEventArgs e)
    {
        for (var d = e.OriginalSource as DependencyObject; d is Visual; d = VisualTreeHelper.GetParent(d))
        {
            if (d is not TextBox { IsKeyboardFocusWithin: false } box) continue;
            box.Focus();
            e.Handled = true; // tıklama seçimi bozmasın
            return;
        }
    }

    /// <summary>Yeni adım her zaman baştan görünsün.</summary>
    private void OnStepChanged(object? sender, DataTransferEventArgs e)
    {
        if (ReferenceEquals(e.TargetObject, Scroller)) Scroller.ScrollToTop();
    }
}
