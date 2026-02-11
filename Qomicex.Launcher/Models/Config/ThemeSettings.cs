namespace Qomicex.Launcher.Models.Config
{
    /// <summary>
    /// 主题模式
    /// </summary>
    public enum ThemeMode
    {
        /// <summary>
        /// 跟随系统
        /// </summary>
        System,
        
        /// <summary>
        /// 浅色模式
        /// </summary>
        Light,
        
        /// <summary>
        /// 深色模式
        /// </summary>
        Dark
    }

    /// <summary>
    /// 主题设置
    /// </summary>
    public class ThemeSettings
    {
        /// <summary>
        /// 主题模式（跟随系统/浅色/深色）
        /// </summary>
        public ThemeMode Mode { get; set; } = ThemeMode.System;

        /// <summary>
        /// 基础主题色（十六进制，如 #2ECC71）
        /// </summary>
        public string AccentColor { get; set; } = "#2ECC71";

        /// <summary>
        /// 预设主题名称（用于识别预设主题）
        /// </summary>
        public string PresetTheme { get; set; } = "Emerald";
    }
}
