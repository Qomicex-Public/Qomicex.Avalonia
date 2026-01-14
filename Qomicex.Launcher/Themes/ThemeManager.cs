using Avalonia.Media;
using Avalonia.Styling;
using SukiUI;
using SukiUI.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Qomicex.Launcher.Themes
{
    /// <summary>
    /// 主题管理器
    /// </summary>
    public static class ThemeManager
    {
        // 预定义的主题色
        public static readonly Dictionary<string, SukiColorTheme> PredefinedColorThemes = new()
        {
            ["Blue"] = new SukiColorTheme("Blue", Color.Parse("#2196F3"), Color.Parse("#1976D2")),
            ["Green"] = new SukiColorTheme("Green", Color.Parse("#4CAF50"), Color.Parse("#388E3C")),
            ["Orange"] = new SukiColorTheme("Orange", Color.Parse("#FF9800"), Color.Parse("#F57C00")),
            ["Red"] = new SukiColorTheme("Red", Color.Parse("#F44336"), Color.Parse("#D32F2F")),
            ["Purple"] = new SukiColorTheme("Purple", Color.Parse("#9C27B0"), Color.Parse("#7B1FA2")),
            ["Cyan"] = new SukiColorTheme("Cyan", Color.Parse("#00BCD4"), Color.Parse("#0097A7"))
        };

        // 当前主题色名称
        public static string CurrentColorTheme { get; private set; } = "Blue";

        // 主题色变更事件
        public static event Action<string> OnColorThemeChanged;

        /// <summary>
        /// 切换明暗主题
        /// </summary>
        public static void SwitchBaseTheme(bool isLight) 
        {
            SukiTheme.GetInstance().ChangeBaseTheme(isLight ? ThemeVariant.Light : ThemeVariant.Dark);
        }

        /// <summary>
        /// 切换到指定的主题色
        /// </summary>
        public static void SwitchColorTheme(string colorThemeName)
        {
            if (PredefinedColorThemes.TryGetValue(colorThemeName, out var theme))
            {
                SukiTheme.GetInstance().ChangeColorTheme(theme);
                CurrentColorTheme = colorThemeName;
                OnColorThemeChanged?.Invoke(colorThemeName);
            }
        }

        /// <summary>
        /// 切换到下一个主题色（循环切换）
        /// </summary>
        public static void SwitchToNextColorTheme()
        {
            var themes = PredefinedColorThemes.Keys.ToList();
            var currentIndex = themes.IndexOf(CurrentColorTheme);
            var nextIndex = (currentIndex + 1) % themes.Count;
            SwitchColorTheme(themes[nextIndex]);
        }
        /// <summary>
        /// 注册自定义主题色
        /// </summary>
        public static void RegisterCustomColorTheme(string name, Color primaryColor, Color darkColor)
        {
            var customTheme = new SukiColorTheme(name, primaryColor, darkColor);
            PredefinedColorThemes[name] = customTheme;
            SukiTheme.GetInstance().AddColorTheme(customTheme);
        }

        /// <summary>
        /// 获取所有可用的主题色名称
        /// </summary>
        public static IEnumerable<string> GetAvailableColorThemes()
        {
            return PredefinedColorThemes.Keys;
        }

        /// <summary>
        /// 获取当前主题色的画刷,自适应明暗模式
        /// </summary>
        public static SolidColorBrush GetCurrentThemeBrush()
        {
            return SukiTheme.GetInstance().ActiveBaseTheme == ThemeVariant.Light
                   ? (SolidColorBrush)PredefinedColorThemes[CurrentColorTheme].PrimaryBrush
                   : (SolidColorBrush)PredefinedColorThemes[CurrentColorTheme].PrimaryDarkBrush;
        }

        /// <summary>
        /// 初始化主题管理器
        /// </summary>
        public static void Initialize()
        {
            // 注册所有预定义主题色到 SukiUI
            foreach (var theme in PredefinedColorThemes.Values)
            {
                SukiTheme.GetInstance().AddColorTheme(theme);
            }

            // 订阅 SukiUI 的主题色变更事件
            SukiTheme.GetInstance().OnColorThemeChanged += theme =>
            {
                Debug.WriteLine($"主题色已切换: {theme.DisplayName}");
            };
        }
    }
}
