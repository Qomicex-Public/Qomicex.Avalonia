using Avalonia.Media;
using Avalonia.Styling;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Qomicex.Launcher.Helpers;
using Qomicex.Launcher.Services;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Qomicex.Launcher.ViewModels
{
    public partial class AppearanceSettingsViewModel : ViewModelBase
    {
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

        [ObservableProperty]
        private LanguageInfo _selectedLanguage;

        [ObservableProperty]
        private bool _isDarkMode = true;

        public AppearanceSettingsViewModel()
        {
            // 初始化主题状态
            if (App.Current != null)
            {
                _isDarkMode = App.Current.ActualThemeVariant == ThemeVariant.Dark;
            }

            // 初始化选中语言
            // 找到当前语言对应的 LanguageInfo 对象，如果找不到就用第一个
            _selectedLanguage = Languages.FirstOrDefault(l => l.Code == LanguageManager.Instance.CurrentCulture)
                                ?? Languages[0];
        }

        partial void OnSelectedLanguageChanged(LanguageInfo value)
        {
            if (value != null)
            {
                LanguageManager.Instance.CurrentCulture = value.Code;
            }
        }

        // 监听深色模式切换
        partial void OnIsDarkModeChanged(bool value)
        {
            ThemeHelper.SwitchBaseTheme(value ? ThemeVariant.Dark : ThemeVariant.Light);
        }

        // 切换强调色命令
        [RelayCommand]
        private void ChangeAccent(Color color)
        {
            // ThemeManager.ChangeAccentColor(color);
            // ConfigService.Save(); 
        }
    }
}