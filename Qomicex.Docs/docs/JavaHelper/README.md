# Java 管理

## 功能概述
JavaHelper 提供了 Java 运行时检测、搜索和验证功能，支持快速搜索、深度搜索和自定义搜索。

## 使用示例

```csharp
using Qomicex.Core.Modules.Helpers;

// 快速搜索 Java 运行时
List<JavaHelper.JavaInfoExtended> quickResults = JavaHelper.SearchForJavaAsync(JavaHelper.QuickOptions).Result;
foreach (var javaInfo in quickResults)
{
    Console.WriteLine($"Java 版本: {javaInfo.Version}");
    Console.WriteLine($"路径: {javaInfo.Path}");
    Console.WriteLine($"状态: {javaInfo.State}");
}

// 自定义搜索选项
var customOptions = new JavaHelper.JavaSearchOptions
{
    Mode = JavaHelper.JavaSearchMode.Deep,
    GameDir = @"C:\Game\.minecraft",
    IncludeJRE = true,
    IncludeJDK = false,
    MaxDepth = 3,
    MaxResults = 20,
    ScanHiddenFolders = false,
    IncludeNetworkDrives = false,
    CustomRootPath = @"C:\Program Files\Java"
};

List<JavaHelper.JavaInfoExtended> customResults = JavaHelper.SearchForJavaAsync(customOptions).Result;

// 验证 Java 路径
var validationResult = JavaHelper.ValidateJavaPath(@"C:\Program Files\Java\jre1.8.0_311");
Console.WriteLine($"Java 验证状态: {validationResult.State}");
if (!validationResult.IsValid)
{
    Console.WriteLine($"错误信息: {validationResult.StateMessage}");
}

// 获取推荐的 Java 版本
var recommendedJava = JavaHelper.GetRecommendedJavaVersion("1.20.1");
Console.WriteLine($"推荐 Java 版本: {recommendedJava}");
```
