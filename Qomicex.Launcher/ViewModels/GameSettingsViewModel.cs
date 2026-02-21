using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Qomicex.Core.Modules.Helpers;
using Qomicex.Core.Modules.Helpers.MultiPlatforms;
using Qomicex.Launcher.Helpers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static Qomicex.Core.DataModules;

namespace Qomicex.Launcher.ViewModels
{
    public partial class GameSettingsViewModel : ViewModelBase
    {
        // 预留内存 (MB)，防止系统完全耗尽内存
        private const double RESERVED_MEMORY = 512;
        private const int MEMORY_UPDATE_INTERVAL = 3000;

        private CancellationTokenSource? _autoAllocateTokenSource;
        private bool _isTimerRunning = false;

        // Java 相关属性
        [ObservableProperty] private ObservableCollection<DataDetails.Java> _availableJavaVersions = new();
        [ObservableProperty] private DataDetails.Java? _selectedJava;
        [ObservableProperty] private bool _isAutoSelectJava = true;

        /// <summary>
        /// 请求跳转到 Java 管理页面的回调
        /// </summary>
        public Action? OnNavigateToJavaManager { get; set; }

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

            // 加载可用的 Java 版本
            _ = LoadAvailableJavaVersionsAsync();

            // 初始分配
            if (IsAutoConfig)
            {
                UpdateAutoAllocateMemory(false); // 首次更新不使用动画
                StartAutoAllocateTimer();
            }
        }

        /// <summary>
        /// 加载可用的 Java 版本列表
        /// </summary>
        private async Task LoadAvailableJavaVersionsAsync()
        {
            try
            {
                var javaInfos = await Task.Run(() =>
                {
                    var options = JavaHelper.QuickOptions;
                    return JavaHelper.SearchJava(options);
                });

                AvailableJavaVersions.Clear();

                // 添加系统检测到的 Java 版本
                foreach (var javaInfo in javaInfos)
                {
                    AvailableJavaVersions.Add(new DataDetails.Java
                    {
                        Name = javaInfo.Name,
                        Path = javaInfo.Path,
                        Version = javaInfo.Version,
                        VersionID = javaInfo.VersionID,
                        Type = javaInfo.Type,
                        Arch = javaInfo.Arch
                    });
                }

                // 如果有配置保存的 Java 列表，也加载进来
                var savedJavaList = ConfigHelper.LoadConfigProtobuf<List<JavaHelper.JavaInfoExtended>>("JavaList");
                if (savedJavaList != null)
                {
                    foreach (var javaInfo in savedJavaList)
                    {
                        // 避免重复添加
                        if (!AvailableJavaVersions.Any(j => j.Path.Equals(javaInfo.Path, StringComparison.OrdinalIgnoreCase)))
                        {
                            AvailableJavaVersions.Add(new DataDetails.Java
                            {
                                Name = javaInfo.Name,
                                Path = javaInfo.Path,
                                Version = javaInfo.Version,
                                VersionID = javaInfo.VersionID,
                                Type = javaInfo.Type,
                                Arch = javaInfo.Arch
                            });
                        }
                    }
                }

                // 自动选择最适合的 Java（如果有）
                if (IsAutoSelectJava && AvailableJavaVersions.Count > 0)
                {
                    SelectedJava = AutoSelectBestJava();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"加载 Java 版本失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 自动选择最适合的 Java 版本（优先选择 Java 17 或 21）
        /// </summary>
        private DataDetails.Java? AutoSelectBestJava()
        {
            if (AvailableJavaVersions.Count == 0) return null;

            // 优先选择 Java 21，然后是 Java 17，最后是版本最高的
            var java21 = AvailableJavaVersions
                .Where(j => j.VersionID >= 21 && j.VersionID < 22)
                .OrderByDescending(j => j.VersionID)
                .FirstOrDefault();

            if (java21 != null) return java21;

            var java17 = AvailableJavaVersions
                .Where(j => j.VersionID >= 17 && j.VersionID < 18)
                .OrderByDescending(j => j.VersionID)
                .FirstOrDefault();

            if (java17 != null) return java17;

            // 如果没有找到推荐版本，选择版本最高的
            return AvailableJavaVersions.OrderByDescending(j => j.VersionID).FirstOrDefault();
        }

        partial void OnIsAutoSelectJavaChanged(bool value)
        {
            if (value)
            {
                SelectedJava = AutoSelectBestJava();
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
            // 触发跳转请求
            OnNavigateToJavaManager?.Invoke();
        }

        /// <summary>
        /// 刷新 Java 列表（从 Java 管理页面返回时调用）
        /// </summary>
        public async Task RefreshJavaListAsync()
        {
            await LoadAvailableJavaVersionsAsync();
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
                        AllocatedMemory = currentVal;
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

                    await Dispatcher.UIThread.InvokeAsync(() =>
                    {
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