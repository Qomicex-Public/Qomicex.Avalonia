using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Newtonsoft.Json.Linq;
using Qomicex.Core.Modules.Helpers;
using Qomicex.Core.Modules.Helpers.LogAnalysis.Models;
using Qomicex.Launcher.Helpers;
using Qomicex.Launcher.Interfaces;
using Qomicex.Launcher.Models;
using Qomicex.Launcher.Models.Config;
using Qomicex.Launcher.Services;
using Qomicex.Launcher.ViewModels.Dialogs;
using Qomicex.Launcher.Views.Dialogs;
using static Qomicex.Launcher.Services.LanguageManager;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Ursa.Controls;
using static Qomicex.Core.DataModules;

namespace Qomicex.Launcher.ViewModels
{
    public partial class InstancesViewModel : PageViewModelBase
    {
        private readonly IConfigurationService _configurationService;
        private readonly IFileSelectionService _fileSelectionService;
        private readonly IToastService? _toast;
        private readonly RunningInstanceManager _runningInstanceManager;
        private readonly GeneralHelper _helper;
        private readonly AccountService _accountService;
        private Dictionary<string, InstanceMetadata> _instanceMetadataCache = new();
        private LaunchHelper? _currentLauncher;

        // 配置键常量
        private const string LAUNCHER_CONFIG_KEY = "LauncherConfig";
        private const string INSTANCE_METADATA_KEY = "InstanceMetadata";
        private const string JAVA_LIST_KEY = "JavaList";

        [ObservableProperty]
        private ObservableCollection<InstanceModel> _instances = new();

        [ObservableProperty]
        private ObservableCollection<InstanceModel> _filteredInstances = new();

        [ObservableProperty]
        private ObservableCollection<GameDirectory> _gameDirectories = new();

        [ObservableProperty]
        private GameDirectory? _selectedDirectory;

        [ObservableProperty]
        private string _searchText = string.Empty;

        [ObservableProperty]
        private bool _isLoading;

        [ObservableProperty]
        private string _statusMessage = "就绪";

        [ObservableProperty]
        private int _instanceCount;

        [ObservableProperty]
        private InstanceModel? _selectedInstance;

        /// <summary>
        /// 运行中的实例列表
        /// </summary>
        public ObservableCollection<RunningInstanceInfo> RunningInstances => _runningInstanceManager.Instances;

        /// <summary>
        /// 是否有实例在运行
        /// </summary>
        public bool HasRunningInstances => _runningInstanceManager.HasRunningInstances;

        /// <summary>
        /// 运行中实例数量
        /// </summary>
        public int RunningCount => _runningInstanceManager.RunningCount;

        /// <summary>
        /// 运行中实例数量的本地化文本
        /// </summary>
        public string RunningCountText => string.Format(LanguageManager.Instance["Instances_RunningCount"], RunningCount);

        public InstancesViewModel(
            IConfigurationService configurationService,
            IFileSelectionService fileSelectionService,
            IToastService toast,
            RunningInstanceManager runningInstanceManager,
            AccountService accountService)
        {
            _configurationService = configurationService;
            _fileSelectionService = fileSelectionService;
            _toast = toast;
            _runningInstanceManager = runningInstanceManager;
            _accountService = accountService;
            _helper = new GeneralHelper();

            // 订阅运行实例事件
            _runningInstanceManager.InstanceStateChanged += OnInstanceStateChanged;
            _runningInstanceManager.InstanceStarted += OnInstanceStarted;
            _runningInstanceManager.InstanceStopped += OnInstanceStopped;
            _runningInstanceManager.InstanceDurationUpdated += OnInstanceDurationUpdated;

            // 加载实例元数据
            LoadInstanceMetadata();

            // 初始化游戏目录列表
            InitializeGameDirectories();

            // 加载实例列表
            _ = LoadInstancesAsync();

            // 订阅启动实例消息（从首页导航过来时启动）
            EventBus.Instance.SubscribeToLaunchInstance(OnLaunchInstanceMessage);
        }

        private async void OnLaunchInstanceMessage(LaunchInstanceMessage message)
        {
            var instance = Instances.FirstOrDefault(i => i.GetUniqueId() == message.InstanceId);
            if (instance != null && instance.CanLaunch)
            {
                await LaunchInstanceAsync(instance);
            }
        }

        /// <summary>
        /// 实例状态变化处理
        /// </summary>
        private void OnInstanceStateChanged(object? sender, RunningInstanceInfo info)
        {
            var instance = Instances.FirstOrDefault(i => i.GetUniqueId() == info.InstanceId);
            if (instance != null)
            {
                instance.RunningState = info.State;
                instance.RunningStateDescription = info.StateDescription;
                instance.RunningDurationText = info.RunningDurationText;
                instance.RunningProcessId = info.ProcessId;
            }

            OnPropertyChanged(nameof(HasRunningInstances));
            OnPropertyChanged(nameof(RunningCount));
            OnPropertyChanged(nameof(RunningCountText));
        }

        /// <summary>
        /// 实例启动处理
        /// </summary>
        private void OnInstanceStarted(object? sender, RunningInstanceInfo info)
        {
            var instance = Instances.FirstOrDefault(i => i.GetUniqueId() == info.InstanceId);
            if (instance != null)
            {
                instance.RunningState = info.State;
                instance.RunningStateDescription = info.StateDescription;
            }

            StatusMessage = $"{info.InstanceName} 正在启动...";
            OnPropertyChanged(nameof(HasRunningInstances));
            OnPropertyChanged(nameof(RunningCount));
            OnPropertyChanged(nameof(RunningCountText));
        }

        /// <summary>
        /// 实例停止处理
        /// </summary>
        private void OnInstanceStopped(object? sender, RunningInstanceInfo info)
        {
            var instance = Instances.FirstOrDefault(i => i.GetUniqueId() == info.InstanceId);
            if (instance != null)
            {
                instance.RunningState = info.State;
                instance.RunningStateDescription = info.StateDescription;

                // 更新游戏时长
                if (info.State != InstanceRunningState.Crashed)
                {
                    var duration = info.RunningDuration.TotalSeconds;
                    UpdatePlayTime(instance, duration);

                    // 发布实例停止消息，通知主页刷新
                    EventBus.Instance.PublishInstanceStopped(instance.GetUniqueId(), duration);
                }
            }

            StatusMessage = $"{info.InstanceName} {info.StateDescription}";
            OnPropertyChanged(nameof(HasRunningInstances));
            OnPropertyChanged(nameof(RunningCount));
            OnPropertyChanged(nameof(RunningCountText));
        }

        private void OnInstanceDurationUpdated(object? sender, RunningInstanceInfo info)
        {
            var instance = Instances.FirstOrDefault(i => i.GetUniqueId() == info.InstanceId);
            if (instance != null)
            {
                instance.RunningDurationText = info.RunningDurationText;
            }
        }

        /// <summary>
        /// 加载启动器配置
        /// </summary>
        private LauncherConfig LoadLauncherConfig()
        {
            var defaultAccount = _accountService.SelectedAccount;
            return _configurationService.Load<LauncherConfig>(LAUNCHER_CONFIG_KEY) ?? new LauncherConfig();
        }

        /// <summary>
        /// 保存启动器配置
        /// </summary>
        private void SaveLauncherConfig(LauncherConfig config)
        {
            _configurationService.Save(config, LAUNCHER_CONFIG_KEY);
        }

        /// <summary>
        /// 加载实例元数据配置
        /// </summary>
        private void LoadInstanceMetadata()
        {
            var metadataList = _configurationService.Load<List<InstanceMetadata>>(INSTANCE_METADATA_KEY);
            _instanceMetadataCache = metadataList?.ToDictionary(m => $"{m.GameDir}::{m.InstanceId}", m => m)
                ?? new Dictionary<string, InstanceMetadata>();
        }

        /// <summary>
        /// 保存实例元数据配置
        /// </summary>
        private void SaveInstanceMetadata()
        {
            var metadataList = _instanceMetadataCache.Values.ToList();
            _configurationService.Save(metadataList, INSTANCE_METADATA_KEY);
        }

        /// <summary>
        /// 获取实例的元数据
        /// </summary>
        private InstanceMetadata GetOrCreateMetadata(string gameDir, string instanceId)
        {
            var key = $"{gameDir}::{instanceId}";
            if (!_instanceMetadataCache.TryGetValue(key, out var metadata))
            {
                metadata = new InstanceMetadata
                {
                    InstanceId = instanceId,
                    GameDir = gameDir,
                    CreatedTime = DateTime.Now
                };
                _instanceMetadataCache[key] = metadata;
            }
            return metadata;
        }

        /// <summary>
        /// 更新实例的游戏时长
        /// </summary>
        public void UpdatePlayTime(InstanceModel instance, double seconds)
        {
            var metadata = GetOrCreateMetadata(instance.GameDir, instance.VersionId);
            metadata.AddTodayPlayTime(seconds);
            SaveInstanceMetadata();
        }

        /// <summary>
        /// 记录实例启动
        /// </summary>
        public void RecordInstanceLaunch(InstanceModel instance)
        {
            var metadata = GetOrCreateMetadata(instance.GameDir, instance.VersionId);
            metadata.RecordLaunch();
            SaveInstanceMetadata();

            // 更新 UI
            instance.Metadata = metadata;
        }

        /// <summary>
        /// 初始化游戏目录列表
        /// </summary>
        private void InitializeGameDirectories()
        {
            var config = LoadLauncherConfig();

            // 如果配置为空，添加默认目录
            if (config.GameDirectories == null || config.GameDirectories.Count == 0)
            {
                var defaultDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), ".minecraft");
                config.GameDirectories = new List<GameDirectory>
                {
                    new GameDirectory
                    {
                        Name = "启动器目录",
                        Path = defaultDir,
                        IsEnabled = true,
                        IsDefault = true,
                        Order = 0
                    }
                };
                config.SelectedDirectoryIndex = 0;
                SaveLauncherConfig(config);
            }

            // 初始化没有 Order 的目录（向后兼容）
            for (int i = 0; i < config.GameDirectories.Count; i++)
            {
                if (config.GameDirectories[i].Order == 0 && i > 0)
                {
                    config.GameDirectories[i].Order = i;
                }
            }

            GameDirectories.Clear();
            // 按 Order 排序后加载所有目录
            var sortedDirs = config.GameDirectories.OrderBy(d => d.Order).ToList();
            foreach (var dir in sortedDirs)
            {
                GameDirectories.Add(dir);
            }

            // 设置选中的目录（优先选择启用的目录）
            var enabledDirs = GameDirectories.Where(d => d.IsEnabled).ToList();
            if (enabledDirs.Count > 0)
            {
                if (config.SelectedDirectoryIndex >= 0 && config.SelectedDirectoryIndex < enabledDirs.Count)
                {
                    SelectedDirectory = enabledDirs[config.SelectedDirectoryIndex];
                }
                else
                {
                    // 优先选择默认目录
                    SelectedDirectory = enabledDirs.FirstOrDefault(d => d.IsDefault) ?? enabledDirs[0];
                    config.SelectedDirectoryIndex = enabledDirs.IndexOf(SelectedDirectory);
                    SaveLauncherConfig(config);
                }
            }
        }

        partial void OnSelectedDirectoryChanged(GameDirectory? value)
        {
            if (value != null)
            {
                var config = LoadLauncherConfig();
                config.SelectedDirectoryIndex = GameDirectories.IndexOf(value);
                SaveLauncherConfig(config);
                _ = LoadInstancesAsync();
            }
        }

        /// <summary>
        /// 加载所有实例 - 使用 Core 的 GeneralHelper.SearchVersions
        /// </summary>
        [RelayCommand]
        private async Task LoadInstancesAsync()
        {
            if (IsLoading) return;

            IsLoading = true;
            StatusMessage = "正在扫描实例...";

            try
            {
                string currentGameDir = SelectedDirectory?.Path
                    ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), ".minecraft");

                await Task.Run(() =>
                {
                    // 使用 Core 的 SearchVersions 获取完整的版本信息
                    var versions = _helper.SearchVersions(currentGameDir);
                    var instanceList = new List<InstanceModel>();

                    foreach (var version in versions)
                    {
                        try
                        {
                            var instance = ParseInstance(version);
                            if (instance != null)
                            {
                                instanceList.Add(instance);
                            }
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine($"解析实例 {version.Name} 失败: {ex.Message}");
                        }
                    }

                    // 按最后游玩时间排序
                    instanceList = instanceList.OrderByDescending(i => i.LastPlayed).ToList();

                    // 更新 UI
                    Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
                    {
                        Instances.Clear();
                        foreach (var instance in instanceList)
                        {
                            Instances.Add(instance);
                        }
                        ApplyFilter();
                        InstanceCount = Instances.Count;
                        StatusMessage = $"已加载 {Instances.Count} 个实例";
                    });
                });
            }
            catch (Exception ex)
            {
                StatusMessage = $"加载失败: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        /// <summary>
        /// 解析单个实例信息 - 使用 DataDetails.Version
        /// </summary>
        private InstanceModel? ParseInstance(DataDetails.Version version)
        {
            string gameDir = version.GameDir;
            string versionDir = version.VersionDir;
            string jsonPath = Path.Combine(versionDir, $"{version.Name}.json");

            if (!File.Exists(jsonPath))
                return null;

            // 使用 Core 的状态检查
            var state = _helper.CheckVersionAvailablity(gameDir, version.Name);
            var loaderTypes = _helper.GetModLoaderType(version.Name, gameDir);

            // 解析版本 JSON 获取更多信息
            string? mcVersion = null;
            try
            {
                var jsonContent = File.ReadAllText(jsonPath);
                var data = JObject.Parse(jsonContent);
                mcVersion = data["id"]?.ToString() ?? version.Name;

                // 如果有 inheritsFrom，获取基础版本
                if (data.TryGetValue("inheritsFrom", out var inheritsFrom))
                {
                    var baseVersion = inheritsFrom.ToString();
                    if (!string.IsNullOrEmpty(baseVersion) && mcVersion == version.Name)
                    {
                        mcVersion = baseVersion;
                    }
                }
            }
            catch
            {
                mcVersion = version.Name;
            }

            var instance = new InstanceModel
            {
                Name = version.Name,
                Version = mcVersion,
                VersionId = version.Name,
                GameDir = gameDir,
                VersionDir = versionDir,
                State = state.Name,
                StateDescription = state.Describe,
                Tags = new List<InstanceTag>()
            };

            // 尝试从 version.json 获取真正的 Minecraft 版本
            string? realMcVersion = null;
            try
            {
                var jsonContent = File.ReadAllText(jsonPath);
                var data = JObject.Parse(jsonContent);
                if (data.TryGetValue("clientVersion", out var clientVersion))
                {
                    realMcVersion = clientVersion?.ToString();
                }
            }
            catch
            {
            }

            // 添加游戏版本标签
            var versionText = realMcVersion ?? instance.GetVanillaVersion();
            instance.Tags.Add(new InstanceTag
            {
                Text = versionText,
                Type = InstanceTagType.Version
            });

            // 解析加载器类型
            if (loaderTypes.Count > 0)
            {
                foreach (var loaderType in loaderTypes)
                {
                    // 添加加载器标签（排除 OptiFine 主标签）
                    if (loaderType.Type != "OptiFine")
                    {
                        var loaderTag = string.IsNullOrEmpty(loaderType.Version)
                            ? loaderType.Type
                            : $"{loaderType.Type} {loaderType.Version}";
                        instance.Tags.Add(new InstanceTag
                        {
                            Text = loaderTag,
                            Type = InstanceTagType.Loader
                        });
                    }
                }

                // 保留第一个作为主加载器（可选）
                //instance.LoaderType = loaderTypes[0].Type;
                //instance.LoaderVersion = loaderTypes[0].Version;
            }

            // 只有当有其他加载器（Forge/Fabric/Quilt）同时存在 OptiFine 时，才添加额外的 OptiFine 标签
            var hasOptiFine = loaderTypes.Any(t => t.Type.Contains("OptiFine"));
            var hasOtherLoader = loaderTypes.Any(t => t.Type.Contains("Forge") || t.Type.Contains("Fabric") || t.Type.Contains("Quilt"));
            if (hasOptiFine && hasOtherLoader)
            {
                var optifineType = loaderTypes.FirstOrDefault(t => t.Type.Contains("OptiFine"));
                if (!string.IsNullOrEmpty(optifineType.Type))
                {
                    var optifineTag = string.IsNullOrEmpty(optifineType.Version)
                        ? optifineType.Type
                        : $"{optifineType.Type} {optifineType.Version}";
                    instance.Tags.Add(new InstanceTag
                    {
                        Text = optifineTag,
                        Type = InstanceTagType.Extra
                    });
                }
            }


            // 加载实例元数据（从启动器配置）
            var metadata = GetOrCreateMetadata(gameDir, version.Name);
            instance.Metadata = metadata;

            return instance;
        }

        /// <summary>
        /// 应用搜索过滤
        /// </summary>
        partial void OnSearchTextChanged(string value)
        {
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                FilteredInstances = new ObservableCollection<InstanceModel>(Instances);
            }
            else
            {
                var filtered = Instances.Where(i =>
                    i.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    i.VersionId.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    i.LoaderType.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                ).ToList();
                FilteredInstances = new ObservableCollection<InstanceModel>(filtered);
            }
        }

        /// <summary>
        /// 启动实例 - 使用多实例管理器支持同时运行多个实例
        /// </summary>
        [RelayCommand(CanExecute = nameof(CanLaunchInstance))]
        private async Task LaunchInstanceAsync(InstanceModel? instance)
        {
            if (instance == null) return;

            // 状态检查
            if (instance.State != "Available")
            {
                StatusMessage = $"实例状态异常: {instance.StateDescription}";
                return;
            }

            string instanceId = instance.GetUniqueId();
            StatusMessage = $"正在准备启动 {instance.Name}...";

            try
            {
                string gameDir = SelectedDirectory?.Path
                    ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), ".minecraft");

                // 在管理器中注册本次运行（获取 SessionId 以支持同实例多开）
                var runningInfo = _runningInstanceManager.RegisterInstance(
                    instanceId,
                    instance.Name,
                    gameDir,
                    instance.VersionDir);

                string sessionId = runningInfo.SessionId ?? instanceId;

                await Task.Run(() =>
                {
                    var javaConfig = GetJavaConfiguration(instance, gameDir);
                    var gameSettings = GetGameSettings(instance);

                    var param = new Core.Modules.Launcher.Launcher.LauncherParam
                    {
                        GameDir = gameDir,
                        Version = instance.VersionId,
                        Java = javaConfig ?? new DataDetails.Java(),
                        MaxMemory = gameSettings.MaxMemory,
                        Width = gameSettings.Width,
                        Height = gameSettings.Height,
                        FullScreen = gameSettings.FullScreen,
                        Account = gameSettings.Account,
                        DevideVersion = gameSettings.EnableVersionIsolation
                    };

                    _currentLauncher = new LaunchHelper();

                    _currentLauncher.OnOutput += (output) => _runningInstanceManager.LogOutput(sessionId, output);
                    _currentLauncher.OnExited += (exitCode) => _runningInstanceManager.MarkInstanceExited(sessionId, exitCode);

                    _currentLauncher.OnCrashDetected += (crashInfo) =>
                    {
                        _runningInstanceManager.ReportCrash(sessionId, crashInfo);

                        Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(async () =>
                        {
                            StatusMessage = $"{instance.Name} 检测到崩溃";

                            //上传崩溃日志
                            var url = CrashUploadHeler.UploadLog(crashInfo);
                            byte[] qrCode = Array.Empty<byte>();
                            if (!string.IsNullOrEmpty(url))
                            {
                                qrCode = CrashUploadHeler.CreateURLQRCode(url);
                            }

                            //分析崩溃日志
                            var analysisResult = LogAnalysisResult.Failure(
                                Path.Combine(gameDir, "crash-reports"),
                                crashInfo);

                            var crashVm = new CrashAnalysisDialogViewModel(analysisResult, url, qrCode)
                            {
                                GameDirectory = gameDir,
                                VersionId = instance.VersionId,
                                LaunchArguments = "参数导出暂未实现"
                            };

                            await ShowCrashAnalysisDialogAsync(crashVm);
                        });
                    };

                    _currentLauncher.OnCrashAnalyzed += (analysisResult) =>
                    {
                        _runningInstanceManager.ReportCrash(sessionId, analysisResult.ErrorMessage);

                        Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(async () =>
                        {
                            StatusMessage = $"{instance.Name} 检测到崩溃";

                            //上传崩溃日志
                            var url = CrashUploadHeler.UploadLog(analysisResult.ErrorMessage ?? "崩溃详情未知");
                            byte[] qrCode = Array.Empty<byte>();
                            Debug.WriteLine($"URL:{url}");
                            if (!string.IsNullOrEmpty(url))
                            {
                                qrCode = CrashUploadHeler.CreateURLQRCode(url);
                            }

                            var crashVm = new CrashAnalysisDialogViewModel(analysisResult, url, qrCode)
                            {
                                GameDirectory = gameDir,
                                VersionId = instance.VersionId,
                                LaunchArguments = "参数导出暂未实现"
                            };

                            await ShowCrashAnalysisDialogAsync(crashVm);
                        });
                    };

                    bool success = _currentLauncher.Launch(param, "Qomicex");

                    if (success)
                    {
                        // 获取进程对象用于管理界面强制结束
                        var process = _currentLauncher.GetType()
                            .GetField("_process", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                            ?.GetValue(_currentLauncher) as System.Diagnostics.Process;

                        _runningInstanceManager.SetInstanceProcess(sessionId, process);
                        _runningInstanceManager.SetLaunchHelper(sessionId, _currentLauncher);
                        _runningInstanceManager.UpdateInstanceState(sessionId, InstanceRunningState.Running, "运行中");

                        Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
                        {
                            RecordInstanceLaunch(instance);
                            StatusMessage = $"{instance.Name} 启动成功";
                        });
                    }
                });
            }
            catch (Exception ex)
            {
                StatusMessage = $"启动失败: {ex.Message}";
                _toast?.Error($"启动失败: {ex.Message}");
            }
        }
        /// <summary>
        /// 检查是否可以启动实例
        /// </summary>
        private bool CanLaunchInstance(InstanceModel? instance)
        {
            return instance != null && instance.State == "Available";
        }
        /// <summary>
        /// 停止指定的运行中实例
        /// </summary>
        [RelayCommand]
        private async Task StopInstanceAsync(object? parameter)
        {
            if (parameter is InstanceModel instance)
            {
                // 从实例卡片调用
                if (!instance.IsRunning) return;

                var instanceId = instance.GetUniqueId();
                var sessions = _runningInstanceManager.GetRunningSessions(instanceId);
                if (sessions.Length == 0)
                {
                    StatusMessage = $"实例 {instance.Name} 未在运行";
                    return;
                }

                StatusMessage = $"正在停止 {instance.Name}...";

                int stoppedCount = 0;
                foreach (var session in sessions)
                {
                    if (await _runningInstanceManager.StopInstanceAsync(session.SessionId))
                    {
                        stoppedCount++;
                    }
                }

                if (stoppedCount > 0)
                {
                    StatusMessage = $"已停止 {instance.Name} ({stoppedCount}个会话)";
                }
                else
                {
                    StatusMessage = $"停止 {instance.Name} 失败";
                }
            }
            else if (parameter is RunningInstanceInfo runningInfo)
            {
                // 从运行中实例列表调用
                if (!runningInfo.CanStop) return;

                StatusMessage = $"正在停止 {runningInfo.InstanceName}...";

                bool stopped = await _runningInstanceManager.StopInstanceAsync(runningInfo.SessionId);
                if (stopped)
                {
                    StatusMessage = $"已停止 {runningInfo.InstanceName}";
                }
                else
                {
                    StatusMessage = $"停止 {runningInfo.InstanceName} 失败";
                }
            }
        }

        /// <summary>
        /// 停止所有运行中的实例
        /// </summary>
        [RelayCommand]
        private async Task StopAllInstancesAsync()
        {
            if (!_runningInstanceManager.HasRunningInstances) return;

            StatusMessage = "正在停止所有实例...";
            await _runningInstanceManager.StopAllInstancesAsync();
            StatusMessage = "已停止所有实例";
        }

        /// <summary>
        /// 清理已完成的实例记录
        /// </summary>
        [RelayCommand]
        private void CleanupCompletedInstances()
        {
            _runningInstanceManager.CleanupCompletedInstances(TimeSpan.FromSeconds(30));
            StatusMessage = "已清理完成的实例记录";
        }

        /// <summary>
        /// 获取 Java 配置 - 优先使用实例设置，其次自动选择
        /// </summary>
        private DataDetails.Java? GetJavaConfiguration(InstanceModel instance, string gameDir)
        {
            // 自动选择最佳 Java
            return SelectBestJavaForInstance(instance, gameDir);
        }

        /// <summary>
        /// 为实例选择最合适的 Java
        /// </summary>
        private DataDetails.Java? SelectBestJavaForInstance(InstanceModel instance, string gameDir)
        {
            var javaList = _configurationService.Load<List<JavaHelper.JavaInfoExtended>>(JAVA_LIST_KEY);

            if (javaList == null || javaList.Count == 0)
            {
                // 尝试搜索系统 Java
                var systemJavas = JavaHelper.SearchJava();
                if (systemJavas.Count > 0)
                {
                    javaList = systemJavas.Select(j => new JavaHelper.JavaInfoExtended
                    {
                        Name = j.Name,
                        Path = j.Path,
                        Version = j.Version,
                        VersionID = j.VersionID,
                        Type = j.Type,
                        Arch = j.Arch
                    }).ToList();
                }
                else
                {
                    return null;
                }
            }

            // 尝试使用 Core 的 GeneralHelper 获取版本所需 Java 主版本
            int mcMajorVersion = 0;
            try
            {
                var required = GeneralHelper.GetMinecraftRequireJavaVersion(instance.VersionId, gameDir);
                mcMajorVersion = GeneralHelper.GetNormalizedMajorVersion(required);
                if (mcMajorVersion < 0)
                {
                    mcMajorVersion = ParseMinecraftMajorVersion(instance.VersionId);
                }
            }
            catch
            {
                mcMajorVersion = ParseMinecraftMajorVersion(instance.VersionId);
            }

            // 根据 Minecraft 版本选择合适的 Java
            JavaHelper.JavaInfoExtended? selected;

            selected = javaList
                    .Where(j => j.VersionID == mcMajorVersion)
                    .OrderByDescending(j => j.VersionID)
                    .FirstOrDefault() ?? null;
            if (selected == null)
            {
                if (mcMajorVersion >= 18)
                {
                    // 1.18+ 需要 Java 17+
                    selected = javaList
                        .Where(j => j.VersionID >= 17)
                        .OrderByDescending(j => j.VersionID)
                        .FirstOrDefault();
                }
                else if (mcMajorVersion >= 17)
                {
                    // 1.17 需要 Java 16+
                    selected = javaList
                        .Where(j => j.VersionID >= 16)
                        .OrderByDescending(j => j.VersionID)
                        .FirstOrDefault();
                }
                else
                {
                    // 旧版本使用 Java 8
                    selected = javaList
                        .Where(j => j.VersionID >= 8 && j.VersionID <= 11)
                        .OrderByDescending(j => j.VersionID)
                        .FirstOrDefault();
                }

                // 如果没有找到合适的，返回第一个
                selected ??= javaList[0];
            }

            return new DataDetails.Java
            {
                Name = selected.Name,
                Path = selected.Path,
                Version = selected.Version,
                VersionID = selected.VersionID,
                Type = selected.Type,
                Arch = selected.Arch
            };
        }

        /// <summary>
        /// 解析 Minecraft 主版本号
        /// </summary>
        private int ParseMinecraftMajorVersion(string versionId)
        {
            try
            {
                var parts = versionId.Split('.');
                if (parts.Length >= 2 && parts[0] == "1")
                {
                    if (int.TryParse(parts[1], out int major))
                    {
                        return major;
                    }
                }
            }
            catch { }
            return 0;
        }

        /// <summary>
        /// 获取游戏设置 - 使用全局设置
        /// </summary>
        private GameSettings GetGameSettings(InstanceModel instance)
        {
            var config = LoadLauncherConfig();
            var gameDefaults = config.GameDefaults ?? new GameDefaults();

            // 创建账号对象
            var account = new DataDetails.Account();

            // 从账号管理获取默认账号
            var defaultAccount = _accountService.SelectedAccount;

            if (defaultAccount != null)
            {
                account.Name = defaultAccount.Username;
                account.Uuid = defaultAccount.Uuid;
                account.Token = defaultAccount.Token;
                account.AccessToken = defaultAccount.AccessToken;
                account.RefreshToken = defaultAccount.RefreshToken;

                // 根据 AccountType 设置 LoginMethod
                account.LoginMethod = defaultAccount.AccountType switch
                {
                    AccountType.Offline => "Legacy",
                    AccountType.Microsoft => "Microsoft",
                    AccountType.External => "Yggdrasil",
                    _ => "Legacy"
                };
            }
            else
            {
                // 没有选中的账号时使用默认值
                account.Name = "Player";
                account.LoginMethod = "Legacy";
            }

            var settings = new GameSettings
            {
                Width = gameDefaults.WindowWidth.ToString(),
                Height = gameDefaults.WindowHeight.ToString(),
                MaxMemory = gameDefaults.Memory.ToString(),
                FullScreen = gameDefaults.FullScreen,
                AdditionalArgs = string.Empty,
                EnableVersionIsolation = gameDefaults.VersionIsolation,
                Account = account
            };

            return settings;
        }

        /// <summary>
        /// 游戏设置内部类
        /// </summary>
        private class GameSettings
        {
            public string Width { get; set; } = "854";
            public string Height { get; set; } = "480";
            public string MaxMemory { get; set; } = "2048";
            public bool FullScreen { get; set; }
            public string AdditionalArgs { get; set; } = string.Empty;
            public bool EnableVersionIsolation { get; set; }
            public DataDetails.Account Account { get; set; } = new();
        }

        /// <summary>
        /// 打开实例文件夹
        /// </summary>
        [RelayCommand]
        private void OpenFolder(InstanceModel? instance)
        {
            if (instance == null) return;

            try
            {
                if (Directory.Exists(instance.VersionDir))
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = instance.VersionDir,
                        UseShellExecute = true
                    });
                    StatusMessage = $"已打开 {instance.Name} 的文件夹";
                }
                else
                {
                    StatusMessage = "文件夹不存在";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"打开文件夹失败: {ex.Message}";
            }
        }

        /// <summary>
        /// 删除实例（带确认对话框）
        /// </summary>
        [RelayCommand]
        private async Task DeleteInstanceAsync(InstanceModel? instance)
        {
            if (instance == null) return;

            // 显示确认对话框
            var confirmVm = new ConfirmDialogViewModel(
                $"确定要删除实例 \"{instance.Name}\" 吗？\n此操作不可恢复！",
                "确认删除",
                isDestructive: true);

            var result = await DialogEx.ShowModal<ConfirmDialog, ConfirmDialogViewModel>(
                vm: confirmVm,
                options: new OverlayDialogOptions
                {
                    Title = "确认删除",
                    Buttons = DialogButton.YesNo,
                    HorizontalAnchor = HorizontalPosition.Center,
                    VerticalAnchor = VerticalPosition.Center,
                    CanLightDismiss = true
                });

            if (result == DialogResult.Yes)
            {
                try
                {
                    await Task.Run(() =>
                    {
                        if (Directory.Exists(instance.VersionDir))
                        {
                            Directory.Delete(instance.VersionDir, true);
                        }
                    });

                    Instances.Remove(instance);
                    ApplyFilter();
                    InstanceCount = Instances.Count;
                    StatusMessage = $"已删除 {instance.Name}";
                }
                catch (Exception ex)
                {
                    StatusMessage = $"删除失败: {ex.Message}";
                }
            }
            else
            {
                StatusMessage = "已取消删除";
            }
        }

        /// <summary>
        /// 固定/取消固定实例到首页
        /// </summary>
        [RelayCommand]
        private async Task PinToHomeAsync(InstanceModel? instance)
        {
            if (instance == null) return;

            var config = LoadLauncherConfig();
            var instanceId = instance.GetUniqueId();
            var isCurrentlyPinned = config.PinnedInstanceId == instanceId;

            if (isCurrentlyPinned)
            {
                // 取消固定
                config.PinnedInstanceId = null;
                if (instance.Metadata != null)
                {
                    instance.Metadata.IsPinned = false;
                }
                SaveLauncherConfig(config);
                SaveInstanceMetadata();
                StatusMessage = $"已取消固定 {instance.Name}";
                _toast?.Info($"已取消固定 {instance.Name}");

                // 发布固定实例变更事件
                EventBus.Instance.PublishPinnedInstanceChanged(null);
            }
            else
            {
                // 固定新实例 - 先清除其他实例的固定状态
                foreach (var existingInstance in Instances)
                {
                    var existingId = existingInstance.GetUniqueId();
                    if (existingId != instanceId && existingInstance.Metadata?.IsPinned == true)
                    {
                        existingInstance.Metadata.IsPinned = false;
                    }
                }

                // 设置新固定实例
                config.PinnedInstanceId = instanceId;
                if (instance.Metadata != null)
                {
                    instance.Metadata.IsPinned = true;
                }
                SaveLauncherConfig(config);
                SaveInstanceMetadata();
                StatusMessage = $"已将 {instance.Name} 固定到首页";
                _toast?.Success($"已将 {instance.Name} 固定到首页");

                // 发布固定实例变更事件
                EventBus.Instance.PublishPinnedInstanceChanged(instanceId);
            }

            // 刷新列表以更新UI
            await LoadInstancesAsync();
        }

        /// <summary>
        /// 复制实例
        /// </summary>
        [RelayCommand]
        private async Task CopyInstanceAsync(InstanceModel? instance)
        {
            if (instance == null) return;

            try
            {
                string gameDir = instance.GameDir;
                string newName = $"{instance.Name}_copy";
                string newVersionDir = Path.Combine(gameDir, "versions", newName);

                // 检查是否已存在
                int counter = 1;
                while (Directory.Exists(newVersionDir))
                {
                    newName = $"{instance.Name}_copy_{counter}";
                    newVersionDir = Path.Combine(gameDir, "versions", newName);
                    counter++;
                }

                await Task.Run(() =>
                {
                    // 复制目录
                    CopyDirectory(instance.VersionDir, newVersionDir);

                    // 修改 version.json 中的 id
                    string jsonPath = Path.Combine(newVersionDir, $"{instance.VersionId}.json");
                    if (File.Exists(jsonPath))
                    {
                        var jsonContent = File.ReadAllText(jsonPath);
                        var data = JObject.Parse(jsonContent);
                        data["id"] = newName;
                        File.WriteAllText(jsonPath, data.ToString());

                        // 重命名 json 文件
                        string newJsonPath = Path.Combine(newVersionDir, $"{newName}.json");
                        File.Move(jsonPath, newJsonPath);
                    }
                });

                // 重新加载实例列表
                await LoadInstancesAsync();
                StatusMessage = $"已复制 {instance.Name} 为 {newName}";
            }
            catch (Exception ex)
            {
                StatusMessage = $"复制失败: {ex.Message}";
            }
        }

        /// <summary>
        /// 复制目录
        /// </summary>
        private void CopyDirectory(string sourceDir, string destDir)
        {
            Directory.CreateDirectory(destDir);

            foreach (var file in Directory.GetFiles(sourceDir))
            {
                File.Copy(file, Path.Combine(destDir, Path.GetFileName(file)));
            }

            foreach (var dir in Directory.GetDirectories(sourceDir))
            {
                CopyDirectory(dir, Path.Combine(destDir, Path.GetFileName(dir)));
            }
        }

        /// <summary>
        /// 打开设置
        /// </summary>
        [RelayCommand]
        private async Task OpenSettingsAsync(InstanceModel? instance)
        {
            if (instance == null) return;

            var dialogVm = new InstanceSettingsDialogViewModel(instance);

            var result = await DialogEx.ShowModal<InstanceSettingsDialog, InstanceSettingsDialogViewModel>(
                vm: dialogVm,
                options: new OverlayDialogOptions
                {
                    Title = "实例设置",
                    Buttons = DialogButton.OKCancel,
                    HorizontalAnchor = HorizontalPosition.Center,
                    VerticalAnchor = VerticalPosition.Center,
                    CanLightDismiss = false,
                    CanDragMove = true
                });

            if (result == DialogResult.OK)
            {
                // 保存元数据
                SaveInstanceMetadata();

                // 刷新列表显示
                await LoadInstancesAsync();

                StatusMessage = $"已保存 {instance.Name} 的设置";
            }
        }

        /// <summary>
        /// 创建新实例
        /// </summary>
        [RelayCommand]
        private async Task CreateNewInstanceAsync()
        {
            var dialogVm = new CreateInstanceDialogViewModel
            {
                GameDirectory = SelectedDirectory?.Path
                    ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), ".minecraft")
            };
            _ = dialogVm.LoadVersionsAsync();

            var result = await DialogEx.ShowCustomModal<CreateInstanceDialog, CreateInstanceDialogViewModel, object>(
                vm: dialogVm,
                options: new OverlayDialogOptions
                {
                    Title = "创建新实例",
                    Buttons = DialogButton.None,
                    HorizontalAnchor = HorizontalPosition.Center,
                    VerticalAnchor = VerticalPosition.Center,
                    CanLightDismiss = false,
                    CanDragMove = true
                });

            //if (result == DialogResult.OK)
            //{
            //    try
            //    {
            //        StatusMessage = $"正在创建实例 {dialogVm.InstanceName}...";

            //        // TODO: 实现实例创建逻辑
            //        // 这里应该调用 Core 模块的实例创建功能

            //        await LoadInstancesAsync();
            //        StatusMessage = $"实例 {dialogVm.InstanceName} 创建成功";
            //    }
            //    catch (Exception ex)
            //    {
            //        StatusMessage = $"创建实例失败: {ex.Message}";
            //    }
            //}
        }

        /// <summary>
        /// 管理游戏目录
        /// </summary>
        [RelayCommand]
        private async Task ManageDirectoriesAsync()
        {
            // 创建深拷贝，避免直接修改原集合，包含所有字段
            var directoriesCopy = GameDirectories.Select(d => new GameDirectory
            {
                Name = d.Name,
                Path = d.Path,
                IsEnabled = d.IsEnabled,
                IsDefault = d.IsDefault,
                Order = d.Order,
                LastScanTime = d.LastScanTime
            }).ToList();

            var dialogVm = new ManageDirectoriesDialogViewModel(directoriesCopy, _fileSelectionService);

            var result = await DialogEx.ShowCustomModal<ManageDirectoriesDialog, ManageDirectoriesDialogViewModel, object>(
                vm: dialogVm,
                options: new OverlayDialogOptions
                {
                    Title = "",
                    Buttons = DialogButton.None,
                    HorizontalAnchor = HorizontalPosition.Center,
                    VerticalAnchor = VerticalPosition.Center,
                    CanLightDismiss = false,
                    CanDragMove = true,        // 禁用拖拽  
                    CanResize = false,          // 禁用调整大小  
                    IsCloseButtonVisible = true // 隐藏关闭按钮  
                });
            if ((DialogResult?)result == DialogResult.OK)
            {
                // 同步修改回配置，确保 Order 被正确保存
                var updatedDirectories = dialogVm.Directories.ToList();
                // 重新计算 Order 确保连续
                for (int i = 0; i < updatedDirectories.Count; i++)
                {
                    updatedDirectories[i].Order = i;
                }

                var config = LoadLauncherConfig();
                config.GameDirectories = updatedDirectories;
                SaveLauncherConfig(config);

                // 更新显示列表
                GameDirectories.Clear();
                foreach (var dir in updatedDirectories.OrderBy(d => d.Order))
                {
                    GameDirectories.Add(dir);
                }

                // 如果当前选中的目录被删除或禁用，切换到默认目录
                if (SelectedDirectory != null &&
                    (!GameDirectories.Any(d => d.Path == SelectedDirectory.Path) ||
                     !SelectedDirectory.IsEnabled))
                {
                    SelectedDirectory = GameDirectories.FirstOrDefault(d => d.IsDefault)
                        ?? GameDirectories.FirstOrDefault(d => d.IsEnabled);
                }

                StatusMessage = "目录设置已保存";
            }
        }

        /// <summary>
        /// 显示添加目录对话框
        /// </summary>
        [RelayCommand]
        private async Task ShowAddDirectoryDialogAsync()
        {
            var dialogVm = new AddDirectoryDialogViewModel(_fileSelectionService);

            var result = await DialogEx.ShowModal<AddDirectoryDialog, AddDirectoryDialogViewModel>(
                vm: dialogVm,
                options: new OverlayDialogOptions
                {
                    Title = "添加游戏目录",
                    Buttons = DialogButton.OKCancel,
                    HorizontalAnchor = HorizontalPosition.Center,
                    VerticalAnchor = VerticalPosition.Center,
                    CanLightDismiss = false,
                    CanDragMove = true
                });

            if (result == DialogResult.OK && dialogVm.CanConfirm)
            {
                AddGameDirectory(dialogVm.DirectoryPath, dialogVm.DirectoryName);
            }
        }

        /// <summary>
        /// 添加游戏目录
        /// </summary>
        private void AddGameDirectory(string path, string? name = null)
        {
            if (string.IsNullOrEmpty(path) || !Directory.Exists(path))
            {
                StatusMessage = "目录路径无效";
                return;
            }

            var config = LoadLauncherConfig();

            // 检查是否已存在
            if (config.GameDirectories.Any(d => d.Path.Equals(path, StringComparison.OrdinalIgnoreCase)))
            {
                StatusMessage = "该目录已存在";
                return;
            }

            var dirName = name ?? Path.GetFileName(path) ?? "新目录";
            // 计算新的 Order（当前最大值 + 1）
            var maxOrder = config.GameDirectories.Any() ? config.GameDirectories.Max(d => d.Order) : -1;
            var newDir = new GameDirectory
            {
                Name = dirName,
                Path = path,
                IsEnabled = true,
                IsDefault = false,
                Order = maxOrder + 1
            };

            config.GameDirectories.Add(newDir);
            SaveLauncherConfig(config);

            GameDirectories.Add(newDir);

            StatusMessage = $"已添加目录: {dirName}";
        }

        /// <summary>
        /// 移除游戏目录
        /// </summary>
        [RelayCommand]
        private async Task RemoveGameDirectoryAsync(GameDirectory? directory)
        {
            if (directory == null) return;

            // 不能移除默认目录
            if (directory.IsDefault)
            {
                StatusMessage = "不能移除默认目录";
                return;
            }

            // 显示确认对话框
            var confirmVm = new ConfirmDialogViewModel(
                $"确定要移除目录 \"{directory.Name}\" 吗？\n{directory.Path}",
                "确认移除",
                isDestructive: true);

            var result = await DialogEx.ShowModal<ConfirmDialog, ConfirmDialogViewModel>(
                vm: confirmVm,
                options: new OverlayDialogOptions
                {
                    Title = "确认移除",
                    Buttons = DialogButton.OKCancel,
                    HorizontalAnchor = HorizontalPosition.Center,
                    VerticalAnchor = VerticalPosition.Center,
                    CanLightDismiss = true
                });

            if (result != DialogResult.None)
            {
                var config = LoadLauncherConfig();
                config.GameDirectories.Remove(directory);
                SaveLauncherConfig(config);

                GameDirectories.Remove(directory);

                // 如果移除的是当前选中的目录，切换到第一个
                if (SelectedDirectory == directory && GameDirectories.Count > 0)
                {
                    SelectedDirectory = GameDirectories[0];
                }

                StatusMessage = $"已移除目录: {directory.Name}";
            }
        }

        /// <summary>
        /// 打开运行中实例管理对话框
        /// </summary>
        [RelayCommand]
        private async Task OpenRunningInstancesDialogAsync()
        {
            var dialogVm = new RunningInstancesDialogViewModel(_runningInstanceManager);

            await DialogEx.ShowCustomModal<RunningInstancesDialog, RunningInstancesDialogViewModel, object>(
                vm: dialogVm,
                options: new OverlayDialogOptions
                {
                    Title = "运行中实例管理",
                    Buttons = DialogButton.None,
                    HorizontalAnchor = HorizontalPosition.Center,
                    VerticalAnchor = VerticalPosition.Center,
                    CanLightDismiss = true,
                    IsCloseButtonVisible = false,
                    CanDragMove = true
                });
        }

        /// <summary>
        /// 显示崩溃分析对话框
        /// </summary>
        private async Task ShowCrashAnalysisDialogAsync(CrashAnalysisDialogViewModel viewModel)
        {
            try
            {
                await DialogEx.ShowModal<Views.Dialogs.CrashAnalysisDialog, CrashAnalysisDialogViewModel>(
                    vm: viewModel,
                    options: new OverlayDialogOptions
                    {
                        Title = "游戏崩溃分析",
                        Buttons = DialogButton.OK,
                        HorizontalAnchor = HorizontalPosition.Center,
                        VerticalAnchor = VerticalPosition.Center,
                        FullScreen = false,
                        CanLightDismiss = false,  // 禁用点击背景关闭
                        CanDragMove = true
                    });
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"显示崩溃分析对话框失败: {ex}");
                StatusMessage = "无法显示崩溃分析对话框";
            }
        }
    }
}
