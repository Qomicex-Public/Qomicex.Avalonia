using Avalonia;
using Avalonia.Data.Converters;
using Qomicex.Launcher.Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Qomicex.Launcher.Converters
{
    public class InstancePlayTimeConverter : IMultiValueConverter
    {
        public object? Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
        {
            if (values == null || values.Count < 1 || values[0] == null || values[0] == AvaloniaProperty.UnsetValue)
            {
                return "Loading...";
            }

            try
            {
                double seconds = System.Convert.ToDouble(values[0]);
                var lang = LanguageManager.Instance;

                // 1. 从未游玩
                if (seconds <= 0) return lang["Unit_NeverPlayed"];

                // 2. 分钟处理
                if (seconds < 3600)
                {
                    int minutes = (int)Math.Max(1, seconds / 60);
                    // 逻辑：如果是 1 则取单数 Key，否则取复数 Key
                    string key = (minutes == 1) ? "Unit_Minute" : "Unit_Minutes";
                    return $"{minutes} {lang[key]}";
                }
                // 3. 小时处理
                else
                {
                    double hours = Math.Round(seconds / 3600, 1);
                    // 格式化：1.0 -> 1, 1.5 -> 1.5
                    string hrStr = hours % 1 == 0 ? ((int)hours).ToString() : hours.ToString("0.#");

                    // 只有恰好为 1 时用单数（1 hour），其他情况（0.5, 2, 1.5）在英语中通常用复数
                    string key = (hours == 1.0) ? "Unit_Hour" : "Unit_Hours";
                    return $"{hrStr} {lang[key]}";
                }
            }
            catch
            {
                return "#Error#";
            }
        }
    }
}