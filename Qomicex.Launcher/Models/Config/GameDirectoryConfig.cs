using System;
using System.Collections.Generic;

namespace Qomicex.Launcher.Models.Config
{
    /// <summary>
    /// 游戏目录配置（用于 Protobuf 序列化）
    /// </summary>
    public class GameDirectoryConfig
    {
        /// <summary>
        /// 配置版本号
        /// </summary>
        public int Version { get; set; } = 1;

        /// <summary>
        /// 目录列表
        /// </summary>
        public List<GameDirectoryItem> Directories { get; set; } = new();

        /// <summary>
        /// 最后选中的目录路径
        /// </summary>
        public string? LastSelectedPath { get; set; }
    }

    /// <summary>
    /// 游戏目录项
    /// </summary>
    public class GameDirectoryItem
    {
        /// <summary>
        /// 目录显示名称
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 目录完整路径
        /// </summary>
        public string Path { get; set; } = string.Empty;

        /// <summary>
        /// 是否启用
        /// </summary>
        public bool IsEnabled { get; set; } = true;

        /// <summary>
        /// 是否为默认目录
        /// </summary>
        public bool IsDefault { get; set; } = false;

        /// <summary>
        /// 排序顺序（用于拖拽排序）
        /// </summary>
        public int Order { get; set; } = 0;

        /// <summary>
        /// 最后扫描时间戳（Unix 时间戳，秒）
        /// </summary>
        public long LastScanTime { get; set; } = 0;

        /// <summary>
        /// 该目录中的实例数量（运行时计算，不持久化）
        /// </summary>
        public int InstanceCount { get; set; } = 0;

        /// <summary>
        /// 转换为 GameDirectory 模型
        /// </summary>
        public GameDirectory ToGameDirectory()
        {
            return new GameDirectory
            {
                Name = Name,
                Path = Path,
                IsEnabled = IsEnabled,
                IsDefault = IsDefault,
                LastScanTime = DateTimeOffset.FromUnixTimeSeconds(LastScanTime).DateTime
            };
        }

        /// <summary>
        /// 从 GameDirectory 模型创建
        /// </summary>
        public static GameDirectoryItem FromGameDirectory(GameDirectory directory, int order = 0)
        {
            return new GameDirectoryItem
            {
                Name = directory.Name,
                Path = directory.Path,
                IsEnabled = directory.IsEnabled,
                IsDefault = directory.IsDefault,
                Order = order,
                LastScanTime = new DateTimeOffset(directory.LastScanTime).ToUnixTimeSeconds()
            };
        }
    }
}
