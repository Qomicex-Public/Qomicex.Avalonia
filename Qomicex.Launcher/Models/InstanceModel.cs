using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.IO;

namespace Qomicex.Launcher.Models
{
    /// <summary>
    /// 实例标签信息
    /// </summary>
    public class InstanceTag
    {
        public string Text { get; set; } = string.Empty;
        public InstanceTagType Type { get; set; } = InstanceTagType.Version;
    }

    public enum InstanceTagType
    {
        Version,      // 游戏版本 - 蓝色
        Loader,       // 加载器 - 绿色
        Extra         // 额外信息 - 黄色
    }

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
        /// 实例标签列表（自动渲染为标签）
        /// </summary>
        [ObservableProperty]
        private List<InstanceTag> _tags = new();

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
        /// 获取游戏原版版本号（如 1.20.1）
        /// </summary>
        public string GetVanillaVersion()
        {
            var version = string.IsNullOrEmpty(Version) ? VersionId : Version;

            if (version.Contains('-'))
            {
                var parts = version.Split('-');
                if (parts.Length > 0 && parts[0].StartsWith("1.") && parts[0].Contains('.'))
                {
                    return parts[0];
                }
            }
            return version;
        }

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

        /// <summary>
        /// 当前运行状态（由RunningInstanceManager设置）
        /// </summary>
        [ObservableProperty]
        private InstanceRunningState _runningState = InstanceRunningState.Stopped;

        /// <summary>
        /// 是否正在运行
        /// </summary>
        public bool IsRunning => RunningState == InstanceRunningState.Starting || RunningState == InstanceRunningState.Running || RunningState == InstanceRunningState.Stopping;

        /// <summary>
        /// 运行状态描述
        /// </summary>
        [ObservableProperty]
        private string _runningStateDescription = string.Empty;

        /// <summary>
        /// 运行时长文本
        /// </summary>
        [ObservableProperty]
        private string _runningDurationText = string.Empty;

        /// <summary>
        /// 当前运行进程ID
        /// </summary>
        [ObservableProperty]
        private int _runningProcessId;

        /// <summary>
        /// 是否可以启动（未在运行且状态可用）
        /// </summary>
        public bool CanLaunch => !IsRunning && State == "Available";

        /// <summary>
        /// 是否可以停止
        /// </summary>
        public bool CanStop => RunningState == InstanceRunningState.Running || RunningState == InstanceRunningState.Starting;

        /// <summary>
        /// 运行状态对应的图标
        /// </summary>
        public string RunningStateIcon => RunningState switch
        {
            InstanceRunningState.Starting => "🚀",
            InstanceRunningState.Running => "▶️",
            InstanceRunningState.Stopping => "⏹️",
            InstanceRunningState.Stopped => "",
            InstanceRunningState.Crashed => "💥",
            _ => ""
        };
    }
}
