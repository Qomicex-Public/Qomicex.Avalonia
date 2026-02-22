using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Diagnostics;

namespace Qomicex.Launcher.Models;

/// <summary>
/// 运行中实例的状态
/// </summary>
public enum InstanceRunningState
{
    /// <summary>正在启动</summary>
    Starting,
    /// <summary>运行中</summary>
    Running,
    /// <summary>正在停止</summary>
    Stopping,
    /// <summary>已停止</summary>
    Stopped,
    /// <summary>崩溃/异常退出</summary>
    Crashed
}

/// <summary>
/// 运行中实例的信息
/// </summary>
public partial class RunningInstanceInfo : ObservableObject
{
    /// <summary>
    /// 运行会话唯一标识（每次启动生成）
    /// </summary>
    public string SessionId { get; init; } = string.Empty;

    /// <summary>
    /// 实例唯一标识（对应InstanceModel）
    /// </summary>
    public string InstanceId { get; init; } = string.Empty;

    /// <summary>
    /// 实例显示名称
    /// </summary>
    public string InstanceName { get; init; } = string.Empty;

    /// <summary>
    /// 游戏目录路径
    /// </summary>
    public string GameDir { get; init; } = string.Empty;

    /// <summary>
    /// 版本目录路径
    /// </summary>
    public string VersionDir { get; init; } = string.Empty;

    /// <summary>
    /// 启动时间
    /// </summary>
    public DateTime StartTime { get; init; } = DateTime.Now;

    /// <summary>
    /// 当前运行状态
    /// </summary>
    [ObservableProperty]
    private InstanceRunningState _state = InstanceRunningState.Starting;

    /// <summary>
    /// 状态描述
    /// </summary>
    [ObservableProperty]
    private string _stateDescription = "正在启动...";

    /// <summary>
    /// 进程ID
    /// </summary>
    [ObservableProperty]
    private int _processId;

    /// <summary>
    /// 进程对象
    /// </summary>
    public Process? Process { get; set; }

    /// <summary>
    /// 启动参数
    /// </summary>
    public Core.Modules.Launcher.Launcher.LauncherParam? LaunchParam { get; set; }

    /// <summary>
    /// LaunchHelper 实例，用于控制游戏进程
    /// </summary>
    public Helpers.LaunchHelper? LaunchHelper { get; set; }

    /// <summary>
    /// 最后日志输出
    /// </summary>
    [ObservableProperty]
    private string _lastLogOutput = string.Empty;

    /// <summary>
    /// 是否已崩溃
    /// </summary>
    [ObservableProperty]
    private bool _hasCrashed;

    /// <summary>
    /// 崩溃信息
    /// </summary>
    [ObservableProperty]
    private string? _crashInfo;

    /// <summary>
    /// 退出代码
    /// </summary>
    [ObservableProperty]
    private int? _exitCode;

    /// <summary>
    /// 运行时长
    /// </summary>
    public TimeSpan RunningDuration => DateTime.Now - StartTime;

    /// <summary>
    /// 格式化运行时长显示
    /// </summary>
    public string RunningDurationText
    {
        get
        {
            var duration = RunningDuration;
            if (duration.TotalHours >= 1)
            {
                return $"{duration.TotalHours:0}小时 {duration.Minutes}分钟";
            }
            else if (duration.TotalMinutes >= 1)
            {
                return $"{duration.Minutes}分钟 {duration.Seconds}秒";
            }
            else
            {
                return $"{duration.Seconds}秒";
            }
        }
    }

    /// <summary>
    /// 是否可以停止
    /// </summary>
    public bool CanStop => State == InstanceRunningState.Running || State == InstanceRunningState.Starting;

    /// <summary>
    /// 是否已完成（已停止或崩溃）
    /// </summary>
    public bool IsCompleted => State == InstanceRunningState.Stopped || State == InstanceRunningState.Crashed;

    /// <summary>
    /// 获取状态对应的图标
    /// </summary>
    public string StateIcon => State switch
    {
        InstanceRunningState.Starting => "🚀",
        InstanceRunningState.Running => "▶️",
        InstanceRunningState.Stopping => "⏹️",
        InstanceRunningState.Stopped => "✅",
        InstanceRunningState.Crashed => "💥",
        _ => "❓"
    };

    /// <summary>
    /// 刷新运行时长显示（由管理器定时调用）
    /// </summary>
    public void RefreshDuration()
    {
        OnPropertyChanged(nameof(RunningDurationText));
        OnPropertyChanged(nameof(RunningDuration));
    }
}
