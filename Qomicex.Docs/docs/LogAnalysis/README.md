# 日志分析模块 (LogAnalysis)

> 智能分析 Minecraft 崩溃日志和错误报告，自动识别问题并提供解决方案。

---

## 概述

日志分析模块是 Qomicex.Core 的智能诊断系统，能够自动分析 Minecraft 的崩溃报告和游戏日志，识别各种问题（如 Mod 冲突、内存不足、Java 异常等），并提供针对性的解决方案建议。

```
LogAnalysis
├── ILogAnalyzer              # 日志分析器接口
├── MinecraftLogAnalyzer    # 主分析器类
├── Analyzers               # 专项分析器
│   ├── CrashReportAnalyzer # 崩溃报告分析器
│   ├── JavaExceptionAnalyzer # Java 异常分析器
│   ├── ModConflictAnalyzer   # Mod 冲突分析器
│   └── MemoryIssueAnalyzer   # 内存问题分析器
├── Models                  # 数据模型
│   ├── LogAnalysisResult   # 分析结果
│   ├── DetectedIssue       # 检测到的问题
│   ├── ModInfo             # Mod 信息
│   └── ...                 # 其他模型
└── Patterns                # 模式数据库
    ├── LogPatternDatabase  # 日志模式数据库
    └── ErrorPattern        # 错误模式
```

---

## 命名空间

```csharp
using Qomicex.Core.Modules.Helpers.LogAnalysis;
using Qomicex.Core.Modules.Helpers.LogAnalysis.Models;
```

---

## ILogAnalyzer 接口

日志分析器的统一接口。

### 方法

#### AnalyzeAsync

分析崩溃报告文件。

```csharp
Task<LogAnalysisResult> AnalyzeAsync(string filePath)
```

**参数：**
| 参数名 | 类型 | 说明 |
|--------|------|------|
| `filePath` | `string` | 崩溃报告文件路径 |

**返回值：** `LogAnalysisResult` - 分析结果

---

#### AnalyzeContentAsync

分析日志内容字符串。

```csharp
Task<LogAnalysisResult> AnalyzeContentAsync(string content, string fileName = "")
```

**参数：**
| 参数名 | 类型 | 说明 |
|--------|------|------|
| `content` | `string` | 日志内容 |
| `fileName` | `string` | 原始文件名（可选） |

**返回值：** `LogAnalysisResult` - 分析结果

---

## MinecraftLogAnalyzer 类

Minecraft 日志分析器主类，实现 `ILogAnalyzer` 接口。

### 构造函数

```csharp
public MinecraftLogAnalyzer(string externalConfigPath = "")
```

**参数：**
| 参数名 | 类型 | 默认值 | 说明 |
|--------|------|--------|------|
| `externalConfigPath` | `string` | `string.Empty` | 外部配置文件路径（可选） |

---

### 方法

#### AnalyzeAsync

分析崩溃报告文件。

```csharp
public async Task<LogAnalysisResult> AnalyzeAsync(string filePath)
```

**示例：**
```csharp
var analyzer = new MinecraftLogAnalyzer();
var result = await analyzer.AnalyzeAsync(@"C:\Minecraft\.minecraft\crash-reports\crash-2024-01-01.txt");

Console.WriteLine($"分析成功: {result.IsSuccess}");
Console.WriteLine($"Minecraft 版本: {result.MinecraftVersion}");
Console.WriteLine($"检测到 {result.Issues.Count} 个问题");

foreach (var issue in result.Issues)
{
    Console.WriteLine($"  [{issue.Severity}] {issue.Name}: {issue.Description}");
}
```

---

#### AnalyzeContentAsync

分析日志内容字符串。

```csharp
public Task<LogAnalysisResult> AnalyzeContentAsync(string content, string fileName = "")
```

**示例：**
```csharp
var analyzer = new MinecraftLogAnalyzer();
string logContent = @"
---- Minecraft Crash Report ----
// You're mean.

Time: 2024-01-01 12:00:00
Description: Exception in server tick loop

java.lang.OutOfMemoryError: Java heap space
    at java.base/java.util.Arrays.copyOf(Arrays.java:3537)
    ...
";

var result = await analyzer.AnalyzeContentAsync(logContent, "crash-report.txt");

// 检查是否检测到内存问题
var memoryIssues = result.Issues.Where(i => i.Category == IssueCategory.Memory).ToList();
if (memoryIssues.Any())
{
    Console.WriteLine("检测到内存问题！");
    Console.WriteLine($"建议: {memoryIssues.First().Solutions.First().Description}");
}
```

---

#### GenerateSummary

生成分析报告摘要。

```csharp
public static string GenerateSummary(LogAnalysisResult result)
```

**参数：**
| 参数名 | 类型 | 说明 |
|--------|------|------|
| `result` | `LogAnalysisResult` | 分析结果 |

**返回值：** `string` - 摘要文本

**示例：**
```csharp
var analyzer = new MinecraftLogAnalyzer();
var result = await analyzer.AnalyzeAsync(@"path\to\crash-report.txt");

string summary = MinecraftLogAnalyzer.GenerateSummary(result);
Console.WriteLine(summary);

// 输出示例：
// Minecraft版本: 1.20.1
// Mod加载器: Forge
// 加载Mod数: 47
// 检测到问题: 3个
//   - 严重问题: 1个
//   - 错误: 1个
//   - 警告: 1个
//   - 问题类型: 内存(1), Mod冲突(1), Java相关(1)
```

---

#### GetPrimarySolution

获取首要解决方案（优先级最高的第一个解决方案）。

```csharp
public static SuggestedSolution? GetPrimarySolution(LogAnalysisResult result)
```

**参数：**
| 参数名 | 类型 | 说明 |
|--------|------|------|
| `result` | `LogAnalysisResult` | 分析结果 |

**返回值：** `SuggestedSolution?` - 首要解决方案，如果没有则为 null

---

#### GetAllSolutions

获取所有建议的解决方案（按优先级排序）。

```csharp
public static List<SuggestedSolution> GetAllSolutions(LogAnalysisResult result)
```

---

#### GetIssuesByCategory

获取指定类别的所有问题。

```csharp
public static List<DetectedIssue> GetIssuesByCategory(
    LogAnalysisResult result,
    IssueCategory category
)
```

---

#### GetIssuesBySeverity

获取指定严重级别的所有问题。

```csharp
public static List<DetectedIssue> GetIssuesBySeverity(
    LogAnalysisResult result,
    IssueSeverity severity
)
```

---

## 完整使用示例

```csharp
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Qomicex.Core.Modules.Helpers.LogAnalysis;
using Qomicex.Core.Modules.Helpers.LogAnalysis.Models;

class Program
{
    static async Task Main(string[] args)
    {
        // 创建分析器实例
        var analyzer = new MinecraftLogAnalyzer();

        // 获取崩溃报告目录
        string gameDir = @"C:\Minecraft\.minecraft";
        var crashFiles = MinecraftLogAnalyzer.GetCrashReportFiles(gameDir);

        if (crashFiles.Count == 0)
        {
            Console.WriteLine("没有找到崩溃报告文件");
            return;
        }

        Console.WriteLine($"找到 {crashFiles.Count} 个崩溃报告文件\n");

        // 分析最新的崩溃报告
        string latestCrashFile = crashFiles.First();
        Console.WriteLine($"正在分析: {Path.GetFileName(latestCrashFile)}\n");

        var result = await analyzer.AnalyzeAsync(latestCrashFile);

        if (!result.IsSuccess)
        {
            Console.WriteLine($"分析失败: {result.ErrorMessage}");
            return;
        }

        // 显示分析结果摘要
        Console.WriteLine("=== 分析结果 ===\n");
        Console.WriteLine(MinecraftLogAnalyzer.GenerateSummary(result));

        // 显示详细信息
        Console.WriteLine("\n=== 详细信息 ===");
        Console.WriteLine($"Minecraft 版本: {result.MinecraftVersion}");
        Console.WriteLine($"Mod 加载器: {result.ModLoader}");
        Console.WriteLine($"加载的 Mod 数: {result.LoadedMods.Count}");
        Console.WriteLine($"崩溃时间: {result.CrashTime}");

        // 显示检测到的问题
        if (result.Issues.Count > 0)
        {
            Console.WriteLine("\n=== 检测到的问题 ===");

            foreach (var issue in result.Issues)
            {
                string severityEmoji = issue.Severity switch
                {
                    IssueSeverity.Critical => "🔴",
                    IssueSeverity.Error => "🟠",
                    IssueSeverity.Warning => "🟡",
                    _ => "🔵"
                };

                Console.WriteLine($"\n{severityEmoji} [{issue.Severity}] {issue.Name}");
                Console.WriteLine($"   类别: {issue.Category}");
                Console.WriteLine($"   描述: {issue.Description}");
                Console.WriteLine($"   位置: 第 {issue.LineNumber} 行");

                if (issue.Solutions.Count > 0)
                {
                    Console.WriteLine($"   解决方案:");
                    foreach (var solution in issue.Solutions.OrderBy(s => s.Priority))
                    {
                        Console.WriteLine($"      {solution.Priority}. {solution.Description}");
                    }
                }
            }
        }

        // 显示首要解决方案
        var primarySolution = MinecraftLogAnalyzer.GetPrimarySolution(result);
        if (primarySolution != null)
        {
            Console.WriteLine("\n=== 推荐解决方案 ===");
            Console.WriteLine($"优先级: {primarySolution.Priority}");
            Console.WriteLine($"操作类型: {primarySolution.ActionType}");
            Console.WriteLine($"描述: {primarySolution.Description}");

            if (primarySolution.Parameters.Count > 0)
            {
                Console.WriteLine("参数:");
                foreach (var param in primarySolution.Parameters)
                {
                    Console.WriteLine($"  {param.Key}: {param.Value}");
                }
            }
        }

        // 获取所有解决方案
        var allSolutions = MinecraftLogAnalyzer.GetAllSolutions(result);
        if (allSolutions.Count > 0)
        {
            Console.WriteLine($"\n共找到 {allSolutions.Count} 个解决方案");
        }

        Console.WriteLine("\n=== 分析完成 ===");
    }
}
```

---

## 总结

LogAnalysis 模块提供了强大的 Minecraft 崩溃日志分析功能：

1. **MinecraftLogAnalyzer** - 主分析器类，整合所有专项分析器
2. **专项分析器** - 针对不同类型的崩溃原因提供专门的分析
3. **模式数据库** - 维护常见崩溃模式的识别和解决方案
4. **丰富的模型类** - 提供结构化的分析结果和解决方案

通过这些组件，开发者可以轻松实现 Minecraft 崩溃的自动诊断和问题修复建议。

---

## 下一步

- [启动器详解](../Launcher/README.md) - 了解游戏启动管理
- [资源管理详解](../Resources/README.md) - 学习资源管理
- [安装器详解](../Installers/README.md) - 掌握 Mod 加载器安装