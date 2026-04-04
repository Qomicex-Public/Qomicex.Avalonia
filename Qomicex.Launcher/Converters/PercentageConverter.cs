using Avalonia.Data.Converters;
using System;
using System.Globalization;

namespace Qomicex.Launcher.Converters;

/// <summary>
/// 百分比转换器，将输入值乘以参数指定的百分比（0.0-1.0）
/// </summary>
public class PercentageConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is double doubleValue)
        {
            double percentage = 0.8; // 默认 80%
            if (parameter is double paramDouble)
                percentage = paramDouble;
            else if (parameter is string paramString && double.TryParse(paramString, out double parsed))
                percentage = parsed;

            return doubleValue * percentage;
        }
        return null;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}