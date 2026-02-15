using Avalonia;
using Avalonia.Data.Converters;
using Avalonia.Media;
using Qomicex.Launcher.Models;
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

    /// <summary>
    /// 实例标签类型转资源键转换器
    /// </summary>
    public class InstanceTagTypeToBrushKeyConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is InstanceTagType tagType)
            {
                return tagType switch
                {
                    InstanceTagType.Version => "AccentLowBrush",
                    InstanceTagType.Loader => "InfoLightBrush",
                    InstanceTagType.Extra => "WarningLightBrush",
                    _ => "AccentLowBrush"
                };
            }
            return "AccentLowBrush";
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 实例标签类型转前景资源键转换器
    /// </summary>
    public class InstanceTagTypeToForegroundKeyConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is InstanceTagType tagType)
            {
                return tagType switch
                {
                    InstanceTagType.Version => "AccentBrush",
                    InstanceTagType.Loader => "InfoBrush",
                    InstanceTagType.Extra => "WarningBrush",
                    _ => "AccentBrush"
                };
            }
            return "AccentBrush";
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 标签类型转背景画刷转换器（从主题资源获取）
    /// </summary>
    public class TagTypeToBrushConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is InstanceTagType tagType)
            {
                var resourceKey = tagType switch
                {
                    InstanceTagType.Version => "AccentLowBrush",
                    InstanceTagType.Loader => "InfoLightBrush",
                    InstanceTagType.Extra => "WarningLightBrush",
                    _ => "AccentLowBrush"
                };

                if (Application.Current?.Resources[resourceKey] is IBrush brush)
                {
                    return brush;
                }

                // 回退颜色
                return tagType switch
                {
                    InstanceTagType.Version => new SolidColorBrush(Color.Parse("#1E3A5F")),
                    InstanceTagType.Loader => new SolidColorBrush(Color.Parse("#1E3A2B")),
                    InstanceTagType.Extra => new SolidColorBrush(Color.Parse("#3A2B1E")),
                    _ => new SolidColorBrush(Color.Parse("#1E3A5F"))
                };
            }
            return new SolidColorBrush(Color.Parse("#1E3A5F"));
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 标签类型转前景画刷转换器（从主题资源获取）
    /// </summary>
    public class TagTypeToForegroundConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is InstanceTagType tagType)
            {
                var resourceKey = tagType switch
                {
                    InstanceTagType.Version => "AccentBrush",
                    InstanceTagType.Loader => "InfoBrush",
                    InstanceTagType.Extra => "WarningBrush",
                    _ => "AccentBrush"
                };

                if (Application.Current?.Resources[resourceKey] is IBrush brush)
                {
                    return brush;
                }

                // 回退颜色
                return tagType switch
                {
                    InstanceTagType.Version => new SolidColorBrush(Color.Parse("#4A9EFF")),
                    InstanceTagType.Loader => new SolidColorBrush(Color.Parse("#4ADE80")),
                    InstanceTagType.Extra => new SolidColorBrush(Color.Parse("#FBBF24")),
                    _ => new SolidColorBrush(Color.Parse("#4A9EFF"))
                };
            }
            return new SolidColorBrush(Color.Parse("#4A9EFF"));
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 标签类型转 CSS 类名转换器
    /// </summary>
    public class TagTypeToClassConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is InstanceTagType tagType)
            {
                return tagType switch
                {
                    InstanceTagType.Version => "Version",
                    InstanceTagType.Loader => "Loader",
                    InstanceTagType.Extra => "Extra",
                    _ => "Version"
                };
            }
            return "Version";
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 检查是否为 Version 标签类型
    /// </summary>
    public class IsVersionTagConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value is InstanceTagType.Version;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 检查是否为 Loader 标签类型
    /// </summary>
    public class IsLoaderTagConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value is InstanceTagType.Loader;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 检查是否为 Extra 标签类型
    /// </summary>
    public class IsExtraTagConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value is InstanceTagType.Extra;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
