using Qomicex.Core.Modules.Helpers.LogAnalysis.Models;
using Qomicex.Core.Modules.Helpers.LogAnalysis.Patterns;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Qomicex.Core.Modules.Helpers.LogAnalysis.Analyzers
{
    /// <summary>
    /// 内存问题分析器
    /// 检测OOM错误、GC问题、内存泄漏
    /// </summary>
    public class MemoryIssueAnalyzer
    {
        private readonly LogPatternDatabase _patternDatabase;

        public MemoryIssueAnalyzer(LogPatternDatabase patternDatabase)
        {
            _patternDatabase = patternDatabase;
        }

        /// <summary>
        /// 分析内存相关问题
        /// </summary>
        public List<DetectedIssue> Analyze(string[] lines)
        {
            var issues = new List<DetectedIssue>();

            for (int i = 0; i < lines.Length; i++)
            {
                var line = lines[i];
                
                // 使用模式数据库匹配
                var matches = _patternDatabase.MatchPatterns(line, i + 1);
                foreach (var match in matches)
                {
                    // 只处理内存类别的问题
                    if (match.Pattern.Category == IssueCategory.Memory)
                    {
                        var issue = CreateDetectedIssue(match);
                        
                        // 为内存问题添加上下文
                        EnrichMemoryIssueContext(issue, lines, i);

                        // 去重
                        if (!issues.Any(existing => 
                            existing.PatternId == issue.PatternId && 
                            existing.LineNumber == issue.LineNumber))
                        {
                            issues.Add(issue);
                        }
                    }
                }
            }

            // 额外的启发式内存分析
            AnalyzeHeuristicMemoryIssues(lines, issues);

            return issues;
        }

        /// <summary>
        /// 分析单行
        /// </summary>
        public List<DetectedIssue> AnalyzeLine(string line, int lineNumber)
        {
            var matches = _patternDatabase.MatchPatterns(line, lineNumber);
            return matches
                .Where(m => m.Pattern.Category == IssueCategory.Memory)
                .Select(CreateDetectedIssue)
                .ToList();
        }

        /// <summary>
        /// 启发式内存分析
        /// </summary>
        private void AnalyzeHeuristicMemoryIssues(string[] lines, List<DetectedIssue> issues)
        {
            // 分析GC日志（如果有的话）
            var gcLines = lines.Where(l => 
                l.Contains("[GC") || 
                l.Contains("Full GC") ||
                l.Contains("GC pause")).ToList();

            if (gcLines.Count > 10)
            {
                // 频繁的GC可能表示内存压力
                var firstGcLine = gcLines.First();
                var lineIndex = Array.IndexOf(lines, firstGcLine) + 1;
                
                // 检查是否已经有内存问题被报告
                if (!issues.Any(i => i.Category == IssueCategory.Memory))
                {
                    issues.Add(new DetectedIssue
                    {
                        PatternId = "frequent-gc",
                        Name = "频繁垃圾回收",
                        Category = IssueCategory.Memory,
                        Severity = IssueSeverity.Warning,
                        MatchedText = firstGcLine,
                        LineNumber = lineIndex,
                        Solutions = new List<SuggestedSolution>
                        {
                            new SuggestedSolution
                            {
                                Priority = 1,
                                Description = "检测到频繁的垃圾回收，可能是内存分配不足",
                                ActionType = "IncreaseMemory"
                            },
                            new SuggestedSolution
                            {
                                Priority = 2,
                                Description = "考虑安装内存优化Mod（如FerriteCore、ModernFix、LazyDFU）",
                                ActionType = "InstallOptimizationMod"
                            }
                        }
                    });
                }
            }

            // 分析内存使用趋势（从GC日志中提取）
            var memoryTrend = AnalyzeMemoryTrend(gcLines);
            if (memoryTrend.IsCritical)
            {
                if (!issues.Any(i => i.PatternId == "memory-trend-critical"))
                {
                    issues.Add(new DetectedIssue
                    {
                        PatternId = "memory-trend-critical",
                        Name = "内存使用趋势危险",
                        Category = IssueCategory.Memory,
                        Severity = IssueSeverity.Warning,
                        MatchedText = "内存使用持续增长，可能导致崩溃",
                        LineNumber = 0,
                        Solutions = new List<SuggestedSolution>
                        {
                            new SuggestedSolution
                            {
                                Priority = 1,
                                Description = $"检测到内存使用持续高位（平均{memoryTrend.AverageMemory}MB），建议增加内存分配",
                                ActionType = "IncreaseMemory"
                            }
                        }
                    });
                }
            }
        }

        /// <summary>
        /// 为内存问题添加上下文
        /// </summary>
        private void EnrichMemoryIssueContext(DetectedIssue issue, string[] lines, int lineIndex)
        {
            // 对于OOM错误，提取内存分配信息
            if (issue.PatternId.Contains("out-of-memory"))
            {
                // 查找GC日志中的内存信息
                for (int i = Math.Max(0, lineIndex - 50); i < lineIndex; i++)
                {
                    var line = lines[i];
                    
                    // 尝试提取已用内存信息
                    var memoryMatch = Regex.Match(line, @"(\d+)M->(\d+)M\((\d+)M\)");
                    if (memoryMatch.Success)
                    {
                        issue.CapturedGroups["memoryBeforeGc"] = memoryMatch.Groups[1].Value;
                        issue.CapturedGroups["memoryAfterGc"] = memoryMatch.Groups[2].Value;
                        issue.CapturedGroups["memoryTotal"] = memoryMatch.Groups[3].Value;
                        break;
                    }
                }

                // 查找当前内存设置（从前面几行）
                for (int i = Math.Max(0, lineIndex - 100); i < lineIndex; i++)
                {
                    var line = lines[i];
                    if (line.Contains("-Xmx"))
                    {
                        var match = Regex.Match(line, @"-Xmx(\d+)");
                        if (match.Success)
                        {
                            var currentMemory = int.Parse(match.Groups[1].Value);
                            // 如果是M后缀，需要转换
                            if (line.Contains("-Xmx") && line.Contains("M"))
                            {
                                issue.CapturedGroups["currentMemory"] = currentMemory.ToString();
                                issue.CapturedGroups["recommendedMemory"] = (currentMemory * 2).ToString();
                            }
                            else if (line.Contains("G"))
                            {
                                issue.CapturedGroups["currentMemory"] = (currentMemory * 1024).ToString();
                                issue.CapturedGroups["recommendedMemory"] = (currentMemory * 2 * 1024).ToString();
                            }
                        }
                        break;
                    }
                }

                // 如果没有找到当前内存设置，使用默认值
                if (!issue.CapturedGroups.ContainsKey("currentMemory"))
                {
                    issue.CapturedGroups["currentMemory"] = "2048";
                    issue.CapturedGroups["recommendedMemory"] = "4096";
                }
            }

            // 对于Metaspace问题，记录Metaspace使用
            if (issue.PatternId == "out-of-memory-metaspace")
            {
                for (int i = Math.Max(0, lineIndex - 30); i < lineIndex; i++)
                {
                    var line = lines[i];
                    var metaspaceMatch = Regex.Match(line, @"Metaspace.*?(\d+)K");
                    if (metaspaceMatch.Success)
                    {
                        issue.CapturedGroups["metaspaceUsed"] = metaspaceMatch.Groups[1].Value;
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// 分析内存趋势
        /// </summary>
        private MemoryTrendInfo AnalyzeMemoryTrend(List<string> gcLines)
        {
            var memoryUsages = new List<int>();
            
            foreach (var line in gcLines)
            {
                // 匹配 GC 日志中的内存信息
                // 格式如: "[GC (Allocation Failure)  1234M->567M(2048M), 0.1234567 secs]"
                var match = Regex.Match(line, @"(\d+)M->\d+M\((\d+)M\)");
                if (match.Success)
                {
                    if (int.TryParse(match.Groups[1].Value, out var usedMemory))
                    {
                        memoryUsages.Add(usedMemory);
                    }
                }
            }

            if (memoryUsages.Count < 5)
            {
                return new MemoryTrendInfo { IsCritical = false };
            }

            var averageMemory = (int)memoryUsages.Average();
            var maxMemory = memoryUsages.Max();
            var recentAverage = (int)memoryUsages.TakeLast(5).Average();
            
            // 判断是否为危险趋势
            // 如果最近5次的平均值比总体平均值高20%，且最大值超过3000MB
            bool isCritical = recentAverage > averageMemory * 1.2 && maxMemory > 3000;

            return new MemoryTrendInfo
            {
                IsCritical = isCritical,
                AverageMemory = averageMemory,
                MaxMemory = maxMemory,
                RecentAverage = recentAverage
            };
        }

        /// <summary>
        /// 从匹配结果创建DetectedIssue
        /// </summary>
        private DetectedIssue CreateDetectedIssue(PatternMatchResult match)
        {
            var pattern = match.Pattern;
            
            var issue = new DetectedIssue
            {
                PatternId = pattern.Id,
                Name = _patternDatabase.GetLocalizedName(pattern, "zh"),
                Category = pattern.Category,
                Severity = pattern.Severity,
                MatchedText = match.MatchedText,
                LineNumber = match.LineNumber,
                CapturedGroups = match.CapturedGroups,
                Solutions = new List<SuggestedSolution>()
            };

            // 填充解决方案中的变量
            foreach (var solution in pattern.Solutions)
            {
                var description = solution.Description;
                
                // 替换捕获组变量
                foreach (var group in match.CapturedGroups)
                {
                    description = description.Replace($"{{{group.Key}}}", group.Value);
                }

                // 替换参数变量
                foreach (var param in solution.Parameters)
                {
                    description = description.Replace($"{{{param.Key}}}", param.Value?.ToString() ?? "");
                }

                issue.Solutions.Add(new SuggestedSolution
                {
                    Priority = solution.Priority,
                    Description = description,
                    ActionType = solution.ActionType,
                    Parameters = solution.Parameters ?? new Dictionary<string, object>()
                });
            }

            return issue;
        }

        /// <summary>
        /// 内存趋势信息
        /// </summary>
        private class MemoryTrendInfo
        {
            public bool IsCritical { get; set; }
            public int AverageMemory { get; set; }
            public int MaxMemory { get; set; }
            public int RecentAverage { get; set; }
        }

        /// <summary>
        /// 生成内存使用摘要
        /// </summary>
        public static string GenerateMemorySummary(List<DetectedIssue> memoryIssues)
        {
            if (memoryIssues.Count == 0) return "内存使用正常";

            var criticalIssues = memoryIssues.Where(i => i.Severity == IssueSeverity.Critical).ToList();
            var warningIssues = memoryIssues.Where(i => i.Severity == IssueSeverity.Warning).ToList();

            var summary = new List<string>();

            if (criticalIssues.Any(i => i.PatternId.Contains("heap")))
                summary.Add("堆内存不足（严重）");
            else if (criticalIssues.Any(i => i.PatternId.Contains("metaspace")))
                summary.Add("Metaspace内存不足（严重）");

            if (warningIssues.Any(i => i.PatternId == "frequent-gc"))
                summary.Add("频繁GC（警告）");

            if (warningIssues.Any(i => i.PatternId == "memory-trend-critical"))
                summary.Add("内存趋势危险（警告）");

            return string.Join(", ", summary);
        }
    }
}
