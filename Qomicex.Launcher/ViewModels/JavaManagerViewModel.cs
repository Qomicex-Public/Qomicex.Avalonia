using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Qomicex.Core.Modules.Helpers;
using Qomicex.Launcher.Helpers;
using Qomicex.Launcher.Interfaces;
using Qomicex.Launcher.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ursa.Controls;
using static Qomicex.Core.DataModules;

namespace Qomicex.Launcher.ViewModels
{
    /// <summary>
    /// Java 管理页面 ViewModel
    /// </summary>
    public partial class JavaManagerViewModel : ViewModelBase
    {
        private readonly IFileSelectionService? _fileSelectionService;
        private readonly IToastService? _toast;

        #region Observable Properties

        [ObservableProperty]
        private ObservableCollection<DataDetails.Java> _javaVersions = new();

        [ObservableProperty]
        private DataDetails.Java? _selectedJavaVersion;

        [ObservableProperty]
        private bool _isLoading;

        [ObservableProperty]
        private bool _isScanning;

        [ObservableProperty]
        private string _searchText = string.Empty;

        [ObservableProperty]
        private string _statusMessage = "就绪";

        [ObservableProperty]
        private int _totalVersionsCount;

        [ObservableProperty]
        private int _availableVersionsCount;

        [ObservableProperty]
        private int _lastScanFoundCount;

        #endregion

        #region Constructor

        public JavaManagerViewModel(IToastService toast, IFileSelectionService? fileSelectionService = null)
        {
            _fileSelectionService = fileSelectionService;
            _toast = toast;
            // 初始化时加载 Java 版本
            _ = LoadJavaVersionsAsync(true);
        }

        public JavaManagerViewModel(IFileSelectionService fileSelectionService)
        {
            _fileSelectionService = fileSelectionService;
        }

        /// <summary>
        /// 检查是否已配置文件选择服务
        /// </summary>
        public bool HasFileSelectionService => _fileSelectionService != null;

        /// <summary>
        /// 从另一个 ViewModel 复制数据
        /// </summary>
        public void CopyFrom(JavaManagerViewModel other)
        {
            if (other == null) return;

            JavaVersions.Clear();
            foreach (var version in other.JavaVersions)
            {
                JavaVersions.Add(version);
            }

            SelectedJavaVersion = other.SelectedJavaVersion;
            TotalVersionsCount = other.TotalVersionsCount;
            AvailableVersionsCount = other.AvailableVersionsCount;
            LastScanFoundCount = other.LastScanFoundCount;
            StatusMessage = other.StatusMessage;
        }

        #endregion

        #region Commands

        /// <summary>
        /// 快速扫描系统 Java 版本
        /// </summary>
        [RelayCommand]
        private async Task QuickScanJavaAsync()
        {
            await ScanJavaWithModeAsync(JavaHelper.JavaSearchMode.Quick, "快速扫描");
        }

        /// <summary>
        /// 深度扫描系统 Java 版本
        /// </summary>
        [RelayCommand]
        private async Task DeepScanJavaAsync()
        {
            await ScanJavaWithModeAsync(JavaHelper.JavaSearchMode.Deep, "深度扫描");
        }

        /// <summary>
        /// 使用指定模式扫描 Java 版本
        /// </summary>
        private async Task ScanJavaWithModeAsync(JavaHelper.JavaSearchMode mode, string modeName)
        {
            IsScanning = true;
            StatusMessage = $"正在{modeName}系统 Java 版本...";
            LastScanFoundCount = 0;

            try
            {
                var detectedVersions = await DetectSystemJavaVersionsAsync(mode);
                int newCount = 0;

                foreach (var version in detectedVersions)
                {
                    if (!JavaVersions.Any(j => j.Path.Equals(version.Path, StringComparison.OrdinalIgnoreCase)))
                    {
                        JavaVersions.Add(version);
                        newCount++;
                    }
                }

                LastScanFoundCount = newCount;
                UpdateCounts();

                // 保存到配置
                if (newCount > 0)
                {
                    ConfigHelper.DeleteProtobufConfig("JavaList");
                    ConfigHelper.SaveConfigProtobuf(JavaVersions.ToList(), "JavaList");
                    StatusMessage = $"{modeName}完成，找到 {newCount} 个新的 Java 版本";
                }
                else
                {
                    StatusMessage = $"{modeName}完成，未发现新的 Java 版本";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"{modeName}失败: {ex.Message}";
                LastScanFoundCount = 0;
            }
            finally
            {
                IsScanning = false;
            }
        }

        /// <summary>
        /// 手动添加 Java 版本
        /// </summary>
        [RelayCommand]
        private async Task AddManualJavaAsync()
        {
            if (_fileSelectionService == null)
            {
                StatusMessage = "文件选择服务不可用，无法添加 Java";
                return;
            }

            try
            {
                StatusMessage = "请选择 Java 可执行文件 (java.exe 或 java)...";

                var filePatterns = JavaSelectionHelper.GetJavaExecutablePatterns();
                var selectedFiles = await _fileSelectionService.SelectFilesAsync(
                    "选择 Java 可执行文件",
                    filePatterns);

                if (selectedFiles.Count == 0)
                {
                    StatusMessage = "未选择文件";
                    return;
                }

                var filePath = selectedFiles[0];
                var javaInfo = await JavaSelectionHelper.ValidateAndExtractJavaAsync(filePath);

                if (javaInfo == null)
                {
                    StatusMessage = $"验证失败: {Path.GetFileName(filePath)} 不是有效的 Java 可执行文件";
                    return;
                }

                // 检查是否已存在
                if (JavaVersions.Any(j => j.Path.Equals(javaInfo.Path, StringComparison.OrdinalIgnoreCase)))
                {
                    StatusMessage = "此 Java 环境已存在";
                    return;
                }

                JavaVersions.Add(javaInfo);
                UpdateCounts();

                // 保存到配置
                ConfigHelper.DeleteProtobufConfig("JavaList");
                ConfigHelper.SaveConfigProtobuf(JavaVersions.ToList(), "JavaList");

                StatusMessage = $"已添加 {javaInfo.Name}";
            }
            catch (Exception ex)
            {
                StatusMessage = $"添加失败: {ex.Message}";
            }
        }

        /// <summary>
        /// 删除 Java 版本
        /// </summary>
        [RelayCommand]
        private async Task DeleteJavaVersionAsync(DataDetails.Java? version)
        {
            if (version == null) return;

            var result = await MessageBox.ShowOverlayAsync(
                    "确定要删除吗？",
                    "确认删除",
                    icon: MessageBoxIcon.Warning,
                    button: MessageBoxButton.OKCancel);
            if (result == MessageBoxResult.OK)
            {
                JavaVersions.Remove(version);

                ConfigHelper.DeleteProtobufConfig("JavaList");
                ConfigHelper.SaveConfigProtobuf(JavaVersions.ToList(), "JavaList");

                UpdateCounts();
                StatusMessage = $"已删除 {version.Name}";
                _toast?.Success($"已删除 {version.Name}");

                await Task.CompletedTask;

            }
            else
            {
                StatusMessage = "删除已取消";
            }
        }

        /// <summary>
        /// 设置为默认 Java 版本
        /// </summary>
        [RelayCommand]
        private void SetAsDefault(DataDetails.Java? version)
        {
            if (version == null) return;

            foreach (var jv in JavaVersions)
            {
                jv.Name = jv == version ? jv.Name : jv.Name;
            }

            StatusMessage = $"已将 {version.Name} 设置为默认版本";
        }

        /// <summary>
        /// 打开 Java 安装目录
        /// </summary>
        [RelayCommand]
        private void OpenJavaDirectory(DataDetails.Java? version)
        {
            if (version == null || string.IsNullOrEmpty(version.Path)) return;

            try
            {
                string targetPath = version.Path.Trim();

                string? folderPath = Path.GetDirectoryName(targetPath);

                if (!string.IsNullOrEmpty(folderPath) && Directory.Exists(folderPath))
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = folderPath,
                        UseShellExecute = true
                    });
                }
                else
                {
                    StatusMessage = $"文件夹不存在: {folderPath ?? targetPath}";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"无法打开文件夹: {ex.Message}";
            }
        }

        /// <summary>
        /// 刷新 Java 列表（不清空已有版本，只添加新发现的版本）
        /// </summary>
        [RelayCommand]
        private async Task RefreshAsync()
        {
            IsLoading = true;
            StatusMessage = "正在刷新...";

            try
            {
                await Task.Delay(300);

                var results = await DetectConfigJavaVersionsAsync();
                var systemResults = await DetectSystemJavaVersionsAsync();

                foreach (var item in systemResults)
                {
                    if (!results.Contains(item))
                    {
                        results.Add(item);
                    }
                }

                int newCount = 0;

                foreach (var version in results)
                {
                    if (!JavaVersions.Any(j => j.Path.Equals(version.Path, StringComparison.OrdinalIgnoreCase)))
                    {
                        JavaVersions.Add(version);
                        newCount++;
                    }
                }

                //DetectSystemJavaVersionsAsync会覆盖之前的配置，所以这里需要重新保存合并后的结果
                ConfigHelper.DeleteProtobufConfig("JavaList");
                ConfigHelper.SaveConfigProtobuf(JavaVersions.ToList(), "JavaList");

                UpdateCounts();
                StatusMessage = newCount > 0 ? $"刷新完成，找到 {newCount} 个新版本" : "刷新完成，无新版本";
            }
            catch (Exception ex)
            {
                StatusMessage = $"刷新失败: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        /// <summary>
        /// 下载推荐的 Java 版本
        /// </summary>
        [RelayCommand]
        private async Task DownloadRecommendedJavaAsync()
        {
            StatusMessage = "正在打开 Java 下载页面...";

            try
            {
                // 打开浏览器到 Java 下载页面
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://adoptium.net/",
                    UseShellExecute = true
                });

                await Task.Delay(100);
                StatusMessage = "就绪";
            }
            catch (Exception ex)
            {
                StatusMessage = $"无法打开下载页面: {ex.Message}";
            }
        }

        #endregion

        #region Private Methods

        private async Task LoadJavaVersionsAsync()
        {
            await LoadJavaVersionsAsync(false);
        }
        /// <summary>
        /// 加载 Java 版本列表
        /// </summary>
        private async Task LoadJavaVersionsAsync(bool loadFromConfig)
        {
            IsLoading = true;
            StatusMessage = "正在加载 Java 版本...";

            try
            {
                await Task.Delay(300);

                JavaVersions.Clear();
                List<DataDetails.Java> results = new List<DataDetails.Java>();
                if (loadFromConfig)
                    results = await DetectConfigJavaVersionsAsync();
                else
                {
                    ConfigHelper.DeleteProtobufConfig("JavaList");
                    results = await DetectSystemJavaVersionsAsync();
                }

                foreach (var version in results)
                {
                    JavaVersions.Add(version);
                }

                UpdateCounts();
                StatusMessage = $"已加载 {JavaVersions.Count} 个 Java 版本";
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

        private async Task<List<DataDetails.Java>> DetectConfigJavaVersionsAsync(JavaHelper.JavaSearchMode mode = JavaHelper.JavaSearchMode.Quick)
        {
            var detected = new List<DataDetails.Java>();

            await Task.Run(() =>
            {
                try
                {

                    // 使用 JavaHelper 进行实际的检测
                    var javaInfos = ConfigHelper.LoadConfigProtobuf<List<JavaHelper.JavaInfoExtended>>("JavaList") ?? new List<JavaHelper.JavaInfoExtended>();

                    foreach (var javaInfo in javaInfos)
                    {
                        var java = new DataDetails.Java
                        {
                            Name = javaInfo.Name,
                            Path = javaInfo.Path,
                            Version = javaInfo.Version,
                            VersionID = javaInfo.VersionID,
                            Type = javaInfo.Type,
                            Arch = javaInfo.Arch
                        };
                        detected.Add(java);
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"System Java detection failed: {ex.Message}");
                }
            });

            return detected;
        }

        /// <summary>
        /// 检测系统中的 Java 版本
        /// </summary>
        private async Task<List<DataDetails.Java>> DetectSystemJavaVersionsAsync(JavaHelper.JavaSearchMode mode = JavaHelper.JavaSearchMode.Quick)
        {
            var detected = new List<DataDetails.Java>();

            await Task.Run(() =>
            {
                try
                {
                    // 根据模式选择扫描选项
                    var options = mode switch
                    {
                        JavaHelper.JavaSearchMode.Quick => JavaHelper.QuickOptions,
                        JavaHelper.JavaSearchMode.Deep => JavaHelper.DeepOptions,
                        _ => JavaHelper.QuickOptions
                    };

                    // 使用 JavaHelper 进行实际的检测
                    var javaInfos = JavaHelper.SearchJava(options);
                    ConfigHelper.SaveConfigProtobuf(javaInfos, "JavaList");

                    foreach (var javaInfo in javaInfos)
                    {
                        var java = new DataDetails.Java
                        {
                            Name = javaInfo.Name,
                            Path = javaInfo.Path,
                            Version = javaInfo.Version,
                            VersionID = javaInfo.VersionID,
                            Type = javaInfo.Type,
                            Arch = javaInfo.Arch
                        };
                        detected.Add(java);
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"System Java detection failed: {ex.Message}");
                }
            });

            return detected;
        }

        /// <summary>
        /// 更新统计数据
        /// </summary>
        private void UpdateCounts()
        {
            TotalVersionsCount = JavaVersions.Count;
            AvailableVersionsCount = JavaVersions.Count(j => !string.IsNullOrEmpty(j.Path));
        }

        #endregion
    }
}