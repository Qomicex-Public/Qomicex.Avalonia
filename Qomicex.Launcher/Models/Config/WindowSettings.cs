namespace Qomicex.Launcher.Models.Config
{
    /// <summary>
    /// 窗口设置
    /// </summary>
    public class WindowSettings
    {
        /// <summary>
        /// 窗口宽度
        /// </summary>
        public int Width { get; set; } = 1280;

        /// <summary>
        /// 窗口高度
        /// </summary>
        public int Height { get; set; } = 800;

        /// <summary>
        /// 窗口是否最大化
        /// </summary>
        public bool IsMaximized { get; set; } = false;
    }
}
