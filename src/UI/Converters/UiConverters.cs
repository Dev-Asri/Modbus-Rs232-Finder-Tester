using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using ModbusStudio.Core.Models;

namespace ModbusStudio.UI.Converters;

public sealed class BoolToVisibilityConverter : IValueConverter
{
    public bool Invert { get; set; }

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        bool flag = value is bool b && b;
        if (Invert) flag = !flag;
        return flag ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

public sealed class EnumEqualsVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is null || parameter is null)
            return Visibility.Collapsed;

        string target = parameter.ToString() ?? string.Empty;
        string actual = value.ToString() ?? string.Empty;
        return target.Split('|', StringSplitOptions.RemoveEmptyEntries)
            .Any(t => string.Equals(t.Trim(), actual, StringComparison.OrdinalIgnoreCase))
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

public sealed class AlarmStateToBrushConverter : IValueConverter
{
    private static readonly Brush NormalBrush = Brushes.Transparent;
    private static readonly Brush LowBrush = new SolidColorBrush(Color.FromArgb(45, 59, 130, 246));
    private static readonly Brush HighBrush = new SolidColorBrush(Color.FromArgb(55, 239, 68, 68));

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value is AlarmState state
            ? state switch
            {
                AlarmState.LowAlarm => LowBrush,
                AlarmState.HighAlarm => HighBrush,
                _ => NormalBrush
            }
            : NormalBrush;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

public sealed class FrameDirectionToBrushConverter : IValueConverter
{
    private static readonly Brush TxBrush = new SolidColorBrush(Color.FromRgb(14, 116, 144));
    private static readonly Brush RxBrush = new SolidColorBrush(Color.FromRgb(21, 128, 61));

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value is FrameDirection dir && dir == FrameDirection.Tx ? TxBrush : RxBrush;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
