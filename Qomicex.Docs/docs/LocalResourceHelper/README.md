# 本地资源管理

## 功能概述
LocalResourceHelper 负责 Minecraft 本地资源的管理，包括库文件检查、资源下载、版本合并等。

## 使用示例

```csharp
using Qomicex.Core.Modules.Helpers.Resources;

// 检查版本文件的合规性
string versionJsonPath = @"C:\Game\.minecraft\versions\1.20.1\1.20.1.json";
string versionJson = File.ReadAllText(versionJsonPath);
bool isCompliant = LocalResourceHelper.CheckCompliance(versionJson);
Console.WriteLine($"版本文件合规性: {isCompliant}");

// 获取缺失的库文件
string gameDir = @"C:\Game\.minecraft";
List<string> missingLibraries = await LocalResourceHelper.GetMissingLibraries(gameDir, "1.20.1");
Console.WriteLine($"缺失的库文件数量: {missingLibraries.Count}");
foreach (var lib in missingLibraries)
{
    Console.WriteLine(lib);
}

// 下载缺失的资源
bool downloadSuccess = await LocalResourceHelper.DownloadMissingResources(gameDir, "1.20.1");
Console.WriteLine($"资源下载状态: {downloadSuccess}");

// 验证游戏资源完整性
bool resourcesComplete = LocalResourceHelper.VerifyGameResources(gameDir, "1.20.1");
Console.WriteLine($"游戏资源完整性: {resourcesComplete}");
```
