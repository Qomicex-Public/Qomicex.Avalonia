using Qomicex.Core.Modules.Helpers.LogAnalysis.Analyzers;
using Qomicex.Core.Modules.Helpers.LogAnalysis.Models;
using Qomicex.Core.Modules.Helpers.LogAnalysis.Patterns;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Qomicex.Core.Modules.Helpers.LogAnalysis
{
    /// <summary>
    /// Minecraft 日志分析器主类
    /// 整合所有分析器，提供统一的分析接口
    /// </summary>
    public class MinecraftLogAnalyzer : ILogAnalyzer
    {
        private readonly LogPatternDatabase _patternDatabase;
        private readonly CrashReportAnalyzer _crashReportAnalyzer;
        private readonly JavaExceptionAnalyzer _javaExceptionAnalyzer;
        private readonly ModConflictAnalyzer _modConflictAnalyzer;
        private readonly MemoryIssueAnalyzer _memoryIssueAnalyzer;

        /// <summary>
        /// 初始化日志分析器
        /// </summary>
        /// <param name="externalConfigPath">外部配置文件路径（可选）</param>
        public MinecraftLogAnalyzer(string externalConfigPath = "")
        {
            _patternDatabase = new LogPatternDatabase(externalConfigPath);
            _patternDatabase.LoadPatterns();

            _crashReportAnalyzer = new CrashReportAnalyzer();
            _javaExceptionAnalyzer = new JavaExceptionAnalyzer(_patternDatabase);
            _modConflictAnalyzer = new ModConflictAnalyzer(_patternDatabase);
            _memoryIssueAnalyzer = new MemoryIssueAnalyzer(_patternDatabase);
        }

        /// <summary>
        /// 分析崩溃报告文件
        /// </summary>
        public async Task<LogAnalysisResult> AnalyzeAsync(string filePath)
        {
            try
            {
                var content = await File.ReadAllTextAsync(filePath);
                return await AnalyzeContentAsync(content, filePath);
            }
            catch (Exception ex)
            {
                return new LogAnalysisResult
                {
                    FilePath = filePath,
                    AnalysisTime = DateTime.Now,
                    IsSuccess = false,
                    ErrorMessage = $"读取文件失败: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// 分析日志内容字符串
        /// </summary>
        public Task<LogAnalysisResult> AnalyzeContentAsync(string content, string fileName = "")
        {
            try
            {
                var lines = content.Split(new[] { '\r', '\n' }, StringSplitOptions.None);
                var result = new LogAnalysisResult
                {
                    FilePath = fileName,
                    AnalysisTime = DateTime.Now,
                    IsSuccess = true
                };

                // 1. 使用 CrashReportAnalyzer 解析基本信息
                var crashInfo = _crashReportAnalyzer.AnalyzeContent(content, fileName);
                result.CrashTime = crashInfo.CrashTime;
                result.MinecraftVersion = crashInfo.MinecraftVersion;
                result.ModLoader = crashInfo.ModLoader;
                result.LoadedMods = crashInfo.LoadedMods;
                result.StackTrace = crashInfo.StackTrace;
                result.RawLogExcerpt = crashInfo.RawLogExcerpt;
                result.IsGameCrashed = true; // 既然有崩溃报告，说明游戏崩溃了

                // 2. 使用各个专项分析器分析问题
                var allIssues = new List<DetectedIssue>();

                // Java异常分析
                var javaIssues = _javaExceptionAnalyzer.Analyze(lines);
                allIssues.AddRange(javaIssues);

                // Mod冲突分析
                var modIssues = _modConflictAnalyzer.Analyze(lines);
                allIssues.AddRange(modIssues);

                // 内存问题分析
                var memoryIssues = _memoryIssueAnalyzer.Analyze(lines);
                allIssues.AddRange(memoryIssues);

                // 3. 去重和排序
                result.Issues = DeduplicateAndSortIssues(allIssues);

                return Task.FromResult(result);
            }
            catch (Exception ex)
            {
                return Task.FromResult(new LogAnalysisResult
                {
                    FilePath = fileName,
                    AnalysisTime = DateTime.Now,
                    IsSuccess = false,
                    ErrorMessage = $"分析失败: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// 去重并按严重级别排序
        /// </summary>
        private List<DetectedIssue> DeduplicateAndSortIssues(List<DetectedIssue> issues)
        {
            // 去重：相同PatternId且相同关键信息（如modA/modB组合）认为是同一个问题
            var uniqueIssues = new List<DetectedIssue>();
            
            foreach (var issue in issues)
            {
                bool isDuplicate = uniqueIssues.Any(existing =>
                    IsDuplicateIssue(existing, issue));

                if (!isDuplicate)
                {
                    uniqueIssues.Add(issue);
                }
            }

            // 排序：按严重级别（Critical > Error > Warning > Info），然后按行号
            return uniqueIssues
                .OrderByDescending(i => i.Severity)
                .ThenBy(i => i.LineNumber)
                .ToList();
        }

        /// <summary>
        /// 检查两个Issue是否是重复
        /// </summary>
        private bool IsDuplicateIssue(DetectedIssue existing, DetectedIssue candidate)
        {
            // 不同PatternId也可能是重复（如果实质相同）
            bool isSamePattern = existing.PatternId == candidate.PatternId;
            bool isSimilarPattern = false;

            // 检查是否是相似的模式（如多个依赖缺失相关的模式）
            if (!isSamePattern)
            {
                var dependencyPatterns = new[] { "missing-dependency", "fabric-dependency-missing", "quilt-mod-resolution" };
                if (dependencyPatterns.Contains(existing.PatternId) && dependencyPatterns.Contains(candidate.PatternId))
                    isSimilarPattern = true;

                var errorPatterns = new[] { "fabric-error", "quilt-error", "incompatible-mod-set" };
                if (errorPatterns.Contains(existing.PatternId) && errorPatterns.Contains(candidate.PatternId))
                    isSimilarPattern = true;
            }

            // 行号接近（±10行）认为是同一个问题的多次出现
            if ((isSamePattern || isSimilarPattern) && Math.Abs(existing.LineNumber - candidate.LineNumber) <= 10)
                return true;

            // 对于依赖缺失问题，检查modA和modB是否相同
            if (isSamePattern || isSimilarPattern)
            {
                if (existing.PatternId == "missing-dependency" || 
                    existing.PatternId == "fabric-dependency-missing" ||
                    candidate.PatternId == "missing-dependency" ||
                    candidate.PatternId == "fabric-dependency-missing")
                {
                    var existingModA = existing.CapturedGroups.GetValueOrDefault("modA", "");
                    var existingModB = existing.CapturedGroups.GetValueOrDefault("modB", "");
                    var candidateModA = candidate.CapturedGroups.GetValueOrDefault("modA", "");
                    var candidateModB = candidate.CapturedGroups.GetValueOrDefault("modB", "");

                    // 如果都包含modA和modB，且相同，认为是重复
                    if (!string.IsNullOrEmpty(existingModA) && !string.IsNullOrEmpty(candidateModA) &&
                        existingModA == candidateModA && existingModB == candidateModB)
                        return true;

                    // 如果只有modB（缺少依赖的Mod），且相同，也认为是重复
                    if (string.IsNullOrEmpty(existingModA) && string.IsNullOrEmpty(candidateModA) &&
                        existingModB == candidateModB && !string.IsNullOrEmpty(existingModB))
                        return true;
                }
            }

            // 对于Mod冲突，检查冲突的Mod是否相同
            if (existing.PatternId == "mod-version-conflict")
            {
                var existingModA = existing.CapturedGroups.GetValueOrDefault("modA", "");
                var existingModB = existing.CapturedGroups.GetValueOrDefault("modB", "");
                var candidateModA = candidate.CapturedGroups.GetValueOrDefault("modA", "");
                var candidateModB = candidate.CapturedGroups.GetValueOrDefault("modB", "");

                if (existingModA == candidateModA && existingModB == candidateModB)
                    return true;
            }

            // 对于重复的Mod问题
            if (existing.PatternId == "mod-duplicate")
            {
                var existingMod = existing.CapturedGroups.GetValueOrDefault("modId", "");
                var candidateMod = candidate.CapturedGroups.GetValueOrDefault("modId", "");

                if (existingMod == candidateMod && !string.IsNullOrEmpty(existingMod))
                    return true;
            }

            // 对于通用错误，检查行号接近或匹配文本相似
            if ((existing.PatternId == "fabric-error" || existing.PatternId == "quilt-error") &&
                (candidate.PatternId == "fabric-error" || candidate.PatternId == "quilt-error"))
            {
                // 行号接近
                if (Math.Abs(existing.LineNumber - candidate.LineNumber) <= 10)
                    return true;
                
                // 匹配文本包含相同的关键类名（如都包含 FormattedException）
                if (existing.MatchedText.Contains("FormattedException") && 
                    candidate.MatchedText.Contains("FormattedException"))
                    return true;
            }

            // 检查匹配文本是否完全相同（针对所有模式）
            if (existing.MatchedText.Trim() == candidate.MatchedText.Trim() && 
                existing.PatternId == candidate.PatternId)
                return true;

            return false;
        }

        /// <summary>
        /// 获取崩溃报告目录中的所有崩溃报告文件
        /// </summary>
        public static List<string> GetCrashReportFiles(string gameDir)
        {
            var crashDir = Path.Combine(gameDir, "crash-reports");
            if (!Directory.Exists(crashDir))
            {
                return new List<string>();
            }

            return Directory.GetFiles(crashDir, "*.txt")
                .OrderByDescending(f => File.GetLastWriteTime(f))
                .ToList();
        }

        /// <summary>
        /// 获取最近的崩溃报告文件
        /// </summary>
        public static string? GetLatestCrashReport(string gameDir)
        {
            var files = GetCrashReportFiles(gameDir);
            return files.FirstOrDefault();
        }

        /// <summary>
        /// 获取最近N天内的崩溃报告
        /// </summary>
        public static List<string> GetRecentCrashReports(string gameDir, int days = 7)
        {
            var cutoff = DateTime.Now.AddDays(-days);
            return GetCrashReportFiles(gameDir)
                .Where(f => File.GetLastWriteTime(f) >= cutoff)
                .ToList();
        }

        /// <summary>
        /// 生成分析报告摘要
        /// </summary>
        public static string GenerateSummary(LogAnalysisResult result)
        {
            if (!result.IsSuccess)
            {
                return $"分析失败: {result.ErrorMessage}";
            }

            var summary = new List<string>
            {
                $"Minecraft版本: {result.MinecraftVersion}",
                $"Mod加载器: {result.ModLoader}",
                $"加载Mod数: {result.LoadedMods.Count}",
                $"检测到问题: {result.Issues.Count}个"
            };

            if (result.Issues.Count > 0)
            {
                var criticalCount = result.Issues.Count(i => i.Severity == IssueSeverity.Critical);
                var errorCount = result.Issues.Count(i => i.Severity == IssueSeverity.Error);
                var warningCount = result.Issues.Count(i => i.Severity == IssueSeverity.Warning);

                if (criticalCount > 0)
                    summary.Add($"  - 严重问题: {criticalCount}个");
                if (errorCount > 0)
                    summary.Add($"  - 错误: {errorCount}个");
                if (warningCount > 0)
                    summary.Add($"  - 警告: {warningCount}个");

                // 问题分类统计
                var categoryGroups = result.Issues
                    .GroupBy(i => i.Category)
                    .Select(g => $"{GetCategoryName(g.Key)}({g.Count()})")
                    .ToList();
                
                summary.Add($"  - 问题类型: {string.Join(", ", categoryGroups)}");
            }

            return string.Join(Environment.NewLine, summary);
        }

        /// <summary>
        /// 获取分类的本地化名称
        /// </summary>
        private static string GetCategoryName(IssueCategory category)
        {
            return category switch
            {
                IssueCategory.Memory => "内存",
                IssueCategory.ModConflict => "Mod冲突",
                IssueCategory.JavaRelated => "Java相关",
                IssueCategory.Resource => "资源",
                IssueCategory.Performance => "性能",
                _ => "其他"
            };
        }

        /// <summary>
        /// 获取首要解决方案（优先级最高的第一个解决方案）
        /// </summary>
        public static SuggestedSolution? GetPrimarySolution(LogAnalysisResult result)
        {
            return result.Issues
                .OrderByDescending(i => i.Severity)
                .SelectMany(i => i.Solutions)
                .OrderBy(s => s.Priority)
                .FirstOrDefault();
        }

        /// <summary>
        /// 获取所有建议的解决方案（按优先级排序）
        /// </summary>
        public static List<SuggestedSolution> GetAllSolutions(LogAnalysisResult result)
        {
            return result.Issues
                .SelectMany(i => i.Solutions)
                .OrderBy(s => s.Priority)
                .ToList();
        }

        /// <summary>
        /// 获取指定类别的所有问题
        /// </summary>
        public static List<DetectedIssue> GetIssuesByCategory(LogAnalysisResult result, IssueCategory category)
        {
            return result.Issues
                .Where(i => i.Category == category)
                .ToList();
        }

        /// <summary>
        /// 获取指定严重级别的所有问题
        /// </summary>
        public static List<DetectedIssue> GetIssuesBySeverity(LogAnalysisResult result, IssueSeverity severity)
        {
            return result.Issues
                .Where(i => i.Severity == severity)
                .ToList();
        }

        /// <summary>
        /// 获取Mod冲突摘要
        /// </summary>
        public string GetModConflictSummary(LogAnalysisResult result)
        {
            var modIssues = result.Issues.Where(i => i.Category == IssueCategory.ModConflict).ToList();
            return ModConflictAnalyzer.ExtractConflictSummary(modIssues);
        }

        /// <summary>
        /// 获取内存使用摘要
        /// </summary>
        public string GetMemorySummary(LogAnalysisResult result)
        {
            var memoryIssues = result.Issues.Where(i => i.Category == IssueCategory.Memory).ToList();
            return MemoryIssueAnalyzer.GenerateMemorySummary(memoryIssues);
        }
    }
}
