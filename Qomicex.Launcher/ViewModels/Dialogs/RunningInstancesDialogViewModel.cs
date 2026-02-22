using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Qomicex.Launcher.Models;
using Qomicex.Launcher.Services;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace Qomicex.Launcher.ViewModels.Dialogs;

/// <summary>
/// 运行中实例管理对话框ViewModel
/// </summary>
public partial class RunningInstancesDialogViewModel : DialogBaseViewModel, IDisposable
{
    private readonly RunningInstanceManager _runningInstanceManager;

    /// <summary>
    /// 运行中的实例列表
    /// </summary>
    public ObservableCollection<RunningInstanceInfo> RunningInstances => _runningInstanceManager.Instances;

    /// <summary>
    /// 运行中实例数量
    /// </summary>
    [ObservableProperty]
    private int _runningCount;

    /// <summary>
    /// 是否有运行中的实例
    /// </summary>
    public bool HasRunningInstances => _runningInstanceManager.HasRunningInstances;

    /// <summary>
    /// 总运行时长（所有实例）
    /// </summary>
    [ObservableProperty]
    private string _totalRunningTime = "0分钟";

    public RunningInstancesDialogViewModel(RunningInstanceManager runningInstanceManager)
    {
        _runningInstanceManager = runningInstanceManager;
        _runningCount = _runningInstanceManager.RunningCount;

        // 订阅事件
        _runningInstanceManager.InstanceStateChanged += OnInstanceStateChanged;
        _runningInstanceManager.InstanceStarted += OnInstanceStarted;
        _runningInstanceManager.InstanceStopped += OnInstanceStopped;
    }

    /// <summary>
    /// 释放资源，注销事件以防止内存泄漏
    /// </summary>
    public void Dispose()
    {
        _runningInstanceManager.InstanceStateChanged -= OnInstanceStateChanged;
        _runningInstanceManager.InstanceStarted -= OnInstanceStarted;
        _runningInstanceManager.InstanceStopped -= OnInstanceStopped;
    }

    /// <summary>
    /// 停止指定会话
    /// </summary>
    [RelayCommand]
    private async Task StopSessionAsync(RunningInstanceInfo? session)
    {
        if (session == null || !session.CanStop) return;
        await _runningInstanceManager.StopInstanceAsync(session.SessionId);
    }

    /// <summary>
    /// 停止指定实例的所有会话
    /// </summary>
    [RelayCommand]
    private async Task StopAllSessionsAsync(string? instanceId)
    {
        if (string.IsNullOrEmpty(instanceId)) return;
        await _runningInstanceManager.StopAllSessionsAsync(instanceId);
    }

    /// <summary>
    /// 停止所有实例
    /// </summary>
    [RelayCommand]
    private async Task StopAllInstancesAsync()
    {
        await _runningInstanceManager.StopAllInstancesAsync();
    }

    /// <summary>
    /// 清理已完成的实例
    /// </summary>
    [RelayCommand]
    private void CleanupCompleted()
    {
        _runningInstanceManager.CleanupCompletedInstances(TimeSpan.FromSeconds(0));
    }

    [RelayCommand]
    private void Confirm()
    {
        DialogResult = Ursa.Controls.DialogResult.Cancel;
        Close();
    }


    private void OnInstanceStateChanged(object? sender, RunningInstanceInfo info)
    {
        Dispatcher.UIThread.InvokeAsync(UpdateStats);
    }

    private void OnInstanceStarted(object? sender, RunningInstanceInfo info)
    {
        Dispatcher.UIThread.InvokeAsync(UpdateStats);
    }

    private void OnInstanceStopped(object? sender, RunningInstanceInfo info)
    {
        Dispatcher.UIThread.InvokeAsync(UpdateStats);
    }

    /// <summary>
    /// 更新统计信息
    /// </summary>
    private void UpdateStats()
    {
        RunningCount = _runningInstanceManager.RunningCount;
        OnPropertyChanged(nameof(HasRunningInstances));

        // 计算总运行时长
        double totalSeconds = 0;
        foreach (var instance in RunningInstances)
        {
            totalSeconds += instance.RunningDuration.TotalSeconds;
        }

        if (totalSeconds < 60)
        {
            TotalRunningTime = $"{totalSeconds:0}秒";
        }
        else if (totalSeconds < 3600)
        {
            TotalRunningTime = $"{totalSeconds / 60:0}分钟";
        }
        else
        {
            TotalRunningTime = $"{totalSeconds / 3600:0.0}小时";
        }
    }
}