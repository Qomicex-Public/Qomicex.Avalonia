using Avalonia.Data.Converters;
using System;
using System.Globalization;

namespace Qomicex.Launcher.Converters
{
    /// <summary>
    /// 下载量缩写：>=1000000 → "1.2M"，>=1000 → "3.4K"
    /// </summary>
    public class DownloadCountConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is long count)
            {
                if (count >= 1_000_000)
                    return $"{(count / 1_000_000.0):0.#}M";
                if (count >= 1_000)
                    return $"{(count / 1_000.0):0.#}K";
                return count.ToString();
            }
            return "0";
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => 0L;
    }
}
