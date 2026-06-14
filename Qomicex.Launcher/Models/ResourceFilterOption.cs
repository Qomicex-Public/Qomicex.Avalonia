using CommunityToolkit.Mvvm.ComponentModel;
using Qomicex.Launcher.Models;
using Qomicex.Launcher.Services;

namespace Qomicex.Launcher.Models
{
    /// <summary>
    /// 来源选项（下拉框绑定）
    /// </summary>
    public partial class SourceOption : ObservableObject
    {
        public string Key { get; }
        public ResourceSourceType Type { get; }
        public string DisplayName => LanguageManager.Instance[Key];

        public SourceOption(string key, ResourceSourceType type)
        {
            Key = key;
            Type = type;
        }
    }

    /// <summary>
    /// 排序选项（下拉框绑定）
    /// </summary>
    public partial class SortOption : ObservableObject
    {
        public string Key { get; }
        public ResourceSortType Type { get; }
        public string DisplayName => LanguageManager.Instance[Key];

        public SortOption(string key, ResourceSortType type)
        {
            Key = key;
            Type = type;
        }
    }

    /// <summary>
    /// 分类筛选选项（下拉框绑定，Core Category 枚举值 → 多语言显示名）
    /// </summary>
    public partial class CategoryFilterOption : ObservableObject
    {
        /// <summary>Core Category 枚举的 int 值（CurseForge Category ID）</summary>
        public int Id { get; }

        /// <summary>本地化键</summary>
        public string Key { get; }

        /// <summary>当前语言下的显示名</summary>
        public string DisplayName => LanguageManager.Instance[Key];

        public CategoryFilterOption(int id, string key)
        {
            Id = id;
            Key = key;
        }
    }
}
