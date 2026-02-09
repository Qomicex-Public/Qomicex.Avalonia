# 模组加载器管理

## 功能概述
ModLoaderResourceHelper 提供了各种 Minecraft 模组加载器的信息获取和管理功能，支持 Forge、Fabric、Quilt、LiteLoader 等。

## 使用示例

```csharp
using Qomicex.Core.Modules.Helpers.Resources;

// 创建模组加载器资源助手实例
var modLoaderHelper = new ModLoaderResourceHelper();

// 获取 Fabric 版本列表
var fabricVersions = await modLoaderHelper.GetFabricVersionsAsync();
Console.WriteLine("可用的 Fabric 版本:");
foreach (var version in fabricVersions)
{
    Console.WriteLine($"  - {version}");
}

// 获取 Forge 版本列表
var forgeVersions = await modLoaderHelper.GetForgeVersionsAsync("1.20.1");
Console.WriteLine("可用的 Forge 版本 (1.20.1):");
foreach (var version in forgeVersions)
{
    Console.WriteLine($"  - {version}");
}

// 获取 Quilt 版本列表
var quiltVersions = await modLoaderHelper.GetQuiltVersionsAsync();
Console.WriteLine("可用的 Quilt 版本:");
foreach (var version in quiltVersions)
{
    Console.WriteLine($"  - {version}");
}

// 获取 LiteLoader 版本列表
var liteLoaderVersions = await modLoaderHelper.GetLiteLoaderVersionsAsync("1.20.1");
Console.WriteLine("可用的 LiteLoader 版本 (1.20.1):");
foreach (var version in liteLoaderVersions)
{
    Console.WriteLine($"  - {version}");
}

// 获取 OptiFine 版本列表
var optifineVersions = await modLoaderHelper.GetOptiFineVersionsAsync("1.20.1");
Console.WriteLine("可用的 OptiFine 版本 (1.20.1):");
foreach (var version in optifineVersions)
{
    Console.WriteLine($"  - {version}");
}
```
