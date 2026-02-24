using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;
using System.Globalization;
using System.IO;

namespace Qomicex.Launcher.Converters
{
    public class IconPathConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string iconPath && !string.IsNullOrEmpty(iconPath))
            {
                try
                {
                    if (iconPath.StartsWith("avares://"))
                    {
                        return new Bitmap(AssetLoader.Open(new Uri(iconPath)));
                    }
                    else if (iconPath.StartsWith("/"))
                    {
                        return new Bitmap(AssetLoader.Open(new Uri("avares://Qomicex.Launcher" + iconPath)));
                    }
                    else if (File.Exists(iconPath))
                    {
                        return new Bitmap(iconPath);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"IconPathConverter error: {ex.Message}");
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
