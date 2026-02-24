using Avalonia.Data.Converters;
using System;
using System.Globalization;

namespace Qomicex.Launcher.Views.Dialogs
{
    /// <summary>
    /// 判断步骤连接线是否可见。
    /// value        = TotalSteps (int)
    /// parameter    = 当前步骤序号字符串，例如 "1"、"2"
    /// 当 int.Parse(parameter) &lt; TotalSteps 时返回 true（显示连接线）。
    /// 最后一步不显示连接线。
    /// </summary>
    public class StepConnectorVisibilityConverter : IValueConverter
    {
        public static readonly StepConnectorVisibilityConverter Instance = new();

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is int totalSteps && parameter is string stepStr
                && int.TryParse(stepStr, out int stepIndex))
            {
                return stepIndex < totalSteps;
            }
            return false;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}
