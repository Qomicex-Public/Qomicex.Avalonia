using Qomicex.Launcher.Models.Config;

namespace Qomicex.Launcher.ViewModels.Pages
{
    /// <summary>
    /// 资源列表 ViewModel 的公共接口，用于统一刷新展示模式和搜索状态同步
    /// </summary>
    public interface IResourceListViewModel
    {
        void RefreshDisplayMode();

        /// <summary>父级搜索激活时隐藏子页面自带搜索框</summary>
        bool IsParentSearchActive { get; set; }
    }
}
