using Avalonia.Media;
using System;

namespace Qomicex.Launcher.Models.Config
{
    /// <summary>
    /// 主题颜色集合
    /// </summary>
    public class ThemeColors
    {
        // 强调色系
        public Color Accent { get; set; }
        public Color AccentLight { get; set; }
        public Color AccentDark { get; set; }
        public Color AccentBackground { get; set; }

        // 背景层级
        public Color BgPrimary { get; set; }
        public Color BgSecondary { get; set; }
        public Color BgCard { get; set; }
        public Color BgCardHover { get; set; }

        // 边框
        public Color BorderDefault { get; set; }

        // 文本颜色
        public Color TextPrimary { get; set; }
        public Color TextSecondary { get; set; }
        public Color TextMuted { get; set; }
        public Color TextOnAccent { get; set; }

        /// <summary>
        /// 从基础色生成完整主题色
        /// </summary>
        public static ThemeColors GenerateFromBaseColor(Color baseColor, bool isDark)
        {
            var colors = new ThemeColors
            {
                Accent = baseColor,
                AccentLight = Lighten(baseColor, 0.15),
                AccentDark = Darken(baseColor, 0.15),
                AccentBackground = WithOpacity(baseColor, 0.15),
                TextOnAccent = GetContrastColor(baseColor)
            };

            if (isDark)
            {
                // 深色模式背景
                colors.BgPrimary = Color.Parse("#0D0D0F");
                colors.BgSecondary = Color.Parse("#161618");
                colors.BgCard = Color.Parse("#1A1A1C");
                colors.BgCardHover = Color.Parse("#252527");
                colors.BorderDefault = Color.Parse("#2D2D2F");
                colors.TextPrimary = Color.Parse("#FFFFFF");
                colors.TextSecondary = Color.Parse("#888888");
                colors.TextMuted = Color.Parse("#444444");
            }
            else
            {
                // 浅色模式背景
                colors.BgPrimary = Color.Parse("#F5F5F5");
                colors.BgSecondary = Color.Parse("#FFFFFF");
                colors.BgCard = Color.Parse("#FAFAFA");
                colors.BgCardHover = Color.Parse("#F0F0F0");
                colors.BorderDefault = Color.Parse("#E0E0E0");
                colors.TextPrimary = Color.Parse("#1A1A1A");
                colors.TextSecondary = Color.Parse("#666666");
                colors.TextMuted = Color.Parse("#999999");
            }

            return colors;
        }

        /// <summary>
        /// 变亮颜色
        /// </summary>
        private static Color Lighten(Color color, double amount)
        {
            return Color.FromRgb(
                (byte)Math.Min(255, color.R + (255 - color.R) * amount),
                (byte)Math.Min(255, color.G + (255 - color.G) * amount),
                (byte)Math.Min(255, color.B + (255 - color.B) * amount)
            );
        }

        /// <summary>
        /// 变暗颜色
        /// </summary>
        private static Color Darken(Color color, double amount)
        {
            return Color.FromRgb(
                (byte)(color.R * (1 - amount)),
                (byte)(color.G * (1 - amount)),
                (byte)(color.B * (1 - amount))
            );
        }

        /// <summary>
        /// 设置透明度
        /// </summary>
        private static Color WithOpacity(Color color, double opacity)
        {
            return Color.FromArgb(
                (byte)(255 * opacity),
                color.R,
                color.G,
                color.B
            );
        }

        /// <summary>
        /// 获取对比色（黑或白）
        /// </summary>
        private static Color GetContrastColor(Color color)
        {
            // 计算亮度
            double luminance = (0.299 * color.R + 0.587 * color.G + 0.114 * color.B) / 255;
            return luminance > 0.5 ? Color.Parse("#000000") : Color.Parse("#FFFFFF");
        }
    }
}
