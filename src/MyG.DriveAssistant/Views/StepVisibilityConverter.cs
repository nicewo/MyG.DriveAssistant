using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace MyG.DriveAssistant.Views;

/// <summary>Seçili adım numarası parametreyle aynıysa görünür. Parametre "3-4" gibi liste olabilir.</summary>
public sealed class StepVisibilityConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is int step && (parameter as string)?.Split('-').Contains(step.ToString(CultureInfo.InvariantCulture)) == true
            ? Visibility.Visible
            : Visibility.Collapsed;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotSupportedException();
}
