using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;
using Qomicex.Launcher.Models.Config;
using Qomicex.Launcher.Services;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Qomicex.Launcher.Theming
{
    /// <summary>
    /// Semi.Avalonia 主题覆盖管理器
    /// 不修改 Semi.Avalonia 源码，通过运行时资源覆盖实现主题定制
    /// </summary>
    public static class SemiThemeOverride
    {
        private static readonly Dictionary<string, Color> _originalColors = new();
        private static bool _isInitialized = false;

        /// <summary>
        /// 初始化主题覆盖系统
        /// </summary>
        public static void Initialize()
        {
            if (_isInitialized) return;

            var app = Application.Current;
            if (app == null) return;

            // 保存原始颜色（用于恢复）
            SaveOriginalColors(app);

            // 应用当前配置的主题色
            var config = ConfigService.Instance.Config;
            if (Color.TryParse(config.Theme.AccentColor, out var color))
            {
                ApplyAccentColor(color);
            }

            _isInitialized = true;
            Debug.WriteLine("SemiThemeOverride initialized");
        }

        /// <summary>
        /// 保存原始颜色值
        /// </summary>
        private static void SaveOriginalColors(Application app)
        {
            var keys = GetSemiColorKeys();
            foreach (var key in keys)
            {
                if (app.Resources.TryGetResource(key, ThemeVariant.Default, out var value) && value is SolidColorBrush brush)
                {
                    _originalColors[key] = brush.Color;
                }
            }
        }

        /// <summary>
        /// 应用强调色（覆盖 Semi.Avalonia 的所有 Primary 颜色）
        /// </summary>
        public static void ApplyAccentColor(Color baseColor)
        {
            var app = Application.Current;
            if (app?.Resources == null) return;

            // 生成 Semi.Avalonia 风格的颜色阶（基于 HSL）
            var colorScale = GenerateSemiColorScale(baseColor);

            // 获取当前主题字典
            var currentTheme = app.ActualThemeVariant;
            IResourceDictionary? themeDict = null;

            if (app.Resources.ThemeDictionaries.TryGetValue(currentTheme, out var dict) && dict is IResourceDictionary rd)
            {
                themeDict = rd;
            }

            // 在主题字典中覆盖颜色（优先级最高）
            if (themeDict != null)
            {
                OverrideColorInDictionary(themeDict, "SemiColorPrimary", colorScale[5]);
                OverrideColorInDictionary(themeDict, "SemiColorPrimaryPointerover", colorScale[6]);
                OverrideColorInDictionary(themeDict, "SemiColorPrimaryActive", colorScale[7]);
                OverrideColorInDictionary(themeDict, "SemiColorPrimaryDisabled", colorScale[2]);
                OverrideColorInDictionary(themeDict, "SemiColorPrimaryLight", colorScale[0]);
                OverrideColorInDictionary(themeDict, "SemiColorPrimaryLightPointerover", colorScale[1]);
                OverrideColorInDictionary(themeDict, "SemiColorPrimaryLightActive", colorScale[2]);

                // 同时覆盖 Information 系列（通常与 Primary 相同）
                OverrideColorInDictionary(themeDict, "SemiColorInformation", colorScale[5]);
                OverrideColorInDictionary(themeDict, "SemiColorInformationPointerover", colorScale[6]);
                OverrideColorInDictionary(themeDict, "SemiColorInformationActive", colorScale[7]);

                // 覆盖其他相关颜色
                OverrideColorInDictionary(themeDict, "SemiColorLink", colorScale[5]);
                OverrideColorInDictionary(themeDict, "SemiColorLinkPointerover", colorScale[6]);
                OverrideColorInDictionary(themeDict, "SemiColorFocusBorder", colorScale[5]);
            }

            // 同时更新 Application.Resources（作为后备）
            OverrideColorInDictionary(app.Resources, "SemiColorPrimary", colorScale[5]);
            OverrideColorInDictionary(app.Resources, "SemiColorPrimaryPointerover", colorScale[6]);
            OverrideColorInDictionary(app.Resources, "SemiColorPrimaryActive", colorScale[7]);

            Debug.WriteLine($"Applied accent color: {baseColor}");
        }

        /// <summary>
        /// 在字典中覆盖颜色资源
        /// </summary>
        private static void OverrideColorInDictionary(IResourceDictionary dict, string key, Color color)
        {
            if (dict.ContainsKey(key))
            {
                dict[key] = new SolidColorBrush(color);
            }
            else
            {
                dict.Add(key, new SolidColorBrush(color));
            }
        }

        /// <summary>
        /// 生成 Semi.Avalonia 风格的颜色阶（0-9级）
        /// </summary>
        private static List<Color> GenerateSemiColorScale(Color baseColor)
        {
            var colors = new List<Color>();
            var hsl = RgbToHsl(baseColor);

            // Semi.Avalonia 的颜色阶逻辑：
            // 0-2级：很浅的背景色（高亮度）
            // 3-4级：浅色
            // 5级：基础色（Primary）
            // 6级：Hover色（略深）
            // 7级：Active色（更深）
            // 8-9级：深色

            for (int i = 0; i < 10; i++)
            {
                double lightness;
                if (i <= 4)
                {
                    // 0-4级：从很浅到基础色
                    lightness = hsl.L + (1.0 - hsl.L) * (0.95 - i * 0.15);
                }
                else if (i == 5)
                {
                    // 5级：基础色
                    lightness = hsl.L;
                }
                else
                {
                    // 6-9级：从基础色到深色
                    lightness = hsl.L * (1.0 - (i - 5) * 0.18);
                }

                lightness = Math.Max(0.05, Math.Min(0.95, lightness));
                colors.Add(HslToRgb(hsl.H, hsl.S, lightness));
            }

            return colors;
        }

        /// <summary>
        /// 恢复原始颜色
        /// </summary>
        public static void RestoreOriginalColors()
        {
            var app = Application.Current;
            if (app?.Resources == null) return;

            foreach (var kvp in _originalColors)
            {
                if (app.Resources.ContainsKey(kvp.Key))
                {
                    app.Resources[kvp.Key] = new SolidColorBrush(kvp.Value);
                }
            }
        }

        /// <summary>
        /// 获取所有需要覆盖的 Semi 颜色键
        /// </summary>
        private static IEnumerable<string> GetSemiColorKeys()
        {
            return new[]
            {
                "SemiColorPrimary",
                "SemiColorPrimaryPointerover",
                "SemiColorPrimaryActive",
                "SemiColorPrimaryDisabled",
                "SemiColorPrimaryLight",
                "SemiColorPrimaryLightPointerover",
                "SemiColorPrimaryLightActive",
                "SemiColorInformation",
                "SemiColorInformationPointerover",
                "SemiColorInformationActive",
                "SemiColorLink",
                "SemiColorLinkPointerover",
                "SemiColorFocusBorder"
            };
        }

        /// <summary>
        /// RGB 转 HSL
        /// </summary>
        private static (double H, double S, double L) RgbToHsl(Color color)
        {
            double r = color.R / 255.0;
            double g = color.G / 255.0;
            double b = color.B / 255.0;

            double max = Math.Max(r, Math.Max(g, b));
            double min = Math.Min(r, Math.Min(g, b));
            double h = 0, s = 0, l = (max + min) / 2.0;

            if (max != min)
            {
                double d = max - min;
                s = l > 0.5 ? d / (2.0 - max - min) : d / (max + min);

                if (max == r)
                    h = (g - b) / d + (g < b ? 6.0 : 0.0);
                else if (max == g)
                    h = (b - r) / d + 2.0;
                else
                    h = (r - g) / d + 4.0;

                h /= 6.0;
            }

            return (h, s, l);
        }

        /// <summary>
        /// HSL 转 RGB
        /// </summary>
        private static Color HslToRgb(double h, double s, double l)
        {
            double r, g, b;

            if (s == 0)
            {
                r = g = b = l;
            }
            else
            {
                double q = l < 0.5 ? l * (1 + s) : l + s - l * s;
                double p = 2 * l - q;

                r = HueToRgb(p, q, h + 1.0 / 3.0);
                g = HueToRgb(p, q, h);
                b = HueToRgb(p, q, h - 1.0 / 3.0);
            }

            return Color.FromRgb(
                (byte)Math.Round(r * 255),
                (byte)Math.Round(g * 255),
                (byte)Math.Round(b * 255)
            );
        }

        private static double HueToRgb(double p, double q, double t)
        {
            if (t < 0) t += 1;
            if (t > 1) t -= 1;
            if (t < 1.0 / 6.0) return p + (q - p) * 6.0 * t;
            if (t < 1.0 / 2.0) return q;
            if (t < 2.0 / 3.0) return p + (q - p) * (2.0 / 3.0 - t) * 6.0;
            return p;
        }
    }
}
