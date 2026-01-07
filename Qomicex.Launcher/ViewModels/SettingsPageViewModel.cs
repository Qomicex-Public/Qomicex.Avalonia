using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Qomicex.Launcher.Properties;
using Qomicex.Launcher.Themes;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Threading;

namespace Qomicex.Launcher.ViewModels
{
    public partial class SettingsPageViewModel : ViewModelBase
    {
        [ObservableProperty]
        private bool _isLightTheme = true;

        [ObservableProperty]
        private ComboBoxItemViewModel? _selectedLanguage;
        public List<ComboBoxItemViewModel> LanguageList { get; }

        public SettingsPageViewModel()
        {
            LanguageList = new List<ComboBoxItemViewModel>()
            {
                new ComboBoxItemViewModel("English", "en-US"),
                new ComboBoxItemViewModel("中文(简体)", "zh-CN"),
            };
            SelectedLanguage = GetSystemDefaultLanguageItem();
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
                var targetCulture = new CultureInfo(SelectedLanguage.Tag);
                Thread.CurrentThread.CurrentUICulture = targetCulture;
                Thread.CurrentThread.CurrentCulture = targetCulture;
                CultureInfo.DefaultThreadCurrentUICulture = targetCulture;
                CultureInfo.DefaultThreadCurrentCulture = targetCulture;
                Resources.Culture = targetCulture;

                // TODO: 保存存到配置文件或用户设置中

                OnPropertyChanged(string.Empty);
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
            string systemTag = systemLocale ?? "en-us";

            // 匹配语言列表中的项（兼容不同格式，如 zh-CN/zh-Hans）
            return LanguageList.Find(item =>
                systemTag.StartsWith(item.Tag.Split('-')[0]) ||
                item.Tag == systemTag) ?? LanguageList[0]; // 匹配不到则选英文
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
}
