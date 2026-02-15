using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Qomicex.Launcher.Models;
using System.Threading.Tasks;

namespace Qomicex.Launcher.ViewModels.Dialogs
{
    /// <summary>
    /// 实例设置对话框 ViewModel
    /// </summary>
    public partial class InstanceSettingsDialogViewModel : DialogBaseViewModel
    {
        private readonly InstanceModel _instance;

        [ObservableProperty]
        private string _instanceName = string.Empty;

        [ObservableProperty]
        private string _jvmArguments = string.Empty;

        [ObservableProperty]
        private string _maxMemory = "2048";

        [ObservableProperty]
        private string _windowWidth = "854";

        [ObservableProperty]
        private string _windowHeight = "480";

        [ObservableProperty]
        private bool _fullScreen = false;

        [ObservableProperty]
        private bool _enableOptimization = true;

        [ObservableProperty]
        private string _javaPath = string.Empty;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        [ObservableProperty]
        private bool _canConfirm = true;

        public InstanceSettingsDialogViewModel(InstanceModel instance)
        {
            _instance = instance;
            
            // 加载现有设置
            InstanceName = instance.Name;
            
            // TODO: 从配置加载其他设置
            // 这里可以从 instance.Metadata 或其他配置中读取
        }

        partial void OnMaxMemoryChanged(string value)
        {
            Validate();
        }

        partial void OnWindowWidthChanged(string value)
        {
            Validate();
        }

        partial void OnWindowHeightChanged(string value)
        {
            Validate();
        }

        private void Validate()
        {
            if (string.IsNullOrWhiteSpace(InstanceName))
            {
                ErrorMessage = "实例名称不能为空";
                CanConfirm = false;
                return;
            }

            if (!int.TryParse(MaxMemory, out int memory) || memory < 512)
            {
                ErrorMessage = "内存设置无效（最小 512MB）";
                CanConfirm = false;
                return;
            }

            if (!int.TryParse(WindowWidth, out int width) || width < 640)
            {
                ErrorMessage = "窗口宽度无效（最小 640）";
                CanConfirm = false;
                return;
            }

            if (!int.TryParse(WindowHeight, out int height) || height < 480)
            {
                ErrorMessage = "窗口高度无效（最小 480）";
                CanConfirm = false;
                return;
            }

            ErrorMessage = string.Empty;
            CanConfirm = true;
        }

        [RelayCommand]
        private async Task BrowseJavaAsync()
        {
            // TODO: 打开 Java 选择对话框
            await Task.CompletedTask;
        }

        [RelayCommand]
        private void ResetToDefault()
        {
            MaxMemory = "2048";
            WindowWidth = "854";
            WindowHeight = "480";
            FullScreen = false;
            EnableOptimization = true;
            JvmArguments = string.Empty;
        }
    }
}
