using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Notifications;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Qomicex.Core.Modules.Helpers.LogAnalysis.Models;
using System.Windows.Input;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

namespace Qomicex.Launcher.ViewModels.Dialogs
{
    /// <summary>
    /// 崩溃分析对话框 ViewModel
    /// </summary>
    public partial class CrashAnalysisDialogViewModel : DialogBaseViewModel
    {
        [ObservableProperty]
        private string _title = "游戏崩溃分析";

        [ObservableProperty]
        private string _minecraftVersion = string.Empty;

        [ObservableProperty]
        private string _modLoader = string.Empty;

        [ObservableProperty]
        private bool _hasIssues;

        [ObservableProperty]
        private bool _hasCriticalIssues;

        [ObservableProperty]
        private byte[]? _qrCode;

        [ObservableProperty]
        private string _url = string.Empty;

        private Bitmap? _qrCodeBitmap;
        public Bitmap? QrCodeBitmap
        {
            get => _qrCodeBitmap;
            set => SetProperty(ref _qrCodeBitmap, value);
        }

        [ObservableProperty]
        private List<IssueGroupViewModel> _issueGroups = new();

        [ObservableProperty]
        private string _rawLogExcerpt = string.Empty;

        [ObservableProperty]
        private bool _showRawLog;

        [ObservableProperty]
        private string _summary = string.Empty;

        // 导出报告相关属性
        [ObservableProperty]
        private bool _isExporting;

        [ObservableProperty]
        private string _exportStatus = string.Empty;

        // 导出报告所需的游戏目录和版本信息
        public string? GameDirectory { get; set; }
        public string? VersionId { get; set; }
        public string? LaunchArguments { get; set; }

        public CrashAnalysisDialogViewModel()
        {
        }

        public CrashAnalysisDialogViewModel(LogAnalysisResult result)
        {
            LoadFromResult(result);
        }

        public CrashAnalysisDialogViewModel(LogAnalysisResult result, string url, byte[] qrCode)
        {
            LoadFromResult(result);
            Url = url;
            QrCode = qrCode;
            if (qrCode != null && qrCode.Length > 0)
            {
                QrCodeBitmap = ConvertQrCodeToBitmap(qrCode);
            }
        }

        /// <summary>
        /// 从分析结果加载数据
        /// </summary>
        public void LoadFromResult(LogAnalysisResult result)
        {
            if (!result.IsSuccess)
            {
                Summary = $"分析失败: {result.ErrorMessage}";
                return;
            }

            MinecraftVersion = result.MinecraftVersion ?? "未知";
            ModLoader = result.ModLoader ?? "未知";
            RawLogExcerpt = result.RawLogExcerpt ?? string.Empty;

            HasIssues = result.Issues.Count > 0;
            HasCriticalIssues = result.Issues.Any(i => i.Severity == IssueSeverity.Critical);

            // 按类别分组问题
            var groupedIssues = result.Issues
                .GroupBy(i => i.Category)
                .OrderBy(g => GetCategoryPriority(g.Key));

            IssueGroups = groupedIssues.Select(g => new IssueGroupViewModel
            {
                Category = GetCategoryDisplayName(g.Key),
                Icon = GetCategoryIcon(g.Key),
                Issues = g.Select(i => new IssueViewModel
                {
                    Name = i.Name,
                    Severity = i.Severity,
                    SeverityText = GetSeverityText(i.Severity),
                    SeverityColor = GetSeverityColor(i.Severity),
                    Description = i.MatchedText.Length > 200
                        ? i.MatchedText[..200] + "..."
                        : i.MatchedText,
                    Solutions = i.Solutions.Select(s => new SolutionViewModel
                    {
                        Description = s.Description,
                        Priority = s.Priority,
                        ActionType = s.ActionType
                    }).ToList()
                }).ToList()
            }).ToList();

            // 生成摘要
            var sb = new StringBuilder();
            sb.AppendLine($"Minecraft 版本: {MinecraftVersion}");
            sb.AppendLine($"Mod 加载器: {ModLoader}");
            sb.AppendLine($"检测到 {result.Issues.Count} 个问题");

            if (HasCriticalIssues)
            {
                var criticalCount = result.Issues.Count(i => i.Severity == IssueSeverity.Critical);
                sb.AppendLine($"⚠️ 包含 {criticalCount} 个严重问题，需要立即处理！");
            }

            Summary = sb.ToString();
        }

        private static int GetCategoryPriority(IssueCategory category) => category switch
        {
            IssueCategory.ModConflict => 1,
            IssueCategory.JavaRelated => 2,
            IssueCategory.Memory => 3,
            IssueCategory.Resource => 4,
            IssueCategory.Performance => 5,
            _ => 6
        };

        private static string GetCategoryDisplayName(IssueCategory category) => category switch
        {
            IssueCategory.ModConflict => "Mod 冲突",
            IssueCategory.JavaRelated => "Java 相关",
            IssueCategory.Memory => "内存问题",
            IssueCategory.Resource => "资源问题",
            IssueCategory.Performance => "性能问题",
            _ => "其他问题"
        };

        private static string GetCategoryIcon(IssueCategory category) => category switch
        {
            IssueCategory.ModConflict => "🧩",
            IssueCategory.JavaRelated => "☕",
            IssueCategory.Memory => "💾",
            IssueCategory.Resource => "📁",
            IssueCategory.Performance => "⚡",
            _ => "⚠️"
        };

        private static string GetSeverityText(IssueSeverity severity) => severity switch
        {
            IssueSeverity.Critical => "严重",
            IssueSeverity.Error => "错误",
            IssueSeverity.Warning => "警告",
            IssueSeverity.Info => "信息",
            _ => "未知"
        };

        private static string GetSeverityColor(IssueSeverity severity) => severity switch
        {
            IssueSeverity.Critical => "#FF4444",
            IssueSeverity.Error => "#FF8800",
            IssueSeverity.Warning => "#FFCC00",
            IssueSeverity.Info => "#00AAFF",
            _ => "#888888"
        };

        [RelayCommand]
        private void ToggleRawLog()
        {
            ShowRawLog = !ShowRawLog;
        }

        [RelayCommand]
        private async Task ExportReportAsync()
        {
            if (IsExporting) return;

            try
            {
                IsExporting = true;
                ExportStatus = "准备导出...";

                var topLevel = GetTopLevel();
                if (topLevel == null)
                {
                    throw new InvalidOperationException("无法获取顶级窗口");
                }

                // 设置默认文件名
                var timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
                var defaultFileName = $"crash-report_{VersionId ?? "unknown"}_{timestamp}.zip";

                // 创建保存文件选项
                var fileType = new FilePickerFileType("ZIP 压缩文件")
                {
                    Patterns = new[] { "*.zip" }
                };

                var options = new FilePickerSaveOptions
                {
                    Title = "导出崩溃报告",
                    SuggestedFileName = defaultFileName,
                    FileTypeChoices = new[] { fileType },
                    DefaultExtension = "zip"
                };

                ExportStatus = "选择保存位置...";
                var result = await topLevel.StorageProvider.SaveFilePickerAsync(options);

                if (result == null)
                {
                    // 用户取消了保存
                    return;
                }

                ExportStatus = "收集文件中...";
                var zipPath = result.TryGetLocalPath() ?? result.Path.ToString();
                await CreateReportZipAsync(zipPath);

                ExportStatus = "导出完成!";

                // 显示成功提示
                try
                {
                    var window = GetTopLevel() as Window;
                    if (window != null)
                    {
                        var notification = new WindowNotificationManager(window)
                        {
                            MaxItems = 3
                        };
                        notification.Show(
                            new Notification("导出成功", $"崩溃报告已保存到:\n{zipPath}", NotificationType.Success));
                    }
                }
                catch
                {
                    // 忽略通知显示失败
                }
            }
            catch (Exception ex)
            {
                ExportStatus = $"导出失败: {ex.Message}";

                try
                {
                    var window = GetTopLevel() as Window;
                    if (window != null)
                    {
                        var notification = new WindowNotificationManager(window)
                        {
                            MaxItems = 3
                        };
                        notification.Show(
                            new Notification("导出失败", ex.Message, NotificationType.Error));
                    }
                }
                catch
                {
                    // 忽略通知显示失败
                }
            }
            finally
            {
                IsExporting = false;
            }
        }

        /// <summary>
        /// 获取顶级窗口
        /// </summary>
        private TopLevel? GetTopLevel()
        {
            try
            {
                // 尝试通过当前视图获取顶级窗口
                if (Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
                {
                    return desktop.MainWindow;
                }

                // 尝试获取所有窗口
                if (Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime lt)
                {
                    return lt.Windows.FirstOrDefault();
                }

                return null;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 创建报告 ZIP 文件 (已优化：后台执行防卡死，增加文件占用容错)
        /// </summary>
        private async Task CreateReportZipAsync(string zipPath)
        {
            var tempDir = Path.Combine(Path.GetTempPath(), $"crash-report-{Guid.NewGuid()}");
            Directory.CreateDirectory(tempDir);

            try
            {
                var gameDir = GameDirectory ?? "";

                // 将耗时的 I/O 操作推入后台线程，防止卡死 UI
                await Task.Run(async () =>
                {
                    // 辅助方法：安全的复制文件
                    void SafeCopy(string source, string dest)
                    {
                        try
                        {
                            if (File.Exists(source))
                            {
                                Directory.CreateDirectory(Path.GetDirectoryName(dest)!);
                                File.Copy(source, dest, true);
                            }
                        }
                        catch { /* 忽略单个文件被占用或无权限的错误 */ }
                    }

                    // 辅助方法：安全更新 UI 状态
                    void UpdateStatus(string status)
                    {
                        Dispatcher.UIThread.Post(() => ExportStatus = status);
                    }

                    // 1. 复制启动器日志
                    UpdateStatus("收集启动器日志...");
                    var launcherLogDir = Path.Combine(gameDir, "logs");
                    if (Directory.Exists(launcherLogDir))
                    {
                        var launcherLogs = Directory.GetFiles(launcherLogDir, "launcher-*.log");
                        foreach (var log in launcherLogs.OrderByDescending(f => File.GetLastWriteTime(f)).Take(5))
                        {
                            SafeCopy(log, Path.Combine(tempDir, "launcher-logs", Path.GetFileName(log)));
                        }
                    }

                    // 2. 复制游戏日志
                    UpdateStatus("收集游戏日志...");
                    var gameLogDir = Path.Combine(gameDir, "logs");
                    if (Directory.Exists(gameLogDir))
                    {
                        SafeCopy(Path.Combine(gameLogDir, "latest.log"), Path.Combine(tempDir, "latest.log"));
                        SafeCopy(Path.Combine(gameLogDir, "debug.log"), Path.Combine(tempDir, "debug.log"));
                    }

                    // 3. 复制崩溃报告
                    UpdateStatus("收集崩溃报告...");
                    var crashReportDir = Path.Combine(gameDir, "crash-reports");
                    if (Directory.Exists(crashReportDir))
                    {
                        var crashReports = Directory.GetFiles(crashReportDir, "*.txt")
                            .OrderByDescending(f => File.GetLastWriteTime(f))
                            .Take(10);

                        foreach (var report in crashReports)
                        {
                            SafeCopy(report, Path.Combine(tempDir, "crash-reports", Path.GetFileName(report)));
                        }
                    }

                    // 4. 复制版本 JSON
                    UpdateStatus("收集版本信息...");
                    if (!string.IsNullOrEmpty(VersionId))
                    {
                        var versionDir = Path.Combine(gameDir, "versions", VersionId);
                        var jsonFile = Path.Combine(versionDir, $"{VersionId}.json");
                        SafeCopy(jsonFile, Path.Combine(tempDir, "versions", VersionId, $"{VersionId}.json"));
                    }

                    // 5. 保存启动参数
                    UpdateStatus("保存启动参数...");
                    if (!string.IsNullOrEmpty(LaunchArguments))
                    {
                        try { await File.WriteAllTextAsync(Path.Combine(tempDir, "launch-args.txt"), LaunchArguments); } catch { }
                    }

                    // 6. 创建元数据文件
                    var metadata = new StringBuilder();
                    metadata.AppendLine("崩溃报告元数据");
                    metadata.AppendLine("================");
                    metadata.AppendLine($"导出时间: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                    metadata.AppendLine($"游戏目录: {gameDir}");
                    metadata.AppendLine($"版本 ID: {VersionId ?? "未知"}");
                    metadata.AppendLine($"系统: {Environment.OSVersion}");
                    metadata.AppendLine($"机器名: {Environment.MachineName}");
                    metadata.AppendLine($"用户名: {Environment.UserName}");
                    try { await File.WriteAllTextAsync(Path.Combine(tempDir, "metadata.txt"), metadata.ToString()); } catch { }

                    // 7. 创建 ZIP 文件
                    UpdateStatus("创建 ZIP 文件...");
                    if (File.Exists(zipPath))
                    {
                        try { File.Delete(zipPath); } catch { }
                    }

                    ZipFile.CreateFromDirectory(tempDir, zipPath, CompressionLevel.Optimal, false);
                });
            }
            finally
            {
                // 清理临时目录
                try
                {
                    if (Directory.Exists(tempDir))
                    {
                        Directory.Delete(tempDir, true);
                    }
                }
                catch { /* 忽略清理错误 */ }
            }
        }

        /// <summary>
        /// 打开URL链接
        /// </summary>
        [RelayCommand]
        private async Task OpenUrlAsync()
        {
            if (!string.IsNullOrEmpty(Url))
            {
                try
                {
                    Process.Start(new ProcessStartInfo(Url) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"无法打开URL: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// 将 QR Code 字节数组转换为 Bitmap 图像
        /// </summary>
        private Bitmap? ConvertQrCodeToBitmap(byte[] qrCodeData)
        {
            if (qrCodeData == null || qrCodeData.Length == 0)
                return null;

            try
            {
                using var stream = new MemoryStream(qrCodeData);
                return new Bitmap(stream);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"QR Code 图像转换失败: {ex.Message}");
                return null;
            }
        }
    }

    /// <summary>
    /// 问题分组视图模型
    /// </summary>
    public class IssueGroupViewModel
    {
        public string Category { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public List<IssueViewModel> Issues { get; set; } = new();
    }

    /// <summary>
    /// 问题视图模型
    /// </summary>
    public class IssueViewModel
    {
        public string Name { get; set; } = string.Empty;
        public IssueSeverity Severity { get; set; }
        public string SeverityText { get; set; } = string.Empty;
        public string SeverityColor { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<SolutionViewModel> Solutions { get; set; } = new();
    }

    /// <summary>
    /// 解决方案视图模型
    /// </summary>
    public class SolutionViewModel
    {
        public string Description { get; set; } = string.Empty;
        public int Priority { get; set; }
        public string ActionType { get; set; } = string.Empty;
    }
}