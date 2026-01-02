using Avalonia.Data.Converters;
using System;
using System.Globalization;

namespace Qomicex.Launcher.Converters
{
    public class SpacerHeightConverter : IValueConverter
    {
        public static readonly SpacerHeightConverter Instance = new();

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is double totalHeight)
            {
                // 减去已知项目高度：3 个按钮 × (40高度 + 6间距) + 设置底部10 + 上下边距估算
                double usedHeight = 40 * 3 + 6 * 2 + 10 + 20; // 保守估计
                return Math.Max(0, totalHeight - usedHeight);
            }
            return 0;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}