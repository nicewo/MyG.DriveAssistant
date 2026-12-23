using System.Windows.Controls;
using System.Windows.Data;

namespace MyG.DriveAssistant.Views;

public partial class WizardView : UserControl
{
    public WizardView() => InitializeComponent();

    /// <summary>Yeni adım her zaman baştan görünsün.</summary>
    private void OnStepChanged(object? sender, DataTransferEventArgs e)
    {
        if (ReferenceEquals(e.TargetObject, Scroller)) Scroller.ScrollToTop();
    }
}
