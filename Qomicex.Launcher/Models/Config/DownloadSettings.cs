namespace Qomicex.Launcher.Models.Config
{
    /// <summary>
    /// 下载设置
    /// </summary>
    public class DownloadSettings
    {
        /// <summary>
        /// 下载源
        /// </summary>
        public string Source { get; set; } = "Mojang";

        /// <summary>
        /// 并发下载线程数
        /// </summary>
        public int MaxThreads { get; set; } = 64;
    }
}
