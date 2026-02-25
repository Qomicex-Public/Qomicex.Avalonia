using Avalonia.Controls;

namespace Qomicex.PluginSDK.Interfaces
{
    public interface IThemeProvider : IPlugin
    {
        ResourceDictionary GetResourceDictionary();   // Avalonia 主题合并
        string ThemeName { get; }                     // Dark / Light / Custom
    }
}
