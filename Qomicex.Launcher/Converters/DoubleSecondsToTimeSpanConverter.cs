using Avalonia.Data;
using Avalonia.Data.Converters;
using System;
using System.Globalization;

namespace Qomicex.Launcher.Converters
{
    public class DoubleSecondsToTimeSpanConverter : IValueConverter
    {
        public static readonly DoubleSecondsToTimeSpanConverter Instance = new();

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is double seconds && seconds >= 0)
            {
                string lessThanOne = Localizer.Instance.GetString("unit.lessThanOneMinute");
                string minuteSingular = Localizer.Instance.GetString("unit.minute");
                string minutePlural = Localizer.Instance.GetString("unit.minutes");
                string hourSingular = Localizer.Instance.GetString("unit.hour");
                string hourPlural = Localizer.Instance.GetString("unit.hours");

                if (seconds < 60)
                {
                    return lessThanOne;
                }
                else if (seconds < 3600)
                {
                    int minutes = (int)(seconds / 60);
                    string unit = (minutes > 1) ? minutePlural : minuteSingular;
                    return $"{minutes} {unit}";
                }
                else
                {
                    double hours = Math.Round(seconds / 3600, 1); // 保留1位小数
                    string hourStr = (hours % 1 == 0) ? ((int)hours).ToString() : hours.ToString("0.#");
                    string unit = (hours > 1) ? hourPlural : hourSingular;
                    return $"{hourStr} {unit}";
                }
            }
            return Localizer.Instance.GetString("unit.zeroPlaytime"); // 默认值
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
