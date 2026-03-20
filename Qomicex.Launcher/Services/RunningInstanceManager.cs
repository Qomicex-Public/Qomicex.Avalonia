using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Qomicex.Launcher.Services;

/// <summary>
/// 多实例运行状态管理器
/// 管理同时运行的多个 Minecraft 实例，支持同一实例多开
/// </summary>
public partial class RunningInstanceManager : ObservableObject
{
    // 使用运行会话ID作为键，支持同一实例多开
    private readonly ConcurrentDictionary<string, Models.RunningInstanceInfo> _runningInstances = new();
    private Timer? _refreshTimer;
    private int _sessionCounter = 0;

    /// <summary>
    /// 运行中的实例列表（UI绑定）
    /// </summary>
    [ObservableProperty]
    private ObservableCollection<Models.RunningInstanceInfo> _instances = new();

    /// <summary>
    /// 运行中的实例数量
    /// </summary>
    [ObservableProperty]
    private int _runningCount;

    /// <summary>
    /// 是否有实例在运行
    /// </summary>
    [ObservableProperty]
    private bool _hasRunningInstances;

    /// <summary>
    /// 实例状态变化事件
    /// </summary>
    public event EventHandler<Models.RunningInstanceInfo>? InstanceStateChanged;

    /// <summary>
    /// 实例启动事件
    /// </summary>
    public event EventHandler<Models.RunningInstanceInfo>? InstanceStarted;

    /// <summary>
    /// 实例停止事件
    /// </summary>
    public event EventHandler<Models.RunningInstanceInfo>? InstanceStopped;
    public event EventHandler<Models.RunningInstanceInfo>? InstanceDurationUpdated;

    /// <summary>
    /// 构造函数
    /// </summary>
    public RunningInstanceManager()
    {
        // 创建定时器，每秒更新运行时长
        _refreshTimer = new Timer(OnRefreshTimer, null, TimeSpan.Zero, TimeSpan.FromSeconds(1));
    }

    /// <summary>
    /// 生成唯一的运行会话ID
    /// </summary>
    private string GenerateSessionId(string instanceId)
    {
        var counter = Interlocked.Increment(ref _sessionCounter);
        return $"{instanceId}#{counter}";
    }

    /// <summary>
    /// 注册一个新运行的实例
    /// </summary>
    /// <returns>运行会话ID，用于后续操作</returns>
    public Models.RunningInstanceInfo RegisterInstance(string instanceId, string instanceName, string gameDir, string versionDir)
    {
        var sessionId = GenerateSessionId(instanceId);
        var info = new Models.RunningInstanceInfo
        {
            SessionId = sessionId,
            InstanceId = instanceId,
            InstanceName = instanceName,
            GameDir = gameDir,
            VersionDir = versionDir
        };

        if (_runningInstances.TryAdd(sessionId, info))
        {
            Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
            {
                Instances.Add(info);
                UpdateRunningCount();
            });

            InstanceStarted?.Invoke(this, info);
        }

        return info;
    }

    /// <summary>
    /// 获取运行中的实例信息（通过会话ID）
    /// </summary>
    public Models.RunningInstanceInfo? GetRunningInstance(string sessionId)
    {
        _runningInstances.TryGetValue(sessionId, out var info);
        return info;
    }

    /// <summary>
    /// 获取指定实例的所有运行会话
    /// </summary>
    public Models.RunningInstanceInfo[] GetRunningSessions(string instanceId)
    {
        return _runningInstances.Values
            .Where(x => x.InstanceId == instanceId && !x.IsCompleted)
            .ToArray();
    }

    /// <summary>
    /// 检查实例是否有运行中的会话
    /// </summary>
    public bool IsInstanceRunning(string instanceId)
    {
        return _runningInstances.Values.Any(x => x.InstanceId == instanceId && !x.IsCompleted);
    }

    /// <summary>
    /// 获取实例的运行中会话数量
    /// </summary>
    public int GetRunningCount(string instanceId)
    {
        return _runningInstances.Values.Count(x => x.InstanceId == instanceId && !x.IsCompleted);
    }

    /// <summary>
    /// 更新实例状态
    /// </summary>
    public void UpdateInstanceState(string sessionId, Models.InstanceRunningState state, string? description = null)
    {
        if (_runningInstances.TryGetValue(sessionId, out var info))
        {
            Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
            {
                info.State = state;
                if (!string.IsNullOrEmpty(description))
                {
                    info.StateDescription = description;
                }
                else
                {
                    info.StateDescription = GetDefaultStateDescription(state);
                }

                InstanceStateChanged?.Invoke(this, info);

                if (state == Models.InstanceRunningState.Stopped || state == Models.InstanceRunningState.Crashed)
                {
                    InstanceStopped?.Invoke(this, info);
                }
            });
        }
    }

    /// <summary>
    /// 设置实例进程信息
    /// </summary>
    public void SetInstanceProcess(string sessionId, Process? process)
    {
        if (_runningInstances.TryGetValue(sessionId, out var info))
        {
            info.Process = process;
            info.ProcessId = process?.Id ?? 0;
        }
    }

    /// <summary>
    /// 设置 LaunchHelper 实例
    /// </summary>
    public void SetLaunchHelper(string sessionId, Helpers.LaunchHelper launchHelper)
    {
        if (_runningInstances.TryGetValue(sessionId, out var info))
        {
            info.LaunchHelper = launchHelper;
        }
    }

    /// <summary>
    /// 记录日志输出
    /// </summary>
    public void LogOutput(string sessionId, string output)
    {
        if (_runningInstances.TryGetValue(sessionId, out var info))
        {
            Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
            {
                info.LastLogOutput = output.Length > 200 ? output[..200] + "..." : output;
            });
        }
    }

    /// <summary>
    /// 记录崩溃信息
    /// </summary>
    public void ReportCrash(string sessionId, string crashInfo)
    {
        if (_runningInstances.TryGetValue(sessionId, out var info))
        {
            Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
            {
                info.HasCrashed = true;
                info.CrashInfo = crashInfo;
                info.State = Models.InstanceRunningState.Crashed;
                info.StateDescription = "游戏崩溃";
                InstanceStateChanged?.Invoke(this, info);
                InstanceStopped?.Invoke(this, info);
            });
        }
    }

    /// <summary>
    /// 标记实例退出
    /// </summary>
    public void MarkInstanceExited(string sessionId, int exitCode)
    {
        if (_runningInstances.TryGetValue(sessionId, out var info))
        {
            Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
            {
                info.ExitCode = exitCode;
                if (!info.HasCrashed)
                {
                    info.State = exitCode == 0
                        ? Models.InstanceRunningState.Stopped
                        : Models.InstanceRunningState.Crashed;
                    info.StateDescription = exitCode == 0
                        ? "正常退出"
                        : $"异常退出 (代码: {exitCode})";
                }
                UpdateRunningCount();
                InstanceStopped?.Invoke(this, info);
            });
        }
    }

    /// <summary>
    /// 停止指定会话
    /// </summary>
    public async Task<bool> StopInstanceAsync(string sessionId)
    {
        if (_runningInstances.TryGetValue(sessionId, out var info))
        {
            if (!info.CanStop)
            {
                return false;
            }

            UpdateInstanceState(sessionId, Models.InstanceRunningState.Stopping, "正在停止...");

            if (info.Process != null && !info.Process.HasExited)
            {
                try
                {
                    await Task.Run(() =>
                    {
                        if (info.LaunchHelper != null)
                        {
                            info.LaunchHelper.KillGame();
                        }
                        else
                        {
                            info.Process.Kill();
                        }
                        info.Process.WaitForExit(5000);
                    });

                    UpdateInstanceState(sessionId, Models.InstanceRunningState.Stopped, "已停止");
                    CleanupCompletedInstances(TimeSpan.Zero);
                    return true;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"停止实例 {sessionId} 失败: {ex.Message}");
                    return false;
                }
            }
            else
            {
                UpdateInstanceState(sessionId, Models.InstanceRunningState.Stopped, "已停止");
                CleanupCompletedInstances(TimeSpan.Zero);
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// 停止指定实例的所有会话
    /// </summary>
    public async Task<int> StopAllSessionsAsync(string instanceId)
    {
        var sessions = _runningInstances
            .Where(x => x.Value.InstanceId == instanceId && x.Value.CanStop)
            .Select(x => x.Key)
            .ToList();

        int stoppedCount = 0;
        foreach (var sessionId in sessions)
        {
            if (await StopInstanceAsync(sessionId))
            {
                stoppedCount++;
            }
        }

        return stoppedCount;
    }

    /// <summary>
    /// 停止所有运行中的实例
    /// </summary>
    public async Task StopAllInstancesAsync()
    {
        var runningIds = _runningInstances
            .Where(x => x.Value.CanStop)
            .Select(x => x.Key)
            .ToList();

        foreach (var id in runningIds)
        {
            await StopInstanceAsync(id);
        }
    }

    /// <summary>
    /// 清理已完成的实例记录
    /// </summary>
    public void CleanupCompletedInstances(TimeSpan? maxAge = null)
    {
        var cutoff = DateTime.Now - (maxAge ?? TimeSpan.FromMinutes(5));
        var completedIds = _runningInstances
            .Where(x => x.Value.IsCompleted && x.Value.StartTime < cutoff)
            .Select(x => x.Key)
            .ToList();

        foreach (var id in completedIds)
        {
            if (_runningInstances.TryRemove(id, out var info))
            {
                Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
                {
                    Instances.Remove(info);
                });
            }
        }

        UpdateRunningCount();
    }

    /// <summary>
    /// 获取默认状态描述
    /// </summary>
    private static string GetDefaultStateDescription(Models.InstanceRunningState state)
    {
        return state switch
        {
            Models.InstanceRunningState.Starting => "正在启动...",
            Models.InstanceRunningState.Running => "运行中",
            Models.InstanceRunningState.Stopping => "正在停止...",
            Models.InstanceRunningState.Stopped => "已停止",
            Models.InstanceRunningState.Crashed => "崩溃",
            _ => "未知状态"
        };
    }

    /// <summary>
    /// 更新运行中数量
    /// </summary>
    private void UpdateRunningCount()
    {
        var count = _runningInstances.Values.Count(x => !x.IsCompleted);
        RunningCount = count;
        HasRunningInstances = count > 0;
    }

    /// <summary>
    /// 定时刷新 - 触发属性变更以更新运行时长
    /// </summary>
    private void OnRefreshTimer(object? state)
    {
        // 通知UI刷新运行时长
        Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
        {
            foreach (var instance in Instances.Where(x => !x.IsCompleted).ToList())
            {
                instance.RefreshDuration();
                InstanceDurationUpdated?.Invoke(this, instance);
            }
        });
    }

    /// <summary>
    /// 释放资源
    /// </summary>
    public void Dispose()
    {
        _refreshTimer?.Dispose();
        _refreshTimer = null;
    }
}
