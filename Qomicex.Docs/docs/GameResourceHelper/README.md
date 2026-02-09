# 游戏资源管理

## 功能概述
GameResourceHelper 提供了 Minecraft 游戏版本列表获取、版本信息解析等功能，支持官方源和 BMCLAPI 源。

## 使用示例

```csharp
using Qomicex.Core.Modules.Helpers.Resources;

// 创建游戏资源助手实例
var gameHelper = new GameResourceHelper();

// 获取 Minecraft 版本列表（官方源）
List<GameResourceHelper.VersionInfo> officialVersions = await gameHelper.GetMinecraftListAsync(1);
foreach (var version in officialVersions)
{
    Console.WriteLine($"版本 ID: {version.Id}");
    Console.WriteLine($"类型: {version.Type}");
    Console.WriteLine($"发布时间: {version.ReleaseTime}");
    Console.WriteLine($"信息 URL: {version.Url}");
    Console.WriteLine();
}

// 获取 Minecraft 版本列表（BMCLAPI 源）
List<GameResourceHelper.VersionInfo> bmclapiVersions = await gameHelper.GetMinecraftListAsync(0);

// 获取版本详细信息
dynamic versionManifest = await gameHelper.GetMinecraftVersionManifest(1);
string latestRelease = versionManifest?.latest?.release;
string latestSnapshot = versionManifest?.latest?.snapshot;
Console.WriteLine($"最新正式版: {latestRelease}");
Console.WriteLine($"最新快照版: {latestSnapshot}");
```
