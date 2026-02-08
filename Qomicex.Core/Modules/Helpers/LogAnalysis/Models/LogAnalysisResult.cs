using System;
using System.Collections.Generic;

namespace Qomicex.Core.Modules.Helpers.LogAnalysis.Models
{
    /// <summary>
    /// 日志分析结果
    /// </summary>
    public class LogAnalysisResult
    {
        /// <summary>分析的文件路径</summary>
        public string FilePath { get; set; } = string.Empty;
        
        /// <summary>分析执行时间</summary>
        public DateTime AnalysisTime { get; set; }
        
        /// <summary>崩溃发生时间（从文件名或日志内容提取）</summary>
        public DateTime CrashTime { get; set; }
        
        /// <summary>Minecraft版本</summary>
        public string MinecraftVersion { get; set; } = string.Empty;
        
        /// <summary>Mod加载器类型（Forge/Fabric/Quilt等）</summary>
        public string ModLoader { get; set; } = string.Empty;
        
        /// <summary>检测到的问题列表</summary>
        public List<DetectedIssue> Issues { get; set; } = new();
        
        /// <summary>加载的Mod列表</summary>
        public List<ModInfo> LoadedMods { get; set; } = new();
        
        /// <summary>异常堆栈追踪</summary>
        public List<string> StackTrace { get; set; } = new();
        
        /// <summary>原始日志摘录（前100行关键内容）</summary>
        public string RawLogExcerpt { get; set; } = string.Empty;
        
        /// <summary>是否检测到游戏崩溃</summary>
        public bool IsGameCrashed { get; set; }
        
        /// <summary>分析是否成功完成</summary>
        public bool IsSuccess { get; set; }
        
        /// <summary>分析过程中的错误信息</summary>
        public string ErrorMessage { get; set; } = string.Empty;
    }
    
    /// <summary>
    /// Mod信息
    /// </summary>
    public class ModInfo
    {
        /// <summary>Mod ID</summary>
        public string Id { get; set; } = string.Empty;
        
        /// <summary>Mod名称</summary>
        public string Name { get; set; } = string.Empty;
        
        /// <summary>Mod版本</summary>
        public string Version { get; set; } = string.Empty;
        
        /// <summary>文件名</summary>
        public string FileName { get; set; } = string.Empty;
    }
}
