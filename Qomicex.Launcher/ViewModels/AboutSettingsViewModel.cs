using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Qomicex.Launcher.Interfaces;
using System.Diagnostics;
using System.Reflection;

namespace Qomicex.Launcher.ViewModels
{
    public partial class AboutSettingsViewModel : ViewModelBase
    {
        private readonly IToastService? _toast;

        [ObservableProperty]
        private string _appVersion = "1.0.0";

        [ObservableProperty]
        private string _runtimeVersion = System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription;

        [ObservableProperty]
        private string _avaloniaVersion = "11.3.11";

        [ObservableProperty]
        private string _buildTime = "2025-02-21";

        [ObservableProperty]
        private bool _isLatestVersion = true;

        public AboutSettingsViewModel(IToastService toast)
        {
            _toast = toast;
            LoadVersionInfo();
        }

        private void LoadVersionInfo()
        {
            try
            {
                var version = Assembly.GetExecutingAssembly().GetName().Version;
                if (version != null)
                {
                    AppVersion = $"{version.Major}.{version.Minor}.{version.Build}";
                }
            }
            catch
            {
            }
        }

        [RelayCommand]
        private void CheckUpdate()
        {
            _toast?.Info("检查更新功能开发中...");
        }

        [RelayCommand]
        private void OpenGitHub()
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://github.com/qomicex/qomicex-launcher",
                    UseShellExecute = true
                });
            }
            catch
            {
                _toast?.Error("无法打开链接");
            }
        }

        [RelayCommand]
        private void ViewLicense()
        {
            _toast?.Info("查看许可证功能开发中...");
        }

        [RelayCommand]
        private void ReportIssue()
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://github.com/qomicex/qomicex-launcher/issues",
                    UseShellExecute = true
                });
            }
            catch
            {
                _toast?.Error("无法打开链接");
            }
        }
    }
}
