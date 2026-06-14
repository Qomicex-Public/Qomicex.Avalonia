using System;

namespace Qomicex.Launcher.Services
{
    /// <summary>
    /// 导航服务接口
    /// </summary>
    public interface INavigationService
    {
        void NavigateTo(string pageTag);
        void NavigateToInstances();
    }

    /// <summary>
    /// 简单的导航服务实现
    /// </summary>
    public class NavigationService : INavigationService
    {
        private static NavigationService? _instance;
        public static NavigationService Instance => _instance ??= new NavigationService();

        public event Action<string>? NavigationRequested;

        /// <summary>导航前设置，供目标页面获取参数</summary>
        public string? PendingSearchKeyword { get; set; }

        public void NavigateTo(string pageTag)
        {
            NavigationRequested?.Invoke(pageTag);
        }

        public void NavigateToInstances()
        {
            NavigationRequested?.Invoke("Instances");
        }

        public void NavigateToSearchResult(string keyword)
        {
            PendingSearchKeyword = keyword;
            NavigationRequested?.Invoke("SearchResult");
        }
    }
}
