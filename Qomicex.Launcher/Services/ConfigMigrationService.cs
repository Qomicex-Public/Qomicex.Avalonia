using Qomicex.Launcher.Models.Config;
using System;
using System.Threading.Tasks;

namespace Qomicex.Launcher.Services
{
    /// <summary>
    /// 配置迁移服务
    /// </summary>
    public static class ConfigMigrationService
    {
        /// <summary>
        /// 当前支持的配置版本
        /// </summary>
        public const string CurrentVersion = "1.0";

        /// <summary>
        /// 检查是否需要迁移
        /// </summary>
        public static bool NeedsMigration(LauncherConfig config)
        {
            return config.ConfigVersion != CurrentVersion;
        }

        /// <summary>
        /// 执行配置迁移
        /// </summary>
        public static async Task<bool> MigrateAsync(LauncherConfig config, Func<MigrationInfo, Task<bool>>? confirmCallback = null)
        {
            var fromVersion = config.ConfigVersion;
            
            if (fromVersion == CurrentVersion)
            {
                return true; // 无需迁移
            }

            var migrationInfo = new MigrationInfo
            {
                FromVersion = fromVersion,
                ToVersion = CurrentVersion,
                Changes = GetMigrationChanges(fromVersion)
            };

            // 如果有确认回调，询问用户
            if (confirmCallback != null)
            {
                var confirmed = await confirmCallback(migrationInfo);
                if (!confirmed)
                {
                    return false; // 用户取消迁移
                }
            }

            // 执行迁移
            PerformMigration(config, fromVersion);
            config.ConfigVersion = CurrentVersion;
            
            // 保存迁移后的配置
            ConfigService.Instance.SaveConfig();
            
            return true;
        }

        /// <summary>
        /// 获取迁移变更说明
        /// </summary>
        private static string[] GetMigrationChanges(string fromVersion)
        {
            return fromVersion switch
            {
                // 从旧版本迁移到 1.0
                "0.9" or "0.8" => new[]
                {
                    "添加主题系统支持",
                    "添加配置版本管理",
                    "优化设置存储结构"
                },
                // 更早版本
                _ => new[]
                {
                    "完全重构配置系统",
                    "添加主题系统支持",
                    "添加配置版本管理"
                }
            };
        }

        /// <summary>
        /// 执行具体的迁移逻辑
        /// </summary>
        private static void PerformMigration(LauncherConfig config, string fromVersion)
        {
            switch (fromVersion)
            {
                case "0.9":
                    // 0.9 -> 1.0 的迁移逻辑
                    MigrateFrom09(config);
                    break;
                    
                case "0.8":
                    // 0.8 -> 0.9 -> 1.0
                    MigrateFrom08(config);
                    MigrateFrom09(config);
                    break;
                    
                default:
                    // 未知版本，初始化默认值
                    InitializeDefaults(config);
                    break;
            }
        }

        private static void MigrateFrom09(LauncherConfig config)
        {
            // 确保新字段有默认值
            config.Theme ??= new ThemeSettings();
            config.Window ??= new WindowSettings();
            config.GameDefaults ??= new GameDefaults();
            config.Download ??= new DownloadSettings();
        }

        private static void MigrateFrom08(LauncherConfig config)
        {
            // 0.8 到 0.9 的迁移逻辑
            // 可以在这里处理旧字段到新字段的映射
        }

        private static void InitializeDefaults(LauncherConfig config)
        {
            // 初始化所有字段为默认值
            config.ConfigVersion = CurrentVersion;
            config.Theme = new ThemeSettings();
            config.Language = "zh-CN";
            config.Window = new WindowSettings();
            config.GameDefaults = new GameDefaults();
            config.Download = new DownloadSettings();
        }
    }

    /// <summary>
    /// 迁移信息
    /// </summary>
    public class MigrationInfo
    {
        /// <summary>
        /// 从哪个版本
        /// </summary>
        public string FromVersion { get; set; } = "";

        /// <summary>
        /// 到哪个版本
        /// </summary>
        public string ToVersion { get; set; } = "";

        /// <summary>
        /// 变更说明
        /// </summary>
        public string[] Changes { get; set; } = Array.Empty<string>();
    }
}
