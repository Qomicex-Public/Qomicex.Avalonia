using Avalonia.Controls.Notifications;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Qomicex.Launcher.Interfaces;
using Qomicex.Launcher.Services;
using Qomicex.Launcher.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace Qomicex.Launcher.ViewModels
{
    public partial class HomeViewModel : PageViewModelBase
    {
        private readonly IToastService? _toast;

        [ObservableProperty]
        private string _welcomeText = string.Empty;

        [ObservableProperty]
        private string _greeting = string.Empty;

        [ObservableProperty]
        private int _totalInstances;

        [ObservableProperty]
        private string _totalPlayTime = "0 " + LanguageManager.Instance["Home_Hours"];

        [ObservableProperty]
        private int _runningCount;

        [ObservableProperty]
        private string _javaVersion = "-";

        [ObservableProperty]
        private string _userName = LanguageManager.Instance["User_DefaultName"];

        public ObservableCollection<InstanceModel> RecentInstances { get; } = [];

        public HomeViewModel(IToastService toast)
        {
            _toast = toast;
            UpdateGreeting();
            LoadData();
        }

        private void UpdateGreeting()
        {
            var hour = DateTime.Now.Hour;
            var greetingKey = hour switch
            {
                >= 5 and < 12 => "Home_GoodMorning",
                >= 12 and < 18 => "Home_GoodAfternoon",
                _ => "Home_GoodEvening"
            };
            Greeting = LanguageManager.Instance[greetingKey];
            WelcomeText = $"{Greeting}，{UserName}";
        }

        private void LoadData()
        {
            TotalInstances = 5;
            TotalPlayTime = "128 " + LanguageManager.Instance["Home_Hours"];
            RunningCount = 1;
            JavaVersion = "21.0.2";
        }

        [RelayCommand]
        private void QuickLaunch()
        {
            _toast?.Success("快速启动功能开发中...");
        }

        [RelayCommand]
        private void NewInstance()
        {
            _toast?.Info("新建实例功能开发中...");
        }

        [RelayCommand]
        private void DownloadMods()
        {
            _toast?.Info("下载模组功能开发中...");
        }

        [RelayCommand]
        private void OpenSettings()
        {
            _toast?.Info("打开设置功能开发中...");
        }

        [RelayCommand]
        private void LaunchInstance(InstanceModel? instance)
        {
            if (instance != null)
            {
                _toast?.Success($"启动实例: {instance.Name}");
            }
        }

        public void Refresh()
        {
            UpdateGreeting();
            LoadData();
        }
    }
}
