using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Qomicex.Launcher.Interfaces;
using System;
using System.Diagnostics;
using System.Reflection;
using Avalonia;
using System.Runtime.InteropServices;

namespace Qomicex.Launcher.ViewModels
{
    public partial class AboutSettingsViewModel : ViewModelBase
    {
        private readonly IToastService? _toast;

        [ObservableProperty]
        private string _appVersion = string.Empty;

        [ObservableProperty]
        private string _runtimeVersion = string.Empty;

        [ObservableProperty]
        private string _avaloniaVersion = string.Empty;

        [ObservableProperty]
        private string _buildTime = string.Empty;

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
                var assembly = Assembly.GetExecutingAssembly();
                var version = assembly.GetName().Version;
                AppVersion = version != null
                    ? $"{version.Major}.{version.Minor}.{version.Build}"
                    : "Unknown";

                RuntimeVersion = RuntimeInformation.FrameworkDescription;

                AvaloniaVersion = GetAvaloniaVersion();

                BuildTime = GetBuildTimestamp();
            }
            catch (Exception ex)
            {
                AppVersion = "Unknown";
                RuntimeVersion = "Unknown";
                AvaloniaVersion = "Unknown";
                BuildTime = "Unknown";
                _toast?.Error($"版本信息加载失败：{ex.Message}");
            }
        }

        private string GetAvaloniaVersion()
        {
            try
            {
                var avaloniaAssembly = typeof(Application).Assembly;
                var avaloniaVersion = avaloniaAssembly.GetName().Version;
                return avaloniaVersion != null
                    ? $"{avaloniaVersion.Major}.{avaloniaVersion.Minor}.{avaloniaVersion.Build}"
                    : "Unknown";
            }
            catch
            {
                return "Unknown";
            }
        }

        private string GetBuildTimestamp()
        {
            try
            {
                var attribute = Assembly.GetExecutingAssembly()
                    .GetCustomAttribute<AssemblyMetadataAttribute>();
                if (attribute != null && DateTime.TryParse(attribute.Value, out var timestamp))
                {
                    return timestamp.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                }
            }
            catch
            {
            }
            return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        // 保留原有所有RelayCommand逻辑，无修改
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
                    FileName = "https://github.com/Qomicex-Public/",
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
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://www.gnu.org/licenses/gpl-3.0.en.html",
                    UseShellExecute = true
                });
            }
            catch
            {
                _toast?.Error("无法打开链接");
            }

        }

        [RelayCommand]
        private void ReportIssue()
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://github.com/Qomicex-Public/Qomicex.Public/issues",
                    UseShellExecute = true
                });
            }
            catch
            {
                _toast?.Error("无法打开链接");
            }
        }

        [RelayCommand]
        private void OpenContributorLink(string? url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                _toast?.Error("无法打开链接");
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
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
