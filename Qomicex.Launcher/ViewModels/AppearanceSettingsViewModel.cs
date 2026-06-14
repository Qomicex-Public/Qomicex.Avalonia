using Avalonia.Media;
using Avalonia.Styling;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Qomicex.Launcher.Helpers;
using Qomicex.Launcher.Models.Config;
using Qomicex.Launcher.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Qomicex.Launcher.ViewModels
{
    public partial class AppearanceSettingsViewModel : ViewModelBase
    {
        private const string LAUNCHER_CONFIG_KEY = "LauncherConfig";

        // 预设的强调色列表
        public ObservableCollection<Color> PresetColors { get; } = [
            Color.Parse("#2ECC71"), // 默认绿
            Color.Parse("#3498DB"), // 经典蓝
            Color.Parse("#9B59B6"), // 紫色
            Color.Parse("#E74C3C"), // 红色
            Color.Parse("#F1C40F"), // 黄色
            Color.Parse("#1ABC9C")  // 青色
        ];

        // 语言选项源数据
        public List<LanguageInfo> Languages => LanguageManager.Instance.AvailableLanguages;

        // 资源中心展示模式选项
        public List<DisplayModeOption> DisplayModeOptions { get; } = new()
        {
            new DisplayModeOption("Resource_DisplayMode_Waterfall", ResourceDisplayMode.Waterfall),
            new DisplayModeOption("Resource_DisplayMode_CardGrid", ResourceDisplayMode.CardGrid),
            new DisplayModeOption("Resource_DisplayMode_Horizontal", ResourceDisplayMode.HorizontalList),
        };

        [ObservableProperty]
        private LanguageInfo _selectedLanguage;

        [ObservableProperty]
        private bool _isDarkMode = true;

        [ObservableProperty]
        private DisplayModeOption _selectedDisplayMode;

        public AppearanceSettingsViewModel()
        {
            // 初始化主题状态
            if (App.Current != null)
            {
                _isDarkMode = App.Current.ActualThemeVariant == ThemeVariant.Dark;
            }

            // 初始化选中语言
            _selectedLanguage = Languages.FirstOrDefault(l => l.Code == LanguageManager.Instance.CurrentCulture)
                                ?? Languages[0];

            // 初始化展示模式
            var app = App.Current as App;
            var config = app?.Services?.GetService(typeof(IConfigurationService)) as IConfigurationService;
            if (config != null)
            {
                var launcherConfig = config.Load<LauncherConfig>(LAUNCHER_CONFIG_KEY);
                var savedMode = launcherConfig?.ResourceCenter?.DisplayMode ?? ResourceDisplayMode.CardGrid;
                _selectedDisplayMode = DisplayModeOptions.FirstOrDefault(o => o.Mode == savedMode)
                    ?? DisplayModeOptions[0];
            }
            else
            {
                _selectedDisplayMode = DisplayModeOptions[0];
            }
        }

        partial void OnSelectedLanguageChanged(LanguageInfo value)
        {
            if (value != null)
            {
                LanguageManager.Instance.CurrentCulture = value.Code;
            }
        }

        partial void OnIsDarkModeChanged(bool value)
        {
            ThemeHelper.SwitchBaseTheme(value ? ThemeVariant.Dark : ThemeVariant.Light);
        }

        partial void OnSelectedDisplayModeChanged(DisplayModeOption value)
        {
            // 持久化到配置
            if (App.Current is App app && app.Services?.GetService(typeof(IConfigurationService)) is IConfigurationService config)
            {
                var launcherConfig = config.Load<LauncherConfig>(LAUNCHER_CONFIG_KEY) ?? new LauncherConfig();
                launcherConfig.ResourceCenter.DisplayMode = value.Mode;
                config.Save(launcherConfig, LAUNCHER_CONFIG_KEY);

                // 通知资源中心刷新
                ResourceCenterDisplayModeChanged?.Invoke(value.Mode);
            }
        }

        /// <summary>展示模式变更事件，供资源中心订阅</summary>
        public static event Action<ResourceDisplayMode>? ResourceCenterDisplayModeChanged;

        // 切换强调色命令
        [RelayCommand]
        private void ChangeAccent(Color color)
        {
            // ThemeManager.ChangeAccentColor(color);
            // ConfigService.Save(); 
        }
    }

    /// <summary>
    /// 展示模式选项，用于下拉菜单绑定
    /// </summary>
    public class DisplayModeOption
    {
        public string Key { get; }
        public ResourceDisplayMode Mode { get; }
        public string DisplayName => LanguageManager.Instance[Key];

        public DisplayModeOption(string key, ResourceDisplayMode mode)
        {
            Key = key;
            Mode = mode;
        }
    }
}