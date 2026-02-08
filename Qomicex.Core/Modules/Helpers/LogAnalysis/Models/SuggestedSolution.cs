using System.Collections.Generic;

namespace Qomicex.Core.Modules.Helpers.LogAnalysis.Models
{
    /// <summary>
    /// 建议的解决方案
    /// </summary>
    public class SuggestedSolution
    {
        /// <summary>优先级（数字越小优先级越高）</summary>
        public int Priority { get; set; }
        
        /// <summary>解决方案描述（已填充变量）</summary>
        public string Description { get; set; } = string.Empty;
        
        /// <summary>操作类型标识</summary>
        public string ActionType { get; set; } = string.Empty;
        
        /// <summary>操作参数</summary>
        public Dictionary<string, object> Parameters { get; set; } = new();
    }
}
