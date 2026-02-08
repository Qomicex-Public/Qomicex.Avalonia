using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Qomicex.Core.Modules.Helpers.LogAnalysis.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;

namespace Qomicex.Core.Modules.Helpers.LogAnalysis.Patterns
{
    /// <summary>
    /// 日志错误模式数据库
    /// </summary>
    public class LogPatternDatabase
    {
        private List<ErrorPattern> _patterns = new();
        private readonly string _externalConfigPath;

        /// <summary>
        /// 初始化模式数据库
        /// </summary>
        /// <param name="externalConfigPath">外部配置文件路径（可选，用于用户自定义模式）</param>
        public LogPatternDatabase(string externalConfigPath = "")
        {
            _externalConfigPath = externalConfigPath;
        }

        /// <summary>
        /// 加载所有错误模式
        /// </summary>
        public void LoadPatterns()
        {
            _patterns.Clear();
            
            // 1. 加载嵌入的默认配置
            LoadEmbeddedPatterns();
            
            // 2. 加载外部用户自定义配置（如果存在）
            if (!string.IsNullOrEmpty(_externalConfigPath) && File.Exists(_externalConfigPath))
            {
                LoadExternalPatterns(_externalConfigPath);
            }
            
            // 3. 加载用户目录下的自定义模式
            string userPatternsDir = GetUserPatternsDirectory();
            if (Directory.Exists(userPatternsDir))
            {
                foreach (var file in Directory.GetFiles(userPatternsDir, "*.json"))
                {
                    try
                    {
                        LoadExternalPatterns(file);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"加载用户自定义模式失败 {file}: {ex.Message}");
                    }
                }
            }
        }

        /// <summary>
        /// 从嵌入资源加载默认模式
        /// </summary>
        private void LoadEmbeddedPatterns()
        {
            try
            {
                var assembly = Assembly.GetExecutingAssembly();
                var resourceName = "Qomicex.Core.Resources.LogAnalysis.error-patterns.json";
                
                using var stream = assembly.GetManifestResourceStream(resourceName);
                if (stream == null)
                {
                    System.Diagnostics.Debug.WriteLine($"找不到嵌入资源: {resourceName}");
                    return;
                }

                using var reader = new StreamReader(stream);
                var jsonContent = reader.ReadToEnd();
                ParsePatterns(jsonContent);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"加载嵌入模式失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 从外部文件加载模式
        /// </summary>
        private void LoadExternalPatterns(string filePath)
        {
            try
            {
                var jsonContent = File.ReadAllText(filePath);
                ParsePatterns(jsonContent, true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"加载外部模式失败 {filePath}: {ex.Message}");
            }
        }

        /// <summary>
        /// 解析模式JSON
        /// </summary>
        private void ParsePatterns(string jsonContent, bool isUserPattern = false)
        {
            var config = JObject.Parse(jsonContent);
            var patterns = config["patterns"] as JArray;
            
            if (patterns == null) return;

            foreach (var pattern in patterns)
            {
                try
                {
                    var errorPattern = new ErrorPattern
                    {
                        Id = pattern["id"]?.ToString() ?? Guid.NewGuid().ToString(),
                        Category = ParseCategory(pattern["category"]?.ToString()),
                        Severity = ParseSeverity(pattern["severity"]?.ToString()),
                        RegexPatterns = pattern["regexPatterns"]?.Select(r => r.ToString()).ToList() ?? new List<string>(),
                        Solutions = pattern["solutions"]?.Select(s => new PatternSolution
                        {
                            Priority = s["priority"]?.Value<int>() ?? 1,
                            Description = s["description"]?.ToString() ?? "",
                            ActionType = s["actionType"]?.ToString() ?? "Unknown",
                            Parameters = s["parameters"]?.ToObject<Dictionary<string, object>>() ?? new Dictionary<string, object>()
                        }).ToList() ?? new List<PatternSolution>(),
                        IsUserPattern = isUserPattern
                    };

                    // 解析国际化名称
                    if (pattern["i18n"] is JObject i18n)
                    {
                        errorPattern.I18nNames = new Dictionary<string, I18nInfo>();
                        foreach (var lang in i18n)
                        {
                            errorPattern.I18nNames[lang.Key] = new I18nInfo
                            {
                                Name = lang.Value["name"]?.ToString() ?? "",
                                Description = lang.Value["description"]?.ToString() ?? ""
                            };
                        }
                    }

                    // 预编译正则表达式
                    errorPattern.CompiledRegexes = errorPattern.RegexPatterns
                        .Select(r => new Regex(r, RegexOptions.Compiled | RegexOptions.IgnoreCase))
                        .ToList();

                    _patterns.Add(errorPattern);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"解析模式失败: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// 获取用户自定义模式目录
        /// </summary>
        private string GetUserPatternsDirectory()
        {
            // 在应用程序目录下创建 patterns 文件夹
            var appDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? ".";
            return Path.Combine(appDir, "LogAnalysisPatterns");
        }

        /// <summary>
        /// 匹配文本中的所有错误模式
        /// </summary>
        public List<PatternMatchResult> MatchPatterns(string text, int lineNumber = 0)
        {
            var results = new List<PatternMatchResult>();
            
            foreach (var pattern in _patterns)
            {
                foreach (var regex in pattern.CompiledRegexes)
                {
                    var match = regex.Match(text);
                    if (match.Success)
                    {
                        var capturedGroups = new Dictionary<string, string>();
                        foreach (Group group in match.Groups)
                        {
                            if (!string.IsNullOrEmpty(group.Name) && group.Name != "0")
                            {
                                capturedGroups[group.Name] = group.Value;
                            }
                        }

                        results.Add(new PatternMatchResult
                        {
                            Pattern = pattern,
                            MatchedText = match.Value,
                            LineNumber = lineNumber,
                            CapturedGroups = capturedGroups
                        });
                        break; // 一个模式只匹配一次
                    }
                }
            }

            return results;
        }

        /// <summary>
        /// 获取本地化名称
        /// </summary>
        public string GetLocalizedName(ErrorPattern pattern, string language = "zh")
        {
            if (pattern.I18nNames != null && pattern.I18nNames.TryGetValue(language, out var i18n))
            {
                return i18n.Name;
            }
            // 默认返回英文或模式ID
            if (pattern.I18nNames != null && pattern.I18nNames.TryGetValue("en", out var enI18n))
            {
                return enI18n.Name;
            }
            return pattern.Id;
        }

        /// <summary>
        /// 获取本地化描述
        /// </summary>
        public string GetLocalizedDescription(ErrorPattern pattern, string language = "zh")
        {
            if (pattern.I18nNames != null && pattern.I18nNames.TryGetValue(language, out var i18n))
            {
                return i18n.Description;
            }
            return "";
        }

        /// <summary>
        /// 解析分类字符串
        /// </summary>
        private IssueCategory ParseCategory(string? category)
        {
            return category?.ToLower() switch
            {
                "memory" => IssueCategory.Memory,
                "modconflict" => IssueCategory.ModConflict,
                "javarelated" => IssueCategory.JavaRelated,
                "resource" => IssueCategory.Resource,
                "performance" => IssueCategory.Performance,
                _ => IssueCategory.Unknown
            };
        }

        /// <summary>
        /// 解析严重级别字符串
        /// </summary>
        private IssueSeverity ParseSeverity(string? severity)
        {
            return severity?.ToLower() switch
            {
                "critical" => IssueSeverity.Critical,
                "error" => IssueSeverity.Error,
                "warning" => IssueSeverity.Warning,
                "info" => IssueSeverity.Info,
                _ => IssueSeverity.Error
            };
        }

        /// <summary>
        /// 获取所有模式
        /// </summary>
        public IReadOnlyList<ErrorPattern> GetAllPatterns() => _patterns.AsReadOnly();

        /// <summary>
        /// 根据ID查找模式
        /// </summary>
        public ErrorPattern? GetPatternById(string id)
        {
            return _patterns.FirstOrDefault(p => p.Id == id);
        }
    }

    /// <summary>
    /// 错误模式定义
    /// </summary>
    public class ErrorPattern
    {
        public string Id { get; set; } = string.Empty;
        public IssueCategory Category { get; set; }
        public IssueSeverity Severity { get; set; }
        public Dictionary<string, I18nInfo> I18nNames { get; set; } = new();
        public List<string> RegexPatterns { get; set; } = new();
        public List<Regex> CompiledRegexes { get; set; } = new();
        public List<PatternSolution> Solutions { get; set; } = new();
        public bool IsUserPattern { get; set; }
    }

    /// <summary>
    /// 国际化信息
    /// </summary>
    public class I18nInfo
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    /// <summary>
    /// 模式解决方案
    /// </summary>
    public class PatternSolution
    {
        public int Priority { get; set; }
        public string Description { get; set; } = string.Empty;
        public string ActionType { get; set; } = string.Empty;
        public Dictionary<string, object> Parameters { get; set; } = new();
    }

    /// <summary>
    /// 模式匹配结果
    /// </summary>
    public class PatternMatchResult
    {
        public ErrorPattern Pattern { get; set; } = null!;
        public string MatchedText { get; set; } = string.Empty;
        public int LineNumber { get; set; }
        public Dictionary<string, string> CapturedGroups { get; set; } = new();
    }
}
