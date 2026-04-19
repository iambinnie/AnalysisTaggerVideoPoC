using System.Globalization;

namespace AnalysisTaggerVideoPoC.Converters;

public class PlayPauseTextConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is true ? "⏸ Pause" : "▶ Play";

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}