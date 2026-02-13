using Avalonia;
using Avalonia.Styling;
using System.Diagnostics;

namespace Qomicex.Launcher.Helpers
{
    public static class ThemeHelper
    {
        // 修改深浅色模式
        public static void SwitchBaseTheme(ThemeVariant variant)
        {
            Application.Current!.RequestedThemeVariant = variant;
            Debug.WriteLine($"Switched to {variant} theme.");
        }
    }
}
