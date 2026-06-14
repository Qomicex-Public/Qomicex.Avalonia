using Avalonia.Data.Converters;
using FluentIcons.Common;
using Qomicex.Launcher.Models;
using System;
using System.Globalization;

namespace Qomicex.Launcher.Converters
{
    /// <summary>
    /// ResourceType → FluentIcons Symbol
    /// </summary>
    public class ResourceTypeToSymbolConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is ResourceType type)
            {
                return type switch
                {
                    ResourceType.Mod => Symbol.PuzzlePiece,
                    ResourceType.Modpack => Symbol.Box,
                    ResourceType.Shader => Symbol.Eye,
                    ResourceType.Material => Symbol.Image,
                    ResourceType.Map => Symbol.Map,
                    _ => Symbol.Box
                };
            }
            return Symbol.Box;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => ResourceType.Mod;
    }
}
