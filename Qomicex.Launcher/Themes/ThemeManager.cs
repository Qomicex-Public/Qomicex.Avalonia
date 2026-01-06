using Avalonia.Styling;
using SukiUI;

namespace Qomicex.Launcher.Themes
{
    /// <summary>
    /// 主题管理器
    /// </summary>
    public static class ThemeManager
    {
        public static void SwitchBaseTheme(bool isLight) 
        {
            SukiTheme.GetInstance().ChangeBaseTheme(isLight ? ThemeVariant.Light : ThemeVariant.Dark);
        }
    }
}
