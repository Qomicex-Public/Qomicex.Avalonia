using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;

namespace Qomicex.Launcher.ViewModels
{
    public partial class GameSettingsViewModel : ViewModelBase
    {
        // Java 设置
        [ObservableProperty] private string _javaPath = "Auto Detect";

        // 内存设置 (MB)
        [ObservableProperty] private int _maxMemory = 4096;
        [ObservableProperty] private bool _isAutoMemory = true;
        // 系统总内存
        [ObservableProperty] private double _totalMemory = 8192;
        // 系统已使用内存
        [ObservableProperty] private double _usedMemory = 6144;

        // 用户通过 Slider 选定的游戏分配内存
        [ObservableProperty] private double _allocatedMemory = 2048;

        // 自动配置开关
        [ObservableProperty] private bool _isAutoConfig = true;

        // 窗口设置
        [ObservableProperty] private int _windowWidth = 854;
        [ObservableProperty] private int _windowHeight = 480;
        [ObservableProperty] private bool _isFullScreen = false;

        // 版本隔离
        [ObservableProperty] private bool _isIsolated = true;

        public double UsedMemoryPercent => (UsedMemory / TotalMemory) * 100;
        public double AllocatedMemoryPercent => (AllocatedMemory / TotalMemory) * 100;

        // 显示文本格式化
        public string MemoryRatioText => $"{UsedMemory / 1024:F1} GB / {TotalMemory / 1024:F1} GB";
        public string AllocatedText => $"{AllocatedMemory / 1024:F1} GB";
    }
}
