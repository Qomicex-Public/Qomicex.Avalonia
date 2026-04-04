using Qomicex.Core.Modules.Helpers;
using Qomicex.Core.Modules.Helpers.LogAnalysis;
using Qomicex.Core.Modules.Helpers.LogAnalysis.Models;
using Qomicex.Core.Modules.Helpers.MultiPlatforms;
using Qomicex.Core.Modules.Launcher;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Qomicex.Core.DataModules;

namespace Qomicex.Launcher.Helpers
{
    /// <summary>
    /// 游戏启动辅助类 - 处理进程管理和日志记录
    /// </summary>
    public class LaunchHelper
    {
        public event Action<string>? OnOutput;
        public event Action<string>? OnError;
        public event Action<int>? OnExited;
        public event Action<string>? OnCrashDetected;
        public event Action<LogAnalysisResult>? OnCrashAnalyzed;

        private Process? _process;
        private DateTime _startTime;
        private string? _logFilePath;
        private DateTime _logDate;
        private string? _gameDir;
        private bool _crashAnalysisInProgress;
        private bool _consoleCrashDetected;
        private bool _isManualStop;
        private StringBuilder _consoleOutputBuffer = new StringBuilder();

        private Core.Modules.Launcher.Launcher _coreLauncher;
        private MinecraftLogAnalyzer _logAnalyzer;

        public LaunchHelper()
        {
            _coreLauncher = new Core.Modules.Launcher.Launcher();
            _logAnalyzer = new MinecraftLogAnalyzer();
        }

        /// <summary>
        /// 启动游戏
        /// </summary>
        public bool Launch(Core.Modules.Launcher.Launcher.LauncherParam param, string launcherName)
        {
            try
            {
                // 准备日志文件
                PrepareLogFile(param.GameDir);
                Log($"========== 启动游戏 {param.Version} ({DateTime.Now:yyyy-MM-dd HH:mm:ss}) ==========");

                // 执行启动前检查
                if (!PerformPreLaunchChecks(param))
                {
                    return false;
                }

                // 解压Natives
                string versionDir = Path.Combine(param.GameDir, "versions", param.Version);
                string jsonPath = Path.Combine(versionDir, $"{param.Version}.json");
                bool isSuccess = _coreLauncher.UnzipNatives(jsonPath, param.GameDir, versionDir);
                if (!isSuccess)
                {
                    Log("解压Natives失败，请检查版本文件或游戏目录是否正确。", LogLevels.ERROR);
                    throw new Exception("解压Natives失败，请检查版本文件或游戏目录是否正确。");
                }

                // 获取启动参数字符串
                string paramString = _coreLauncher.SelectParam(param, launcherName);

                // 保存游戏目录以便崩溃分析
                _gameDir = param.GameDir;

                // 启动游戏进程
                _startTime = DateTime.Now;
                return StartGameProcess(param.Java.Path, paramString, param.GameDir);
            }
            catch (Exception ex)
            {
                string errorMessage = $"启动失败: {ex.Message}\n\n详情:\n{ex}";
                Log("[FATAL] " + errorMessage);
                OnError?.Invoke(errorMessage);
                return false;
            }
        }

        /// <summary>
        /// 终止游戏进程
        /// </summary>
        public void KillGame()
        {
            try
            {
                if (_process != null && !_process.HasExited)
                {
                    Log("手动结束游戏进程", LogLevels.INFO);
                    _isManualStop = true;
                    _process.Kill();
                }
            }
            catch (Exception ex)
            {
                Log("结束进程失败: " + ex.Message, LogLevels.ERROR);
                OnError?.Invoke($"结束游戏进程失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 执行启动前检查
        /// </summary>
        private bool PerformPreLaunchChecks(Core.Modules.Launcher.Launcher.LauncherParam param)
        {
            // 检查Java版本
            var majorVersion = GeneralHelper.GetMinecraftRequireJavaVersion(param.Version, param.GameDir);
            var currentJavaVersion = GeneralHelper.GetNormalizedMajorVersion(
                GeneralHelper.GetJavaVersion(param.Java.Path));
            Log($"当前Java版本ID: {currentJavaVersion}, Minecraft版本要求的Java版本: {majorVersion}", LogLevels.INFO);

            if (majorVersion != "Unknown" && currentJavaVersion < int.Parse(majorVersion))
            {
                string errorMessage = $"当前Java版本({currentJavaVersion})不满足Minecraft版本({param.Version})的要求({majorVersion})。请安装合适的Java版本。";
                Log(errorMessage, LogLevels.ERROR);
                throw new Exception(errorMessage);
            }

            // 检查内存设置
            var physicalMemory = SystemMemoryHelper.GetTotalPhysicalMemory();
            if ((int)physicalMemory < int.Parse(param.MaxMemory) || int.Parse(param.MaxMemory) <= 256)
            {
                Log($"分配的内存({param.MaxMemory}MB)超过了物理内存({physicalMemory}MB)或小于最低要求(256MB)，请检查设置。", LogLevels.ERROR);
                throw new Exception($"分配的内存({param.MaxMemory}MB)超过了物理内存({physicalMemory}MB)或小于最低要求(256MB)，请检查设置。");
            }

            return true;
        }

        /// <summary>
        /// 启动游戏进程
        /// </summary>
        private bool StartGameProcess(string javaPath, string arguments, string gameDir)
        {
            _process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = javaPath,
                    Arguments = arguments,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                },
                EnableRaisingEvents = true
            };

            _process.OutputDataReceived += (s, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                {
                    Log("[INFO] " + e.Data);
                    OnOutput?.Invoke(e.Data);
                    CheckForCrash(e.Data);
                }
            };

            _process.ErrorDataReceived += (s, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                {
                    Log("[ERR] " + e.Data);
                    OnError?.Invoke(e.Data);
                    CheckForCrash(e.Data);
                }
            };

            _process.Exited += async (s, e) =>
            {
                Log($"游戏进程退出，代码: {_process.ExitCode}", LogLevels.INFO);
                OnExited?.Invoke(_process.ExitCode);

                // 手动停止时跳过崩溃检测
                if (_isManualStop)
                {
                    Log("[INFO] 手动停止，跳过崩溃检测", LogLevels.INFO);
                    return;
                }

                // 读取崩溃日志
                string? crashLog = CheckCrashReport(gameDir);
                if (!string.IsNullOrEmpty(crashLog))
                {
                    OnCrashDetected?.Invoke(crashLog);
                }
                // 如果从控制台输出了检测到崩溃但没有崩溃报告文件，也进行分析
                else if (_consoleCrashDetected && _process.ExitCode != 0)
                {
                    Log("[CRASH] 从控制台输出检测到崩溃，开始分析...", LogLevels.INFO);

                    // 触发崩溃检测事件，传递控制台输出
                    string consoleOutput = _consoleOutputBuffer.ToString();
                    if (!string.IsNullOrEmpty(consoleOutput))
                    {
                        OnCrashDetected?.Invoke(consoleOutput);
                    }

                    await AnalyzeConsoleCrashAsync();
                }
                // 即使没检测到崩溃输出，但退出代码非0，也应该分析日志
                else if (_process.ExitCode != 0)
                {
                    Log($"[CRASH] 游戏异常退出 (代码: {_process.ExitCode})，尝试分析日志...", LogLevels.INFO);
                    await AnalyzeLatestLogAsync(gameDir);
                }
                CleanupOldCrashReports(gameDir, 3);
            };

            _process.Start();
            _process.BeginOutputReadLine();
            _process.BeginErrorReadLine();

            return true;
        }

        #region Logging and Crash Detection

        private void Log(string msg, string level)
        {
            Log(msg);
        }

        private void Log(string message)
        {
            string line = $"[{DateTime.Now:HH:mm:ss}] {message}";
            Debug.WriteLine(line);

            if (_logFilePath == null) return;

            try
            {
                // 每天换新文件
                if (DateTime.Now.Date != _logDate)
                {
                    PrepareLogFile(Path.GetDirectoryName(Path.GetDirectoryName(_logFilePath)) ?? ".");
                }

                File.AppendAllText(_logFilePath, line + Environment.NewLine);
            }
            catch
            {
                Debug.WriteLine("[WARN]写出崩溃日志文件失败");
            }
        }

        private void PrepareLogFile(string gameDir)
        {
            string logDir = Path.Combine(gameDir, "logs");
            if (!Directory.Exists(logDir)) Directory.CreateDirectory(logDir);

            _logDate = DateTime.Now.Date;
            _logFilePath = Path.Combine(logDir, $"launcher-{_logDate:yyyy-MM-dd}.log");

            if (!File.Exists(_logFilePath))
            {
                File.WriteAllText(_logFilePath, $"==== 创建日志文件 {DateTime.Now:yyyy-MM-dd HH:mm:ss} ====\n");
            }
        }

        private void CheckForCrash(string line)
        {
            if (string.IsNullOrWhiteSpace(line)) return;

            // 记录控制台输出用于后续分析
            _consoleOutputBuffer.AppendLine(line);

            // 关键字判定，尽量减少误报
            if (line.StartsWith("Exception in thread") ||
                line.Contains("A detailed walkthrough of the error") ||
                line.Contains("Caused by:") ||
                line.Contains("at ") && (
                    line.Contains("java.lang.") ||
                    line.Contains("java.io.") ||
                    line.Contains("java.util.") ||
                    line.Contains("java.net.") ||
                    line.Contains("com.") ||
                    line.Contains("org.") ||
                    line.Contains("net.") ||
                    line.Contains("me.")))
            {
                Log("[CRASH-OUT] " + line, LogLevels.INFO);
                _consoleCrashDetected = true;
            }
        }

        /// <summary>
        /// 从控制台输出分析崩溃（当没有崩溃报告文件时使用）
        /// </summary>
        private async Task AnalyzeConsoleCrashAsync()
        {
            if (_crashAnalysisInProgress) return;

            try
            {
                _crashAnalysisInProgress = true;

                string consoleContent = _consoleOutputBuffer.ToString();
                if (string.IsNullOrWhiteSpace(consoleContent))
                {
                    Log("[ANALYSIS] 控制台输出为空，无法分析", LogLevels.WARN);
                    return;
                }

                Log("[ANALYSIS] 开始分析控制台输出中的崩溃...", LogLevels.INFO);

                // 使用 MinecraftLogAnalyzer 分析控制台输出
                var result = await _logAnalyzer.AnalyzeContentAsync(consoleContent, "console-output");

                if (result.IsSuccess)
                {
                    Log($"[ANALYSIS] 控制台崩溃分析完成，发现 {result.Value.Issues.Count} 个问题", LogLevels.INFO);
                    OnCrashAnalyzed?.Invoke(result.Value);
                }
                else
                {
                    Log($"[ANALYSIS] 控制台崩溃分析失败: {result.Error}", LogLevels.ERROR);
                }
            }
            catch (Exception ex)
            {
                Log($"[ANALYSIS] 控制台分析过程出错: {ex.Message}", LogLevels.ERROR);
            }
            finally
            {
                _crashAnalysisInProgress = false;
            }
        }

        /// <summary>
        /// 分析 latest.log 文件
        /// </summary>
        private async Task AnalyzeLatestLogAsync(string gameDir)
        {
            if (_crashAnalysisInProgress) return;

            try
            {
                _crashAnalysisInProgress = true;

                string logPath = Path.Combine(gameDir, "logs", "latest.log");
                if (!File.Exists(logPath))
                {
                    Log("[ANALYSIS] latest.log 文件不存在，无法分析", LogLevels.WARN);
                    return;
                }

                Log("[ANALYSIS] 开始分析 latest.log...", LogLevels.INFO);

                // 读取最后 500 行日志用于分析
                string logContent = await ReadLastLinesAsync(logPath, 500);

                // 使用 MinecraftLogAnalyzer 分析日志
                var result = await _logAnalyzer.AnalyzeContentAsync(logContent, logPath);

                if (result.IsSuccess)
                {
                    Log($"[ANALYSIS] 日志分析完成，发现 {result.Value.Issues.Count} 个问题", LogLevels.INFO);
                    OnCrashAnalyzed?.Invoke(result.Value);
                }
                else
                {
                    Log($"[ANALYSIS] 日志分析失败: {result.Error}", LogLevels.ERROR);
                }
            }
            catch (Exception ex)
            {
                Log($"[ANALYSIS] 日志分析过程出错: {ex.Message}", LogLevels.ERROR);
            }
            finally
            {
                _crashAnalysisInProgress = false;
            }
        }

        /// <summary>
        /// 读取文件最后 N 行
        /// </summary>
        private async Task<string> ReadLastLinesAsync(string filePath, int lineCount)
        {
            try
            {
                // 使用 FileStream 和 StreamReader 高效读取
                using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var sr = new StreamReader(fs);

                // 简单方案：读取所有行再取最后 N 行
                var lines = new List<string>();
                string? line;
                while ((line = await sr.ReadLineAsync()) != null)
                {
                    lines.Add(line);
                    if (lines.Count > lineCount * 2)
                    {
                        // 保持窗口大小，移除前一半
                        lines.RemoveRange(0, lineCount);
                    }
                }

                // 只保留最后 N 行
                if (lines.Count > lineCount)
                {
                    lines = lines.Skip(lines.Count - lineCount).ToList();
                }

                return string.Join(Environment.NewLine, lines);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"读取文件最后几行失败: {ex.Message}");
                // 降级方案：直接读取全部内容
                try
                {
                    return await File.ReadAllTextAsync(filePath);
                }
                catch
                {
                    return string.Empty;
                }
            }
        }

        private string? CheckCrashReport(string gameDir)
        {
            string crashDir = Path.Combine(gameDir, "crash-reports");
            if (!Directory.Exists(crashDir)) return null;

            var recent = Directory.GetFiles(crashDir, "*.txt")
                .Where(f => File.GetLastWriteTime(f) >= _startTime.AddSeconds(-2)) // 容错 2 秒
                .OrderByDescending(f => File.GetLastWriteTime(f));

            var latest = recent.FirstOrDefault();
            if (latest != null)
            {
                try
                {
                    string content = File.ReadAllText(latest);
                    Log("[CRASH-REPORT] " + latest, LogLevels.INFO);
                    Log(content, LogLevels.INFO);
                    OnCrashDetected?.Invoke($"检测到崩溃报告: {latest}\n\n{content}");

                    // 分析崩溃报告
                    _ = AnalyzeCrashReportAsync(latest, content);

                    return content;
                }
                catch (Exception ex)
                {
                    Log("读取崩溃报告失败: " + ex.Message, LogLevels.ERROR);
                    OnError?.Invoke($"读取崩溃报告失败: {ex.Message}");
                    return null;
                }
            }
            return null;
        }

        /// <summary>
        /// 分析崩溃报告并触发分析完成事件
        /// </summary>
        private async Task AnalyzeCrashReportAsync(string filePath, string content)
        {
            if (_crashAnalysisInProgress) return;

            try
            {
                _crashAnalysisInProgress = true;

                // 使用 MinecraftLogAnalyzer 分析崩溃报告
                var result = await _logAnalyzer.AnalyzeContentAsync(content, filePath);

                if (result.IsSuccess)
                {
                    Log($"[ANALYSIS] 崩溃分析完成，发现 {result.Value.Issues.Count} 个问题", LogLevels.INFO);
                    OnCrashAnalyzed?.Invoke(result.Value);
                }
                else
                {
                    Log($"[ANALYSIS] 崩溃分析失败: {result.Error}", LogLevels.ERROR);
                }
            }
            catch (Exception ex)
            {
                Log($"[ANALYSIS] 分析过程出错: {ex.Message}", LogLevels.ERROR);
            }
            finally
            {
                _crashAnalysisInProgress = false;
            }
        }

        private void CleanupOldCrashReports(string gameDir, int days = 3)
        {
            string crashDir = Path.Combine(gameDir, "crash-reports");
            if (!Directory.Exists(crashDir)) return;

            var cutoff = DateTime.Now.AddDays(-days);
            var oldReports = Directory.GetFiles(crashDir, "*.txt")
                .Where(f => File.GetLastWriteTime(f) < cutoff);

            foreach (var file in oldReports)
            {
                try
                {
                    File.Delete(file);
                    Debug.WriteLine($"已删除过期崩溃日志: {file}");
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"删除崩溃日志失败: {file}, 错误: {ex.Message}");
                }
            }
        }

        #endregion

        #region Log Levels

        public struct LogLevels
        {
            public const string DEBUG = "DEBUG";
            public const string INFO = "INFO";
            public const string WARN = "WARN";
            public const string ERROR = "ERROR";
            public const string FATAL = "FATAL";
        }

        #endregion
    }
}
