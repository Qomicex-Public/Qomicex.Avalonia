# 日志分析

## 功能概述
LogAnalysis 模块提供了 Minecraft 游戏日志和崩溃报告的分析功能，帮助开发者快速定位和诊断问题。

## 使用示例

```csharp
using Qomicex.Core.Modules.Helpers.LogAnalysis;
using Qomicex.Core.Modules.Helpers.LogAnalysis.Models;

// 创建日志分析器实例
var analyzer = new MinecraftLogAnalyzer();

// 分析崩溃报告
string crashReportPath = @"C:\Game\.minecraft\crash-reports\crash-2026-02-08.txt";
LogAnalysisResult result = await analyzer.AnalyzeAsync(crashReportPath);

if (result.IsSuccess && result.IsGameCrashed)
{
    Console.WriteLine($"Minecraft 版本: {result.MinecraftVersion}");
    Console.WriteLine($"Mod 加载器: {result.ModLoader}");
    Console.WriteLine($"检测到问题: {result.Issues.Count} 个");

    foreach (var issue in result.Issues)
    {
        Console.WriteLine($"[{issue.Severity}] {issue.Name}");
        Console.WriteLine($"  位置: 第{issue.LineNumber}行");
        Console.WriteLine($"  匹配: {issue.MatchedText}");

        foreach (var solution in issue.Solutions.OrderBy(s => s.Priority))
        {
            Console.WriteLine($"  → {solution.Description}");
        }
    }
}
else
{
    Console.WriteLine("分析失败或未检测到游戏崩溃");
    if (!string.IsNullOrEmpty(result.ErrorMessage))
    {
        Console.WriteLine($"错误信息: {result.ErrorMessage}");
    }
}
```
