# CurseForge 资源管理

## 功能概述
CurseForge 模块提供了对 CurseForge 资源平台的完整访问支持，包括资源搜索、获取详情、下载等功能。

## 支持的资源类型

### Mods
Mods 是最常见的资源类型，增强或修改 Minecraft 的功能。
```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;

var curseForgeMods = new Mods("your-api-key");
```

### Modpacks
Modpacks 是预配置的模组组合，提供完整的游戏体验。
```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;

var curseForgeModpacks = new Modpacks("your-api-key");
```

### ResourcePacks
ResourcePacks 改变游戏的视觉效果，包括材质、纹理等。
```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;

var curseForgeResourcePacks = new ResourcePacks("your-api-key");
```

### DataPacks
DataPacks 改变游戏规则和行为，包括合成配方、进度系统等。
```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;

var curseForgeDataPacks = new DataPacks("your-api-key");
```

### Shaders
Shaders 增强游戏的图形效果，包括光照、阴影等。
```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;

var curseForgeShaders = new Shaders("your-api-key");
```

### Worlds
Worlds 提供自定义游戏世界，包括生存地图、冒险地图等。
```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;

var curseForgeWorlds = new Worlds("your-api-key");
```

## 资源搜索

### 基础搜索

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;

var curseForgeMods = new Mods("your-api-key");
var searchResults = await curseForgeMods.SearchAsync("sodium");

foreach (var result in searchResults)
{
    Console.WriteLine($"Mod 名称: {result.Name}");
    Console.WriteLine($"作者: {string.Join(", ", result.Authors.Select(a => a.Name))}");
    Console.WriteLine($"下载次数: {result.DownloadCount}");
    Console.WriteLine($"简介: {result.Summary}");
    Console.WriteLine();
}
```

### 高级搜索

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;

var curseForgeMods = new Mods("your-api-key");
var searchResults = await curseForgeMods.SearchAsync(
    "sodium",
    gameVersion: "1.20.1",
    modLoaderType: ModLoaderType.Fabric,
    sortField: SortField.Popularity,
    page: 0,
    pageSize: 20
);
```

## 资源详情获取

### 获取资源详细信息

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;

var curseForgeMods = new Mods("your-api-key");
var modDetails = await curseForgeMods.GetModDetailsAsync("sodium");

Console.WriteLine($"Mod 名称: {modDetails.Name}");
Console.WriteLine($"作者: {string.Join(", ", modDetails.Authors.Select(a => a.Name))}");
Console.WriteLine($"描述: {modDetails.Description}");
Console.WriteLine($"下载次数: {modDetails.DownloadCount}");
Console.WriteLine($"最新版本: {modDetails.LatestVersion}");

// 获取所有版本
var versions = await curseForgeMods.GetModVersionsAsync("sodium");
Console.WriteLine($"可用版本数量: {versions.Count}");
foreach (var version in versions.Take(5))
{
    Console.WriteLine($"  - 版本: {version.Version} ({version.GameVersion})");
    Console.WriteLine($"    文件大小: {version.FileSize} KB");
    Console.WriteLine($"    下载链接: {version.DownloadUrl}");
}
```

## 资源下载

### 下载最新版本

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;

var curseForgeMods = new Mods("your-api-key");
string modId = "sodium";

// 获取最新版本信息
var modDetails = await curseForgeMods.GetModDetailsAsync(modId);
var latestVersion = modDetails.LatestVersion;

// 下载资源
string savePath = @"C:\Downloads\Sodium-" + latestVersion + ".jar";
bool downloadSuccess = await curseForgeMods.DownloadModAsync(modId, latestVersion, savePath);

if (downloadSuccess)
{
    Console.WriteLine($"Mod 下载成功: {savePath}");
}
else
{
    Console.WriteLine("Mod 下载失败");
}
```

### 下载特定版本

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;

var curseForgeMods = new Mods("your-api-key");
string modId = "sodium";
string version = "0.4.14";

string savePath = @"C:\Downloads\Sodium-" + version + ".jar";
bool downloadSuccess = await curseForgeMods.DownloadModAsync(modId, version, savePath);

if (downloadSuccess)
{
    Console.WriteLine($"Mod 下载成功: {savePath}");
}
else
{
    Console.WriteLine("Mod 下载失败");
}
```

## 依赖处理

### 解析和下载依赖

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;

var curseForgeMods = new Mods("your-api-key");
string modId = "sodium";

// 获取 Mod 详情
var modDetails = await curseForgeMods.GetModDetailsAsync(modId);

// 获取依赖列表
var dependencies = await curseForgeMods.GetModDependenciesAsync(modId);

Console.WriteLine($"{modId} 的依赖项:");
foreach (var dependency in dependencies)
{
    Console.WriteLine($"  - {dependency.Name} (版本: {dependency.Version})");

    // 下载依赖项
    string savePath = $@"C:\Downloads\{dependency.Name}-{dependency.Version}.jar";
    bool downloadSuccess = await curseForgeMods.DownloadModAsync(dependency.Id, dependency.Version, savePath);

    if (downloadSuccess)
    {
        Console.WriteLine($"    下载成功: {savePath}");
    }
    else
    {
        Console.WriteLine($"    下载失败: {dependency.Name}");
    }
}
```

## 配置选项

### 设置自定义下载源

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;

var curseForgeMods = new Mods("your-api-key");

// 设置自定义下载源（可选）
curseForgeMods.SetDownloadSource("https://your-custom-mirror.com/");

// 下载资源
await curseForgeMods.DownloadModAsync("sodium", "0.4.14", @"C:\Downloads\Sodium.jar");
```

### 调整请求超时

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;

var curseForgeMods = new Mods("your-api-key");

// 调整请求超时（默认10秒）
curseForgeMods.SetRequestTimeout(TimeSpan.FromSeconds(30));

// 搜索资源
var results = await curseForgeMods.SearchAsync("sodium");
```

## 错误处理

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;

var curseForgeMods = new Mods("your-api-key");

try
{
    var searchResults = await curseForgeMods.SearchAsync("sodium");
    Console.WriteLine($"找到 {searchResults.Count} 个结果");
}
catch (ApiException ex)
{
    Console.WriteLine($"API 错误: {ex.Message}");
    Console.WriteLine($"状态码: {ex.StatusCode}");
}
catch (RateLimitException ex)
{
    Console.WriteLine($"请求限流: {ex.Message}");
    Console.WriteLine($"重试时间: {ex.RetryAfter}");
}
catch (Exception ex)
{
    Console.WriteLine($"错误: {ex.Message}");
}
```

## 最佳实践

1. **API密钥管理**：确保 API 密钥的安全存储和使用
2. **错误处理**：实现适当的错误处理和重试机制
3. **缓存策略**：对搜索结果和资源信息实现缓存
4. **并发控制**：对大量下载和搜索操作实现适当的并发控制
5. **请求限流**：遵守平台的请求限制，避免被封禁
