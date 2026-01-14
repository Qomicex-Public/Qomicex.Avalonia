using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Qomicex.Launcher.Themes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading;

namespace Qomicex.Launcher.ViewModels
{
    public partial class SettingsPageViewModel : ViewModelBase
    {
        [ObservableProperty]
        private bool _isLightTheme = true;

        [ObservableProperty]
        private string _selectedColorTheme = "Blue";

        // 可用的主题色列表
        public ObservableCollection<ColorThemeItem> AvailableColorThemes { get; } = new();

        [ObservableProperty]
        private ComboBoxItemViewModel? _selectedLanguage;
        public List<ComboBoxItemViewModel> LanguageList { get; }

        public SettingsPageViewModel()
        {
            LanguageList =
            [
                new ComboBoxItemViewModel("English", "en"),
                new ComboBoxItemViewModel("中文(简体)", "zh-CN"),
            ];
            SelectedLanguage = GetSystemDefaultLanguageItem();

            InitializeColorThemes();

            // 订阅主题色变更事件
            ThemeManager.OnColorThemeChanged += OnColorThemeChanged;
        }

        private void InitializeColorThemes()
        {
            foreach (var themeName in ThemeManager.GetAvailableColorThemes())
            {
                AvailableColorThemes.Add(new ColorThemeItem
                {
                    Name = themeName,
                    ColorBrush = (SolidColorBrush)ThemeManager.PredefinedColorThemes[themeName].PrimaryBrush,
                    IsSelected = themeName == ThemeManager.CurrentColorTheme
                });
            }

            SelectedColorTheme = ThemeManager.CurrentColorTheme;
        }

        private void OnColorThemeChanged(string themeName)
        {
            SelectedColorTheme = themeName;

            // 更新选中状态
            foreach (var theme in AvailableColorThemes)
            {
                theme.IsSelected = theme.Name == themeName;
            }
        }

        [RelayCommand]
        private void ApplyThemeSettings()
        {
            // 应用明暗主题
            ThemeManager.SwitchBaseTheme(IsLightTheme);

            // 应用主题色
            ThemeManager.SwitchColorTheme(SelectedColorTheme);

            // 保存设置到配置文件
            SaveThemeSettings();
        }

        [RelayCommand]
        private void ResetThemeSettings()
        {
            IsLightTheme = true;
            SelectedColorTheme = "Blue";
            ThemeManager.SwitchBaseTheme(true);
            ThemeManager.SwitchColorTheme("Blue");
        }

        [RelayCommand]
        private void PreviewColorTheme(string themeName)
        {
            // 预览主题色（不保存）
            ThemeManager.SwitchColorTheme(themeName);
        }

        private void SaveThemeSettings()
        {
            // 实现保存设置到配置文件的逻辑
        }
        partial void OnIsLightThemeChanged(bool value)
        {
            ThemeManager.SwitchBaseTheme(value);
        }
        partial void OnSelectedLanguageChanged(ComboBoxItemViewModel? value)
        {
            if (value != null) // 避免初始化时触发空值
            {
                SwitchLanguage();
            }
        }

        private void SwitchLanguage()
        {
            if (SelectedLanguage == null) return;

            try
            {
                Localizer.Instance.LoadLanguage(SelectedLanguage.Tag);

                // TODO: 保存存到配置文件或用户设置中

            }
            catch (Exception ex)
            {
                Debug.WriteLine($"切换语言失败：{ex.Message}");
            }
        }
        private ComboBoxItemViewModel GetSystemDefaultLanguageItem()
        {
            // 获取系统默认语言标签
            var systemLocale = Thread.CurrentThread.CurrentUICulture.Name;
            string systemTag = systemLocale ?? "en";

            // 匹配语言列表中的项（兼容不同格式，如 zh-CN/zh-Hans）
            return LanguageList.Find(item =>
                systemTag.StartsWith(item.Tag.Split('-')[0]) ||
                item.Tag == systemTag) ?? LanguageList[0]; // 匹配不到则选英文
        }
        // 清理资源
        public void Dispose()
        {
            ThemeManager.OnColorThemeChanged -= OnColorThemeChanged;
        }
    }
    #region ComboBoxItemViewModel
    /// <summary>
    /// ComboBox 项的辅助类（绑定 Content 和 Tag）
    /// </summary>
    public class ComboBoxItemViewModel
    {
        /// <summary>
        /// 显示文本（如 中文(简体)）
        /// </summary>
        public string DisplayName { get; }

        /// <summary>
        /// 语言标签（如 zh-CN）
        /// </summary>
        public string Tag { get; }

        public ComboBoxItemViewModel(string displayName, string tag)
        {
            DisplayName = displayName;
            Tag = tag;
        }
        public override string ToString()
        {
            return DisplayName; // 返回显示文本
        }
    }
    #endregion
    #region ColorThemeItem
    public partial class ColorThemeItem : ObservableObject
    {
        [ObservableProperty]
        private string _name = string.Empty;

        [ObservableProperty]
        private SolidColorBrush _colorBrush = new();

        [ObservableProperty]
        private bool _isSelected;
        partial void OnIsSelectedChanged(bool value)
        {
            if (value)
            {
                // 当被选中时切换主题
                ThemeManager.SwitchColorTheme(Name);
            }
        }
    }
    #endregion
}
