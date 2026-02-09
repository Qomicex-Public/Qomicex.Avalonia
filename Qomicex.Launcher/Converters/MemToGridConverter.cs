using Avalonia;
using Avalonia.Data.Converters;
using System;
using System.Globalization;

namespace Qomicex.Launcher.Converters
{
    public class MemToGridConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is double mem && mem > 0)
            {
                // 返回 GridLength 的星号格式字符串，如 "6144*"
                return $"{mem}*";
            }
            return "0*";
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
