using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Qomicex.Core.Modules.Helpers.MultiPlatforms;
using System;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;

namespace Qomicex.Launcher.ViewModels
{
    public partial class GameSettingsViewModel : ViewModelBase
    {
        // 预留内存 (MB)，防止系统完全耗尽内存
        private const double RESERVED_MEMORY = 512;
        private const int MEMORY_UPDATE_INTERVAL = 3000;

        private CancellationTokenSource? _autoAllocateTokenSource;
        private bool _isTimerRunning = false;

        [ObservableProperty] private string _javaPath = "自动探测";
        [ObservableProperty] private int _windowWidth = 854;
        [ObservableProperty] private int _windowHeight = 480;
        [ObservableProperty] private bool _isFullScreen = false;
        [ObservableProperty] private bool _isIsolated = true;
        [ObservableProperty] private bool _isAutoConfig = true;

        // 内存相关属性
        [ObservableProperty] private double _totalMemory;
        [ObservableProperty] private double _usedMemory;
        [ObservableProperty] private double _allocatedMemory = 2048;

        public GameSettingsViewModel()
        {
            // 初始化内存数据
            RefreshSystemMemory();

            // 初始分配
            if (IsAutoConfig)
            {
                UpdateAutoAllocateMemory(false); // 首次更新不使用动画
                StartAutoAllocateTimer();
            }
        }

        #region 计算属性 (UI 绑定)

        public GridLength UsedMemoryGridLength => new(Math.Max(0.01, UsedMemory), GridUnitType.Star);
        public GridLength GameMemoryGridLength => new(Math.Max(0.01, AllocatedMemory), GridUnitType.Star);
        public GridLength EmptyMemoryGridLength =>
            new(Math.Max(0.01, TotalMemory - UsedMemory - AllocatedMemory), GridUnitType.Star);

        public string MemoryInfoText => $"已使用 {UsedMemory / 1024:F1} GiB / 总内存 {TotalMemory / 1024:F1} GiB";
        public string GameAllocText => $"游戏分配 {AllocatedMemory / 1024:F1} GiB";
        public double SliderMaximum => Math.Max(512, TotalMemory - UsedMemory - 100);

        #endregion

        [RelayCommand]
        private void ManageJava() 
        {

        }

        private void RefreshSystemMemory()
        {
            TotalMemory = SystemMemoryHelper.GetTotalPhysicalMemory();
            long available = SystemMemoryHelper.GetAvailablePhysicalMemory() / (1024 * 1024);
            UsedMemory = Math.Max(0, TotalMemory - available);
        }

        private void UpdateAutoAllocateMemory(bool animate = true)
        {
            long optimal = SystemMemoryHelper.GetOptimalMemory(0.75);
            double maxPossible = TotalMemory - UsedMemory - RESERVED_MEMORY;
            double target = Math.Max(512, Math.Min(optimal, maxPossible));

            if (Math.Abs(target - AllocatedMemory) > 50)
            {
                if (animate)
                    AnimateMemoryAllocation(target);
                else
                    AllocatedMemory = target;
            }
        }

        private void AnimateMemoryAllocation(double targetMemory)
        {
            double startValue = AllocatedMemory;
            double diff = targetMemory - startValue;
            int steps = 20;
            int duration = 400;

            Task.Run(async () =>
            {
                for (int i = 1; i <= steps; i++)
                {
                    double progress = (double)i / steps;
                    // 缓出公式: 1 - (1 - x)^3
                    double easeOut = 1 - Math.Pow(1 - progress, 3);
                    double currentVal = startValue + (diff * easeOut);

                    await Dispatcher.UIThread.InvokeAsync(() =>
                    {
                        // 直接修改私有变量并手动触发通知，避免触发 OnAllocatedMemoryChanged 里的逻辑
                        _allocatedMemory = currentVal;
                        NotifyMemoryUI();
                    });

                    await Task.Delay(duration / steps);
                }
            });
        }

        private void NotifyMemoryUI()
        {
            OnPropertyChanged(nameof(AllocatedMemory));
            OnPropertyChanged(nameof(UsedMemoryGridLength));
            OnPropertyChanged(nameof(GameMemoryGridLength));
            OnPropertyChanged(nameof(EmptyMemoryGridLength));
            OnPropertyChanged(nameof(GameAllocText));
            OnPropertyChanged(nameof(MemoryInfoText));
            OnPropertyChanged(nameof(SliderMaximum));
        }

        #region 逻辑控制

        private async void StartAutoAllocateTimer()
        {
            if (_isTimerRunning) return;
            _isTimerRunning = true;
            _autoAllocateTokenSource = new CancellationTokenSource();

            try
            {
                while (!_autoAllocateTokenSource.Token.IsCancellationRequested)
                {
                    await Task.Delay(MEMORY_UPDATE_INTERVAL, _autoAllocateTokenSource.Token);

                    await Dispatcher.UIThread.InvokeAsync(() => {
                        RefreshSystemMemory();
                        if (IsAutoConfig) UpdateAutoAllocateMemory();
                    });
                }
            }
            catch (OperationCanceledException) { }
            finally { _isTimerRunning = false; }
        }

        partial void OnIsAutoConfigChanged(bool value)
        {
            if (value) StartAutoAllocateTimer();
            else _autoAllocateTokenSource?.Cancel();
        }

        // 当用户手动拖动 Slider 时调用的钩子
        partial void OnAllocatedMemoryChanged(double value)
        {
            // 仅在非自动模式下执行硬性限制
            if (!IsAutoConfig)
            {
                double limit = TotalMemory - UsedMemory - 100;
                if (value > limit) AllocatedMemory = limit;
                NotifyMemoryUI();
            }
        }

        [RelayCommand]
        private void ResetToDefault()
        {
            IsAutoConfig = true;
            IsIsolated = true;
            WindowWidth = 854;
            WindowHeight = 480;
            IsFullScreen = false;
        }

        #endregion
    }
}