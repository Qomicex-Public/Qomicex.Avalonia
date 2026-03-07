using Avalonia.Controls.Notifications;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Qomicex.Launcher.Interfaces;
using Qomicex.Launcher.Services;
using Qomicex.Launcher.Models;
using Qomicex.Launcher.Models.Config;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Qomicex.Core.Modules.Helpers;

namespace Qomicex.Launcher.ViewModels
{
    public partial class HomeViewModel : PageViewModelBase
    {
        private readonly IToastService? _toast;
        private readonly IConfigurationService _configurationService;
        private readonly RunningInstanceManager _runningInstanceManager;
        private readonly AccountService _accountService;

        private const string LAUNCHER_CONFIG_KEY = "LauncherConfig";
        private const string INSTANCE_METADATA_KEY = "InstanceMetadata";

        [ObservableProperty]
        private string _welcomeText = string.Empty;

        [ObservableProperty]
        private string _greeting = string.Empty;

        [ObservableProperty]
        private int _totalInstances;

        [ObservableProperty]
        private string _totalPlayTime = "0";

        [ObservableProperty]
        private int _runningCount;

        [ObservableProperty]
        private string _javaVersion = "-";

        [ObservableProperty]
        private string _userName = LanguageManager.Instance["User_DefaultName"];

        [ObservableProperty]
        private InstanceModel? _pinnedInstance;

        [ObservableProperty]
        private bool _hasPinnedInstance;

        [ObservableProperty]
        private string _todayPlayTime = "0";

        [ObservableProperty]
        private string _lastPlayedText = "-";

        [ObservableProperty]
        private string _pinnedVersion = "-";

        [ObservableProperty]
        private string _pinnedPlayTime = "0";

        [ObservableProperty]
        private int _modCount;

        public ObservableCollection<InstanceModel> RecentInstances { get; } = [];

        public HomeViewModel(
            IToastService toast,
            IConfigurationService configurationService,
            RunningInstanceManager runningInstanceManager,
            AccountService accountService)
        {
            _toast = toast;
            _configurationService = configurationService;
            _runningInstanceManager = runningInstanceManager;
            _accountService = accountService;

            UpdateGreeting();
            LoadData();

            _runningInstanceManager.InstanceStarted += OnInstanceStateChanged;
            _runningInstanceManager.InstanceStopped += OnInstanceStateChanged;

            // 订阅固定实例变更事件
            EventBus.Instance.SubscribeToPinnedInstanceChanged(OnPinnedInstanceChanged);
            
            // 订阅实例停止事件（刷新游玩时长）
            EventBus.Instance.SubscribeToInstanceStopped(OnInstanceStopped);
        }

        private void OnPinnedInstanceChanged(PinnedInstanceChangedMessage message)
        {
            LoadData();
        }

        private void OnInstanceStopped(InstanceStoppedMessage message)
        {
            LoadData();
        }

        private void OnInstanceStateChanged(object? sender, Models.RunningInstanceInfo info)
        {
            RunningCount = _runningInstanceManager.RunningCount;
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
            LoadPinnedInstance();
            LoadStatistics();
            UpdateUserName();
            UpdateJavaVersion();
            RunningCount = _runningInstanceManager.RunningCount;
        }

        private void LoadPinnedInstance()
        {
            var config = _configurationService.Load<LauncherConfig>(LAUNCHER_CONFIG_KEY);
            var pinnedId = config?.PinnedInstanceId;

            if (string.IsNullOrEmpty(pinnedId))
            {
                PinnedInstance = null;
                HasPinnedInstance = false;
                return;
            }

            var metadataList = _configurationService.Load<System.Collections.Generic.List<InstanceMetadata>>(INSTANCE_METADATA_KEY);
            if (metadataList == null)
            {
                PinnedInstance = null;
                HasPinnedInstance = false;
                return;
            }

            var pinnedMetadata = metadataList.FirstOrDefault(m => $"{m.GameDir}::{m.InstanceId}" == pinnedId);
            if (pinnedMetadata == null)
            {
                PinnedInstance = null;
                HasPinnedInstance = false;
                return;
            }

            var config2 = _configurationService.Load<LauncherConfig>(LAUNCHER_CONFIG_KEY);
            var gameDir = config2?.GameDirectories?.FirstOrDefault(d => d.IsEnabled)?.Path;

            if (string.IsNullOrEmpty(gameDir))
            {
                gameDir = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), ".minecraft");
            }

            var versionDir = System.IO.Path.Combine(gameDir, "versions", pinnedMetadata.InstanceId);

            PinnedInstance = new InstanceModel
            {
                Name = pinnedMetadata.InstanceId,
                VersionId = pinnedMetadata.InstanceId,
                GameDir = pinnedMetadata.GameDir,
                VersionDir = versionDir,
                Metadata = pinnedMetadata,
                State = "Available",
                StateDescription = "正常"
            };

            HasPinnedInstance = true;
            PinnedVersion = PinnedInstance.GetVanillaVersion();
            PinnedPlayTime = FormatPlayTime(pinnedMetadata.TotalPlayTimeSeconds);
            LastPlayedText = FormatLastPlayed(pinnedMetadata.LastPlayedTime);
            ModCount = EstimateModCount(versionDir);
        }

        private int EstimateModCount(string versionDir)
        {
            try
            {
                var modsDir = System.IO.Path.Combine(versionDir, "mods");
                if (System.IO.Directory.Exists(modsDir))
                {
                    return System.IO.Directory.GetFiles(modsDir, "*.jar").Length;
                }
            }
            catch { }
            return 0;
        }

        private void LoadStatistics()
        {
            var metadataList = _configurationService.Load<System.Collections.Generic.List<InstanceMetadata>>(INSTANCE_METADATA_KEY);
            if (metadataList == null || metadataList.Count == 0)
            {
                TotalInstances = 0;
                TotalPlayTime = "0";
                TodayPlayTime = "0";
                return;
            }

            TotalInstances = metadataList.Count;

            double totalSeconds = metadataList.Sum(m => m.TotalPlayTimeSeconds);
            TotalPlayTime = FormatPlayTime(totalSeconds);

            // 正确计算今日游玩时长：累加所有实例的今日游玩时长
            double todaySeconds = metadataList.Sum(m => m.GetTodayPlayTimeSeconds());
            TodayPlayTime = FormatPlayTime(todaySeconds);
        }

        private string FormatPlayTime(double seconds)
        {
            if (seconds <= 0) return "0";

            var timeSpan = TimeSpan.FromSeconds(seconds);
            if (timeSpan.TotalHours >= 1)
            {
                return $"{timeSpan.TotalHours:F1}";
            }
            else if (timeSpan.TotalMinutes >= 1)
            {
                return $"{timeSpan.TotalMinutes:F0}";
            }
            else
            {
                return $"{timeSpan.TotalSeconds:F0}";
            }
        }

        private string FormatLastPlayed(DateTime lastPlayed)
        {
            if (lastPlayed == DateTime.MinValue)
                return LanguageManager.Instance["Unit_NeverPlayed"];

            var today = DateTime.Today;
            if (lastPlayed.Date == today)
            {
                return LanguageManager.Instance["Instance_LastPlayed_Today"];
            }
            else if (lastPlayed.Date == today.AddDays(-1))
            {
                return LanguageManager.Instance["Instance_LastPlayed_Yesterday"];
            }
            else
            {
                return lastPlayed.ToString("yyyy-MM-dd");
            }
        }

        private void UpdateUserName()
        {
            var account = _accountService.SelectedAccount;
            if (account != null && !string.IsNullOrEmpty(account.Username))
            {
                UserName = account.Username;
            }
            else
            {
                UserName = LanguageManager.Instance["User_DefaultName"];
            }
            WelcomeText = $"{Greeting}，{UserName}";
        }

        private void UpdateJavaVersion()
        {
            try
            {
                var javaList = _configurationService.Load<System.Collections.Generic.List<JavaHelper.JavaInfoExtended>>("JavaList");
                if (javaList != null && javaList.Count > 0)
                {
                    var latest = javaList.OrderByDescending(j => j.VersionID).FirstOrDefault();
                    if (latest != null)
                    {
                        JavaVersion = latest.Version ?? "-";
                    }
                }
                else
                {
                    var systemJavas = JavaHelper.SearchJava();
                    if (systemJavas.Count > 0)
                    {
                        var latest = systemJavas.OrderByDescending(j => j.VersionID).FirstOrDefault();
                        JavaVersion = latest?.Version ?? "-";
                    }
                }
            }
            catch
            {
                JavaVersion = "-";
            }
        }

        [RelayCommand]
        private void QuickLaunch()
        {
            if (PinnedInstance != null)
            {
                // 直接启动固定实例，不跳转页面
                EventBus.Instance.PublishLaunchInstance(PinnedInstance.GetUniqueId());
                _toast?.Info($"正在启动 {PinnedInstance.Name}...");
            }
            else
            {
                _toast?.Info("请先在实例管理中固定一个实例");
            }
        }

        [RelayCommand]
        private void NewInstance()
        {
            NavigationService.Instance.NavigateToInstances();
            _toast?.Info("请在实例页面创建新实例");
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
                // 导航到实例页面并启动
                NavigationService.Instance.NavigateToInstances();
                // 发布事件通知实例页面启动
                EventBus.Instance.PublishLaunchInstance(instance.GetUniqueId());
            }
        }

        [RelayCommand]
        private void GoToInstances()
        {
            NavigationService.Instance.NavigateToInstances();
        }

        public void Refresh()
        {
            UpdateGreeting();
            LoadData();
        }
    }
}
