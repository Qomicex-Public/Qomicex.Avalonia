using System.Collections.Generic;

namespace Qomicex.Launcher.Models.Config
{
    /// <summary>
    /// 启动器配置根对象
    /// </summary>
    public class LauncherConfig
    {
        /// <summary>
        /// 配置版本号，用于迁移处理
        /// </summary>
        public string ConfigVersion { get; set; } = "1.0";

        /// <summary>
        /// 主题设置
        /// </summary>
        public ThemeSettings Theme { get; set; } = new();

        /// <summary>
        /// 当前语言代码
        /// </summary>
        public string Language { get; set; } = "zh-CN";

        /// <summary>
        /// 窗口设置
        /// </summary>
        public WindowSettings Window { get; set; } = new();

        /// <summary>
        /// 游戏默认设置
        /// </summary>
        public GameDefaults GameDefaults { get; set; } = new();

        /// <summary>
        /// 下载设置
        /// </summary>
        public DownloadSettings Download { get; set; } = new();

        /// <summary>
        /// 游戏目录列表
        /// </summary>
        public List<GameDirectory> GameDirectories { get; set; } = new();

        /// <summary>
        /// 当前选中的游戏目录索引
        /// </summary>
        public int SelectedDirectoryIndex { get; set; } = 0;

        /// <summary>
        /// 首页固定的实例ID（格式：GameDir::InstanceId）
        /// </summary>
        public string? PinnedInstanceId { get; set; }

        /// <summary>
        /// 实例列表
        /// </summary>
        public List<InstanceModel> Instances { get; set; } = new();

        /// <summary>
        /// 资源中心个性化设置
        /// </summary>
        public ResourceCenterSettings ResourceCenter { get; set; } = new();
    }

    /// <summary>
    /// 游戏目录配置
    /// </summary>
    public class GameDirectory
    {
        /// <summary>
        /// 目录显示名称
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 目录完整路径
        /// </summary>
        public string Path { get; set; } = string.Empty;

        /// <summary>
        /// 是否启用
        /// </summary>
        public bool IsEnabled { get; set; } = true;

        /// <summary>
        /// 是否为默认目录
        /// </summary>
        public bool IsDefault { get; set; } = false;

        /// <summary>
        /// 排序顺序
        /// </summary>
        public int Order { get; set; } = 0;

        /// <summary>
        /// 最后扫描时间
        /// </summary>
        public System.DateTime LastScanTime { get; set; } = System.DateTime.MinValue;
    }
}
