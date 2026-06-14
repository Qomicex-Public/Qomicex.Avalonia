using CommunityToolkit.Mvvm.ComponentModel;

namespace Qomicex.Launcher.Models
{
    /// <summary>
    /// 资源类型枚举
    /// </summary>
    public enum ResourceType
    {
        Mod = 0,       // 模组（默认）
        Modpack = 1,   // 整合包
        Shader = 2,    // 光影
        Material = 3,  // 材质
        Map = 4        // 地图
    }

    /// <summary>资源来源</summary>
    public enum ResourceSourceType
    {
        CurseForge,
        Modrinth,
        FTB
    }

    /// <summary>排序方式</summary>
    public enum ResourceSortType
    {
        Downloads,
        LastUpdated,
        Name,
        Newest
    }

    /// <summary>
    /// 资源展示数据模型，用于资源中心的列表绑定
    /// </summary>
    public partial class ResourceItem : ObservableObject
    {
        [ObservableProperty]
        private string _id = string.Empty;

        [ObservableProperty]
        private string _name = string.Empty;

        [ObservableProperty]
        private string _description = string.Empty;

        [ObservableProperty]
        private string _author = string.Empty;

        /// <summary>图标/封面图 URL 或本地路径</summary>
        [ObservableProperty]
        private string _iconUrl = string.Empty;

        /// <summary>截图/预览图 URL</summary>
        [ObservableProperty]
        private string _screenshotUrl = string.Empty;

        [ObservableProperty]
        private ResourceType _resourceType;

        /// <summary>资源来源</summary>
        [ObservableProperty]
        private ResourceSourceType _source = ResourceSourceType.CurseForge;

        /// <summary>Core 分类 ID</summary>
        [ObservableProperty]
        private int _categoryId;

        /// <summary>下载次数</summary>
        [ObservableProperty]
        private long _downloadCount;

        /// <summary>文件大小（字节）</summary>
        [ObservableProperty]
        private long _fileSize;

        /// <summary>最新版本号</summary>
        [ObservableProperty]
        private string _version = string.Empty;

        /// <summary>游戏版本（如 1.20.1）</summary>
        [ObservableProperty]
        private string _gameVersion = string.Empty;

        /// <summary>是否已安装到本地</summary>
        [ObservableProperty]
        private bool _isInstalled;

        /// <summary>下载进度 0~100</summary>
        [ObservableProperty]
        private double _downloadProgress;

        /// <summary>下载状态</summary>
        [ObservableProperty]
        private DownloadState _downloadState = DownloadState.Idle;

        /// <summary>资源类型中文显示名</summary>
        public string ResourceTypeDisplay => ResourceType switch
        {
            ResourceType.Mod => "模组",
            ResourceType.Modpack => "整合包",
            ResourceType.Shader => "光影",
            ResourceType.Material => "材质",
            ResourceType.Map => "地图",
            _ => "未知"
        };
    }

    public enum DownloadState
    {
        Idle,         // 未下载
        Downloading,  // 下载中
        Paused,       // 暂停
        Completed,    // 完成
        Failed        // 失败
    }
}
