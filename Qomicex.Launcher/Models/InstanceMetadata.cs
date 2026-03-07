using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;

namespace Qomicex.Launcher.Models
{
    /// <summary>
    /// 实例元数据，保存在启动器配置中
    /// 包含图标、游戏时长、最后游玩时间等信息
    /// </summary>
    public partial class InstanceMetadata : ObservableObject
    {
        /// <summary>
        /// 实例唯一标识（版本ID）
        /// </summary>
        public string InstanceId { get; set; } = string.Empty;

        /// <summary>
        /// 所属游戏目录路径
        /// </summary>
        public string GameDir { get; set; } = string.Empty;

        /// <summary>
        /// 自定义图标路径（相对于实例目录或绝对路径）
        /// </summary>
        [ObservableProperty]
        private string _customIconPath = string.Empty;

        /// <summary>
        /// 游戏总时长（秒）
        /// </summary>
        [ObservableProperty]
        private double _totalPlayTimeSeconds = 0;

        /// <summary>
        /// 每日游玩时长记录（Key: yyyy-MM-dd 格式日期，Value: 秒数）
        /// </summary>
        [ObservableProperty]
        private Dictionary<string, double> _dailyPlayTime = new();

        /// <summary>
        /// 最后游玩时间
        /// </summary>
        [ObservableProperty]
        private DateTime _lastPlayedTime = DateTime.MinValue;

        /// <summary>
        /// 实例显示名称（可自定义）
        /// </summary>
        [ObservableProperty]
        private string _displayName = string.Empty;

        /// <summary>
        /// 实例备注
        /// </summary>
        [ObservableProperty]
        private string _notes = string.Empty;

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 启动次数
        /// </summary>
        [ObservableProperty]
        private int _launchCount = 0;

        /// <summary>
        /// 是否固定到首页显示
        /// </summary>
        [ObservableProperty]
        private bool _isPinned = false;

        /// <summary>
        /// 获取格式化后的游戏时长显示
        /// </summary>
        public string FormattedPlayTime
        {
            get
            {
                if (TotalPlayTimeSeconds <= 0)
                    return "从未游玩";

                var timeSpan = TimeSpan.FromSeconds(TotalPlayTimeSeconds);
                if (timeSpan.TotalHours >= 1)
                    return $"{timeSpan.TotalHours:F1} 小时";
                else if (timeSpan.TotalMinutes >= 1)
                    return $"{timeSpan.TotalMinutes:F0} 分钟";
                else
                    return $"{timeSpan.TotalSeconds:F0} 秒";
            }
        }

        /// <summary>
        /// 增加游戏时长
        /// </summary>
        public void AddPlayTime(double seconds)
        {
            TotalPlayTimeSeconds += seconds;
            OnPropertyChanged(nameof(FormattedPlayTime));
        }

        /// <summary>
        /// 增加今日游玩时长
        /// </summary>
        public void AddTodayPlayTime(double seconds)
        {
            var today = DateTime.Today.ToString("yyyy-MM-dd");
            
            if (DailyPlayTime == null)
                DailyPlayTime = new Dictionary<string, double>();
            
            if (DailyPlayTime.ContainsKey(today))
                DailyPlayTime[today] += seconds;
            else
                DailyPlayTime[today] = seconds;
            
            TotalPlayTimeSeconds += seconds;
            OnPropertyChanged(nameof(FormattedPlayTime));
            OnPropertyChanged(nameof(DailyPlayTime));
        }

        /// <summary>
        /// 获取今日游玩时长（秒）
        /// </summary>
        public double GetTodayPlayTimeSeconds()
        {
            var today = DateTime.Today.ToString("yyyy-MM-dd");
            if (DailyPlayTime == null || !DailyPlayTime.ContainsKey(today))
                return 0;
            return DailyPlayTime[today];
        }

        /// <summary>
        /// 记录一次启动
        /// </summary>
        public void RecordLaunch()
        {
            LaunchCount++;
            LastPlayedTime = DateTime.Now;
        }
    }
}
