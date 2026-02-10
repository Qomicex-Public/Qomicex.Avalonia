using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Qomicex.Launcher.Services;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace Qomicex.Launcher.ViewModels
{
    public partial class GameSettingsViewModel : ViewModelBase
    {
        // Java 设置
        [ObservableProperty] private string _javaPath;

        public GameSettingsViewModel()
        {
            _javaPath = LanguageManager.Instance["Watermark_AutoDetect"];
            InitializeDownloadSources();
        }

        // 内存设置 (MB)
        [ObservableProperty] private int _maxMemory = 4096;
        [ObservableProperty] private bool _isAutoMemory = true;
        // 系统总内存 (MB)
        [ObservableProperty] private double _totalMemory = 8192;
        // 系统已使用内存 (MB)
        [ObservableProperty] private double _usedMemory = 6144;

        // 用户通过 Slider 选定的游戏分配内存 (MB)
        [ObservableProperty] private double _allocatedMemory = 2048;

        // 自动配置开关
        [ObservableProperty] private bool _isAutoConfig = true;

        // 窗口设置
        [ObservableProperty] private int _windowWidth = 854;
        [ObservableProperty] private int _windowHeight = 480;
        [ObservableProperty] private bool _isFullScreen = false;

        // 版本隔离
        [ObservableProperty] private bool _isIsolated = true;

        // 下载设置
        [ObservableProperty] private string _selectedDownloadSource = "Mojang";
        [ObservableProperty] private int _maxThreads = 64;

        public ObservableCollection<string> DownloadSources { get; } = new();

        // GridLength 用于 ColumnDefinition 宽度（三段式显示：已使用 | 游戏分配 | 剩余空白）
        public GridLength UsedMemoryGridLength => new GridLength(Math.Max(0.001, UsedMemory), GridUnitType.Star);
        public GridLength GameMemoryGridLength => new GridLength(Math.Max(0.001, AllocatedMemory), GridUnitType.Star);
        public GridLength EmptyMemoryGridLength => new GridLength(Math.Max(0.001, TotalMemory - UsedMemory - AllocatedMemory), GridUnitType.Star);

        // 显示文本
        public string MemoryInfoText => $"已使用 {UsedMemory / 1024:F1} GiB / 总内存 {TotalMemory / 1024:F1} GiB";
        public string GameAllocText => $"游戏分配 {AllocatedMemory / 1024:F1} GiB";

        private void InitializeDownloadSources()
        {
            DownloadSources.Add("Mojang");
            DownloadSources.Add("BMCLAPI");
            DownloadSources.Add("MCBBS");
        }

        [RelayCommand]
        private async Task ManageJavaAsync()
        {
            // TODO: 打开 Java 管理对话框
            await Task.CompletedTask;
        }

        [RelayCommand]
        private void ResetToDefault()
        {
            // 重置所有设置为默认值
            IsAutoConfig = true;
            IsIsolated = true;
            WindowWidth = 854;
            WindowHeight = 480;
            IsFullScreen = false;
            SelectedDownloadSource = "Mojang";
            MaxThreads = 64;
        }

        partial void OnAllocatedMemoryChanged(double value)
        {
            OnPropertyChanged(nameof(GameMemoryGridLength));
            OnPropertyChanged(nameof(EmptyMemoryGridLength));
            OnPropertyChanged(nameof(GameAllocText));
        }

        partial void OnUsedMemoryChanged(double value)
        {
            OnPropertyChanged(nameof(UsedMemoryGridLength));
            OnPropertyChanged(nameof(EmptyMemoryGridLength));
            OnPropertyChanged(nameof(MemoryInfoText));
        }

        partial void OnTotalMemoryChanged(double value)
        {
            OnPropertyChanged(nameof(UsedMemoryGridLength));
            OnPropertyChanged(nameof(GameMemoryGridLength));
            OnPropertyChanged(nameof(EmptyMemoryGridLength));
            OnPropertyChanged(nameof(MemoryInfoText));
        }
    }
}
