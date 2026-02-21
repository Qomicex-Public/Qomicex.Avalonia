using CommunityToolkit.Mvvm.ComponentModel;
using FluentIcons.Common;
using Qomicex.Launcher.Services;

namespace Qomicex.Launcher.Models
{
    /// <summary>
    /// 设置页面的左侧分类项模型
    /// </summary>
    public class SettingCategory : ObservableObject
    {
        private string _key;
        public Symbol Icon { get; set; }        // FluentIcon 图标枚举
        public string Tag { get; set; }         // 唯一标识，用于切换逻辑

        // 显示名称通过 LanguageManager 动态获取
        public string Name => LanguageManager.Instance[_key];

        public SettingCategory(string key, Symbol icon, string tag)
        {
            _key = key;
            Icon = icon;
            Tag = tag;

            LanguageManager.Instance.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == "Item[]")
                {
                    OnPropertyChanged(nameof(Name));
                }
            };
        }
    }
}
