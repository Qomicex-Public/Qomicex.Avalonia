using Qomicex.Core.Modules.Helpers.LogAnalysis.Models;
using Qomicex.Core.Modules.Helpers.LogAnalysis.Patterns;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Qomicex.Core.Modules.Helpers.LogAnalysis.Analyzers
{
    /// <summary>
    /// Mod冲突分析器
    /// 检测重复Mod、版本冲突、缺失依赖
    /// </summary>
    public class ModConflictAnalyzer
    {
        private readonly LogPatternDatabase _patternDatabase;

        public ModConflictAnalyzer(LogPatternDatabase patternDatabase)
        {
            _patternDatabase = patternDatabase;
        }

        /// <summary>
        /// 分析Mod相关冲突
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
                    // 只处理Mod冲突类别的问题
                    if (match.Pattern.Category == IssueCategory.ModConflict)
                    {
                        var issue = CreateDetectedIssue(match);
                        
                        // 为特定问题添加额外上下文（更新捕获组）
                        EnrichIssueContext(issue, lines, i);
                        
                        // 在上下文增强后填充解决方案（使用正确的变量值）
                        FillSolutions(issue, match.Pattern);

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

            // 额外的启发式分析
            AnalyzeHeuristicIssues(lines, issues);

            return issues;
        }

        /// <summary>
        /// 分析单行
        /// </summary>
        public List<DetectedIssue> AnalyzeLine(string line, int lineNumber)
        {
            var matches = _patternDatabase.MatchPatterns(line, lineNumber);
            return matches
                .Where(m => m.Pattern.Category == IssueCategory.ModConflict)
                .Select(CreateDetectedIssue)
                .ToList();
        }

        /// <summary>
        /// 启发式分析其他Mod问题
        /// </summary>
        private void AnalyzeHeuristicIssues(string[] lines, List<DetectedIssue> issues)
        {
            // 检查是否有大量Mod加载失败的迹象
            var failedModLines = lines.Where(l => 
                l.Contains("failed to load") || 
                l.Contains("Failed to create mod instance") ||
                l.Contains("Could not create mod instance")).ToList();

            if (failedModLines.Count > 5)
            {
                // 可能是系统性问题，而不是单个Mod问题
                var firstLine = failedModLines.First();
                var lineIndex = System.Array.IndexOf(lines, firstLine) + 1;
                
                issues.Add(new DetectedIssue
                {
                    PatternId = "multiple-mods-failed",
                    Name = "多个Mod加载失败",
                    Category = IssueCategory.ModConflict,
                    Severity = IssueSeverity.Critical,
                    MatchedText = firstLine,
                    LineNumber = lineIndex,
                    Solutions = new List<SuggestedSolution>
                    {
                        new SuggestedSolution
                        {
                            Priority = 1,
                            Description = $"检测到 {failedModLines.Count} 个Mod加载失败，可能是Java版本或Mod Loader版本不兼容",
                            ActionType = "CheckCompatibility"
                        }
                    }
                });
            }

            // 检查版本隔离问题（排除已处理的Mod冲突行）
            var versionLines = lines.Where(l => 
                (l.Contains("version mismatch") || 
                 (l.Contains("incompatible with") && !l.Contains("mods are incompatible")) ||
                 l.Contains("requires Minecraft")) &&
                !issues.Any(i => i.MatchedText.Contains(l.Trim()))).ToList();

            foreach (var line in versionLines)
            {
                if (!issues.Any(i => i.MatchedText == line))
                {
                    var lineIndex = System.Array.IndexOf(lines, line) + 1;
                    issues.Add(new DetectedIssue
                    {
                        PatternId = "version-mismatch",
                        Name = "Mod版本不匹配",
                        Category = IssueCategory.ModConflict,
                        Severity = IssueSeverity.Error,
                        MatchedText = line,
                        LineNumber = lineIndex,
                        Solutions = new List<SuggestedSolution>
                        {
                            new SuggestedSolution
                            {
                                Priority = 1,
                                Description = "Mod与当前游戏版本不兼容，请更新Mod或寻找适配版本",
                                ActionType = "UpdateMod"
                            }
                        }
                    });
                }
            }
        }

        /// <summary>
        /// 为Issue添加上下文信息
        /// </summary>
        private void EnrichIssueContext(DetectedIssue issue, string[] lines, int lineIndex)
        {
            // 对于依赖缺失问题，尝试找到更详细的错误信息
            if (issue.PatternId == "missing-dependency")
            {
                // 检查后续几行是否有更多细节
                for (int i = lineIndex + 1; i < lines.Length && i < lineIndex + 10; i++)
                {
                    var line = lines[i];
                    if (line.Contains("Required by:") || line.Contains("required by:"))
                    {
                        issue.CapturedGroups["requiredBy"] = line.Trim();
                        break;
                    }
                }
            }

            // 对于Mixin错误，收集相关上下文
            if (issue.PatternId == "mixin-transformer-error")
            {
                var mixinDetails = new List<string>();
                for (int i = lineIndex; i < lines.Length && i < lineIndex + 20; i++)
                {
                    var line = lines[i];
                    if (line.Contains("Mixin apply failed") || 
                        line.Contains("target class") ||
                        line.Contains("NoClassDefFoundError"))
                    {
                        mixinDetails.Add(line.Trim());
                    }
                }
                
                if (mixinDetails.Count > 0)
                {
                    issue.CapturedGroups["mixinDetails"] = string.Join(" | ", mixinDetails.Take(5));
                }
            }

            // 对于Quilt Mod解析失败，提取有问题的Mod文件路径
            if (issue.PatternId == "quilt-mod-resolution" || issue.PatternId == "quilt-invalid-mod-json")
            {
                // 查找包含Mod路径的行
                for (int i = lineIndex; i < lines.Length && i < lineIndex + 30; i++)
                {
                    var line = lines[i];
                    var modPathMatch = System.Text.RegularExpressions.Regex.Match(line, @"Mod at [""']([^""']+\.jar)[""']");
                    if (modPathMatch.Success)
                    {
                        var fullPath = modPathMatch.Groups[1].Value;
                        var fileName = System.IO.Path.GetFileName(fullPath);
                        issue.CapturedGroups["modFile"] = fileName;
                        issue.CapturedGroups["modPath"] = fullPath;
                        break;
                    }
                }

                // 查找ParseException的具体信息
                for (int i = lineIndex; i < lines.Length && i < lineIndex + 30; i++)
                {
                    var line = lines[i];
                    if (line.Contains("ParseException"))
                    {
                        issue.CapturedGroups["parseError"] = line.Trim();
                        break;
                    }
                }
            }

            // 对于Fabric依赖缺失，提取Fix建议和详细信息
            if (issue.PatternId == "fabric-dependency-missing" || issue.PatternId == "missing-dependency")
            {
                // 查找Fix行获取精确版本（优先级最高！）
                for (int i = lineIndex - 10; i < lines.Length && i < lineIndex + 20; i++)
                {
                    if (i < 0) continue;
                    var line = lines[i];
                    
                    // 匹配 Fix: add [add:architectury 9.0.0 ([[9.0.0,∞)])]
                    var fixMatch = System.Text.RegularExpressions.Regex.Match(line, @"Fix: add \[add:(?<modB>\S+)\s+(?<version>[\d.]+)");
                    if (fixMatch.Success)
                    {
                        issue.CapturedGroups["modB"] = fixMatch.Groups["modB"].Value;
                        issue.CapturedGroups["version"] = fixMatch.Groups["version"].Value;
                    }
                }

                // 查找 Immediate reason 行获取modA（仅在尚未设置时）
                for (int i = lineIndex - 10; i < lines.Length && i < lineIndex + 20; i++)
                {
                    if (i < 0) continue;
                    var line = lines[i];

                    // 匹配 Immediate reason 行获取modA
                    // 格式: HARD_DEP_NO_CANDIDATE endepicintro 1.0.0 {depends architectury @ [>=9.0.0]}
                    var reasonMatch = System.Text.RegularExpressions.Regex.Match(line, @"HARD_DEP_NO_CANDIDATE\s+(?<modA>\S+)\s+\S+\s+\{depends\s+(?<modB2>\S+)");
                    if (reasonMatch.Success)
                    {
                        if (!issue.CapturedGroups.ContainsKey("modA"))
                            issue.CapturedGroups["modA"] = reasonMatch.Groups["modA"].Value;
                        // 如果还没有modB，从depends中提取
                        if (!issue.CapturedGroups.ContainsKey("modB"))
                        {
                            var modBFromDepends = reasonMatch.Groups["modB2"].Value;
                            if (!string.IsNullOrEmpty(modBFromDepends))
                                issue.CapturedGroups["modB"] = modBFromDepends;
                        }
                    }
                }

                // 匹配中文提示
                for (int i = lineIndex - 10; i < lines.Length && i < lineIndex + 20; i++)
                {
                    if (i < 0) continue;
                    var line = lines[i];
                    var chineseMatch = System.Text.RegularExpressions.Regex.Match(line, @"模组.*\((?<modA>[^)]+)\).*需要.*?(?<modB>\w+).*?(?<version>\d+\.\d+\.\d+)");
                    if (chineseMatch.Success)
                    {
                        if (!issue.CapturedGroups.ContainsKey("modA"))
                            issue.CapturedGroups["modA"] = chineseMatch.Groups["modA"].Value;
                        if (!issue.CapturedGroups.ContainsKey("modB"))
                            issue.CapturedGroups["modB"] = chineseMatch.Groups["modB"].Value;
                        if (!issue.CapturedGroups.ContainsKey("version"))
                            issue.CapturedGroups["version"] = chineseMatch.Groups["version"].Value;
                    }
                }
            }

            // 对于类未找到错误，尝试提取缺失的类名
            if (issue.PatternId == "class-not-found" && !issue.CapturedGroups.ContainsKey("class"))
            {
                var match = Regex.Match(issue.MatchedText, @"(?:ClassNotFoundException|NoClassDefFoundError):\s*(\S+)");
                if (match.Success)
                {
                    issue.CapturedGroups["class"] = match.Groups[1].Value;
                }
            }

            // 对于方法未找到错误，提取类名和方法名
            if (issue.PatternId == "no-such-method")
            {
                var match = Regex.Match(issue.MatchedText, @"NoSuchMethodError:\s*(\S+)\.(\S+)");
                if (match.Success)
                {
                    issue.CapturedGroups["class"] = match.Groups[1].Value;
                    issue.CapturedGroups["method"] = match.Groups[2].Value;
                }
            }
        }

        /// <summary>
        /// 从匹配结果创建DetectedIssue（不包含解决方案，稍后填充）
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
                CapturedGroups = new Dictionary<string, string>(match.CapturedGroups),
                Solutions = new List<SuggestedSolution>()
            };

            // 注意：解决方案将在 EnrichIssueContext 之后填充，以确保使用正确的变量值
            return issue;
        }

        /// <summary>
        /// 填充解决方案（在 EnrichIssueContext 之后调用）
        /// </summary>
        private void FillSolutions(DetectedIssue issue, ErrorPattern pattern)
        {
            issue.Solutions.Clear();

            // 填充解决方案中的变量
            foreach (var solution in pattern.Solutions)
            {
                var description = solution.Description;
                
                // 替换捕获组变量
                foreach (var group in issue.CapturedGroups)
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
        }

        /// <summary>
        /// 提取Mod冲突摘要信息
        /// </summary>
        public static string ExtractConflictSummary(List<DetectedIssue> issues)
        {
            if (issues.Count == 0) return "未检测到Mod冲突";

            var summary = new List<string>();
            
            var criticalIssues = issues.Where(i => i.Severity == IssueSeverity.Critical).ToList();
            var errorIssues = issues.Where(i => i.Severity == IssueSeverity.Error).ToList();
            var warningIssues = issues.Where(i => i.Severity == IssueSeverity.Warning).ToList();

            if (criticalIssues.Any())
                summary.Add($"严重问题: {criticalIssues.Count}个");
            if (errorIssues.Any())
                summary.Add($"错误: {errorIssues.Count}个");
            if (warningIssues.Any())
                summary.Add($"警告: {warningIssues.Count}个");

            // 添加具体问题类型
            var issueTypes = issues
                .GroupBy(i => i.Name)
                .Select(g => $"{g.Key}({g.Count()})")
                .Take(5);

            summary.Add("问题类型: " + string.Join(", ", issueTypes));

            return string.Join("; ", summary);
        }
    }
}
