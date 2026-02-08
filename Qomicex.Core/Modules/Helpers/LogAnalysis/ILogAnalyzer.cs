using System.Threading.Tasks;
using Qomicex.Core.Modules.Helpers.LogAnalysis.Models;

namespace Qomicex.Core.Modules.Helpers.LogAnalysis
{
    /// <summary>
    /// 日志分析器接口
    /// </summary>
    public interface ILogAnalyzer
    {
        /// <summary>
        /// 分析崩溃报告文件
        /// </summary>
        /// <param name="filePath">崩溃报告文件路径</param>
        /// <returns>分析结果</returns>
        Task<LogAnalysisResult> AnalyzeAsync(string filePath);
        
        /// <summary>
        /// 分析日志内容字符串
        /// </summary>
        /// <param name="content">日志内容</param>
        /// <param name="fileName">原始文件名（用于上下文）</param>
        /// <returns>分析结果</returns>
        Task<LogAnalysisResult> AnalyzeContentAsync(string content, string fileName = "");
    }
}
