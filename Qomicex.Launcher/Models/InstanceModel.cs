using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.IO;

namespace Qomicex.Launcher.Models
{
    /// <summary>
    /// 实例模型，用于实例管理页面的数据绑定
    /// </summary>
    public partial class InstanceModel : ObservableObject
    {
        [ObservableProperty]
        private string _name = string.Empty;

        [ObservableProperty]
        private string _version = string.Empty;

        [ObservableProperty]
        private string _versionId = string.Empty;

        [ObservableProperty]
        private string _gameDir = string.Empty;

        [ObservableProperty]
        private string _versionDir = string.Empty;

        [ObservableProperty]
        private string _loaderType = "Vanilla";

        [ObservableProperty]
        private string _loaderVersion = string.Empty;

        [ObservableProperty]
        private string _state = "Available";

        [ObservableProperty]
        private string _stateDescription = "正常运行";

        /// <summary>
        /// 实例元数据（从启动器配置加载）
        /// </summary>
        public InstanceMetadata Metadata { get; set; } = new InstanceMetadata();

        /// <summary>
        /// 图标路径（优先使用元数据中的自定义图标，否则使用默认路径）
        /// </summary>
        public string IconPath
        {
            get
            {
                // 优先使用元数据中的自定义图标
                if (!string.IsNullOrEmpty(Metadata?.CustomIconPath))
                {
                    string customPath = Metadata.CustomIconPath;
                    if (Path.IsPathRooted(customPath))
                    {
                        if (File.Exists(customPath))
                            return customPath;
                    }
                    else
                    {
                        // 相对路径，相对于实例目录
                        string relativePath = Path.Combine(VersionDir, customPath);
                        if (File.Exists(relativePath))
                            return relativePath;
                    }
                }

                // 使用默认图标
                string defaultIcon = Path.Combine(VersionDir, "icon.png");
                if (File.Exists(defaultIcon))
                    return defaultIcon;

                // 使用游戏目录默认图标
                string gameIcon = Path.Combine(GameDir, "assets", "icons", "minecraft.png");
                if (File.Exists(gameIcon))
                    return gameIcon;

                return string.Empty;
            }
        }

        /// <summary>
        /// 游戏时长（从元数据获取）
        /// </summary>
        public double PlayTimeSeconds => Metadata?.TotalPlayTimeSeconds ?? 0;

        /// <summary>
        /// 最后游玩时间（从元数据获取）
        /// </summary>
        public DateTime LastPlayed => Metadata?.LastPlayedTime ?? DateTime.MinValue;

        /// <summary>
        /// 启动次数
        /// </summary>
        public int LaunchCount => Metadata?.LaunchCount ?? 0;

        /// <summary>
        /// 显示用的标签1：游戏版本（如 1.20.1）
        /// </summary>
        public string Tag1 => string.IsNullOrEmpty(Version) ? VersionId : Version;

        /// <summary>
        /// 显示用的标签2：加载器类型和版本
        /// </summary>
        public string Tag2
        {
            get
            {
                if (string.IsNullOrEmpty(LoaderVersion))
                    return LoaderType == "Vanilla" ? "" : LoaderType;
                return $"{LoaderType} {LoaderVersion}";
            }
        }

        /// <summary>
        /// 显示用的标签3：额外信息（如 OptiFine）
        /// </summary>
        public string Tag3 { get; set; } = string.Empty;

        /// <summary>
        /// 实例路径
        /// </summary>
        public string InstancePath => VersionDir;

        /// <summary>
        /// 是否为有效实例
        /// </summary>
        public bool IsValid => State == "Available";

        /// <summary>
        /// 获取唯一标识（用于在配置中查找）
        /// </summary>
        public string GetUniqueId()
        {
            return $"{GameDir}::{VersionId}";
        }
    }
}
