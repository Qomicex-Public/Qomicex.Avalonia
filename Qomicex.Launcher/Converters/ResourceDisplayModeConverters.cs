using Avalonia.Data.Converters;
using Qomicex.Launcher.Models.Config;
using System;
using System.Globalization;

namespace Qomicex.Launcher.Converters
{
    /// <summary>
    /// 检查 DisplayMode 是否等于指定值，用于切换布局可见性
    /// 用法：IsVisible="{Binding DisplayMode, Converter={StaticResource DisplayModeEquals}, ConverterParameter=Waterfall}"
    /// </summary>
    public class DisplayModeEqualsConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is ResourceDisplayMode mode && parameter is string modeStr
                && Enum.TryParse<ResourceDisplayMode>(modeStr, out var targetMode))
            {
                return mode == targetMode;
            }
            return false;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }

    /// <summary>
    /// DisplayMode 为 Waterfall 时返回 true
    /// </summary>
    public class IsWaterfallConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => value is ResourceDisplayMode mode && mode == ResourceDisplayMode.Waterfall;

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }

    /// <summary>
    /// DisplayMode 为 CardGrid 时返回 true
    /// </summary>
    public class IsCardGridConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => value is ResourceDisplayMode mode && mode == ResourceDisplayMode.CardGrid;

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }

    /// <summary>
    /// DisplayMode 为 HorizontalList 时返回 true
    /// </summary>
    public class IsHorizontalListConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => value is ResourceDisplayMode mode && mode == ResourceDisplayMode.HorizontalList;

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}
