using Avalonia.Data.Converters;
using Avalonia.Media;
using System;
using System.Globalization;

namespace Qomicex.Launcher.Converters
{
    /// <summary>
    /// 颜色转画刷转换器
    /// </summary>
    public class ColorToBrushConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is Color color)
            {
                return new SolidColorBrush(color);
            }
            return null;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is SolidColorBrush brush)
            {
                return brush.Color;
            }
            return null;
        }
    }

    /// <summary>
    /// 颜色相等性转换器
    /// </summary>
    public class ColorEqualityConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is Color color1 && parameter is Color color2)
            {
                return color1 == color2;
            }
            return false;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 对象相等性转换器
    /// </summary>
    public class ObjectEqualityConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return Equals(value, parameter);
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool isEqual && isEqual)
            {
                return parameter;
            }
            return null;
        }
    }
}
