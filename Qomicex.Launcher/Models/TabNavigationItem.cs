using CommunityToolkit.Mvvm.ComponentModel;
using System;

namespace Qomicex.Launcher.Models
{
    /// <summary>
    /// 导航标签项模型，支持插件扩展
    /// </summary>
    public partial class TabNavigationItem : ObservableObject
    {
        [ObservableProperty]
        private string _id = string.Empty;

        [ObservableProperty]
        private string _icon = string.Empty;

        [ObservableProperty]
        private string _tooltip = string.Empty;

        [ObservableProperty]
        private bool _isSelected;

        [ObservableProperty]
        private TabDockPosition _dockPosition = TabDockPosition.Top;

        [ObservableProperty]
        private int _order;

        /// <summary>
        /// 视图类型（用于动态创建视图）
        /// </summary>
        public Type? ViewType { get; set; }

        /// <summary>
        /// 视图模型类型（用于依赖注入）
        /// </summary>
        public Type? ViewModelType { get; set; }
    }

    /// <summary>
    /// Tab 停靠位置
    /// </summary>
    public enum TabDockPosition
    {
        Top,
        Bottom
    }
}
