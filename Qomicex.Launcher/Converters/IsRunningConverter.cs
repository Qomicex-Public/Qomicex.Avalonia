using Avalonia.Data.Converters;
using Qomicex.Launcher.Models;
using System;
using System.Globalization;

namespace Qomicex.Launcher.Converters;

/// <summary>
/// 转换 InstanceRunningState 为布尔值或可见性
/// </summary>
public class IsRunningConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is InstanceRunningState state)
        {
            bool isRunning = state == InstanceRunningState.Starting ||
                           state == InstanceRunningState.Running ||
                           state == InstanceRunningState.Stopping;

            // 如果参数为 "Inverse"，则反转结果
            if (parameter is string param && param.Equals("Inverse", StringComparison.OrdinalIgnoreCase))
            {
                return !isRunning;
            }

            return isRunning;
        }

        return false;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}

/// <summary>
/// 布尔值反转转换器
/// </summary>
public class InverseBooleanConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool b)
        {
            return !b;
        }
        return value;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool b)
        {
            return !b;
        }
        return value;
    }
}
