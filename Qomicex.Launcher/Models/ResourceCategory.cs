using CommunityToolkit.Mvvm.ComponentModel;
using Qomicex.Launcher.Services;

namespace Qomicex.Launcher.Models
{
    /// <summary>
    /// 资源中心顶部菜单分类项
    /// </summary>
    public partial class ResourceCategory : ObservableObject
    {
        private readonly string _key;

        /// <summary>本地化键</summary>
        public string Key => _key;

        /// <summary>唯一标识 Tag</summary>
        public string Tag { get; set; }

        /// <summary>对应的资源类型</summary>
        public ResourceType ResourceType { get; set; }

        /// <summary>分类显示名称（从 LanguageManager 获取）</summary>
        public string DisplayName => LanguageManager.Instance[_key];

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }

        public ResourceCategory(string key, string tag, ResourceType resourceType)
        {
            _key = key;
            Tag = tag;
            ResourceType = resourceType;

            // 语言切换时刷新显示名称
            LanguageManager.Instance.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == "Item[]")
                {
                    OnPropertyChanged(nameof(DisplayName));
                }
            };
        }
    }
}
