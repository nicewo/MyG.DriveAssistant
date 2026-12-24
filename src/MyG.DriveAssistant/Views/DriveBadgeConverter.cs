using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using MyG.DriveAssistant.Core.Drives;

namespace MyG.DriveAssistant.Views;

/// <summary>
/// Değerler: sürücü profili, <see cref="VerificationStore"/>. Parametre "text" ise rozet yazısı, "brush" ise rengi verir
/// (doğrulanmış yeşil, denenmemiş turuncu).
/// </summary>
public sealed class DriveBadgeConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object? parameter, CultureInfo culture)
    {
        if (values.Length < 2 || values[0] is not DriveProfile drive) return parameter as string == "brush" ? Brushes.Transparent : "";
        var badge = DriveBadge.Of(drive, values[1] as VerificationStore);
        if (parameter as string == "text") return badge.Text;
        var key = badge.IsVerified ? "Green" : "Orange";
        return Application.Current?.TryFindResource(key) as Brush ?? Brushes.Gray;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object? parameter, CultureInfo culture) => throw new NotSupportedException();
}
