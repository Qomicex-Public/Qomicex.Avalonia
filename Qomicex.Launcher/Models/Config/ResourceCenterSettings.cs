namespace Qomicex.Launcher.Models.Config
{
    /// <summary>
    /// 资源中心展示模式
    /// </summary>
    public enum ResourceDisplayMode
    {
        /// <summary>瀑布流（卡片不等高，自动换行）</summary>
        Waterfall = 0,

        /// <summary>固定网格（3列）</summary>
        CardGrid = 1,

        /// <summary>横向滚动列表</summary>
        HorizontalList = 2
    }

    /// <summary>
    /// 资源中心个性化设置
    /// </summary>
    public class ResourceCenterSettings
    {
        /// <summary>
        /// 资源列表展示模式
        /// </summary>
        public ResourceDisplayMode DisplayMode { get; set; } = ResourceDisplayMode.CardGrid;

        /// <summary>
        /// 默认搜索的资源类型（全部/整合包/模组/...）
        /// </summary>
        public string DefaultSearchCategory { get; set; } = "All";
    }
}
