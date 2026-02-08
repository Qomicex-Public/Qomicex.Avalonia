using System.Collections.Generic;

namespace Qomicex.Core.Modules.Helpers.LogAnalysis.Models
{
    /// <summary>
    /// 检测到的问题
    /// </summary>
    public class DetectedIssue
    {
        /// <summary>错误模式ID</summary>
        public string PatternId { get; set; } = string.Empty;
        
        /// <summary>问题名称（本地化）</summary>
        public string Name { get; set; } = string.Empty;
        
        /// <summary>问题分类</summary>
        public IssueCategory Category { get; set; }
        
        /// <summary>严重级别</summary>
        public IssueSeverity Severity { get; set; }
        
        /// <summary>匹配的原始文本</summary>
        public string MatchedText { get; set; } = string.Empty;
        
        /// <summary>在日志中的行号</summary>
        public int LineNumber { get; set; }
        
        /// <summary>正则捕获组</summary>
        public Dictionary<string, string> CapturedGroups { get; set; } = new();
        
        /// <summary>建议的解决方案</summary>
        public List<SuggestedSolution> Solutions { get; set; } = new();
    }
}
