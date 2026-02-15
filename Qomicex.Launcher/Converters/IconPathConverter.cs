using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using System;
using System.Globalization;
using System.IO;

namespace Qomicex.Launcher.Converters
{
    /// <summary>
    /// 图标路径转换器，将字符串路径转换为 Bitmap
    /// </summary>
    public class IconPathConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string iconPath && !string.IsNullOrEmpty(iconPath))
            {
                try
                {
                    if (File.Exists(iconPath))
                    {
                        return new Bitmap(iconPath);
                    }
                }
                catch
                {
                    // 加载失败返回 null
                }
            }

            return null;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
