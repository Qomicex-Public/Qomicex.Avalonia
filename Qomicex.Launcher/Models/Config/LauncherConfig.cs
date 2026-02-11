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
    }
}
