using static Qomicex.Core.DataModules;

namespace Qomicex.Launcher.Models.Config
{
    /// <summary>
    /// 游戏默认设置
    /// </summary>
    public class GameDefaults
    {
        /// <summary>
        /// Java 路径
        /// </summary>
        public string JavaPath { get; set; } = "";

        /// <summary>
        /// 游戏内存（MB）
        /// </summary>
        public int Memory { get; set; } = 4096;

        /// <summary>
        /// 窗口宽度
        /// </summary>
        public int WindowWidth { get; set; } = 854;

        /// <summary>
        /// 窗口高度
        /// </summary>
        public int WindowHeight { get; set; } = 480;

        /// <summary>
        /// 是否全屏
        /// </summary>
        public bool FullScreen { get; set; } = false;

        /// <summary>
        /// 是否启用版本隔离
        /// </summary>
        public bool VersionIsolation { get; set; } = true;

        /// <summary>
        /// 默认账号
        /// </summary>
        public DataDetails.Account Account { get; set; } = new DataDetails.Account();
    }
}
