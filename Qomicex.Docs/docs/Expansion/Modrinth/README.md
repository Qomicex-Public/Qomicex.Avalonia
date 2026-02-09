# Modrinth 资源管理

## 功能概述
Modrinth 模块提供了对 Modrinth 资源平台的完整访问支持，包括资源搜索、获取详情、下载等功能。Modrinth 是一个开源的 Minecraft 资源平台，专注于现代 Mod 生态系统。

## 支持的资源类型

### Mods
Mods 是最常见的资源类型，增强或修改 Minecraft 的功能。
```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.Modrinth;

var modrinthMods = new Mods();
```

### Modpacks
Modpacks 是预配置的模组组合，提供完整的游戏体验。
```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.Modrinth;

var modrinthModpacks = new ModPacks();
```

### ResourcePacks
ResourcePacks 改变游戏的视觉效果，包括材质、纹理等。
```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.Modrinth;

var modrinthResourcePacks = new ResourcePacks();
```

### DataPacks
DataPacks 改变游戏规则和行为，包括合成配方、进度系统等。
```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.Modrinth;

var modrinthDataPacks = new DataPacks();
```

### Shaders
Shaders 增强游戏的图形效果，包括光照、阴影等。
```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.Modrinth;

var modrinthShaders = new Shaders();
```

### Worlds
Worlds 提供自定义游戏世界，包括生存地图、冒险地图等。
```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.Modrinth;

var modrinthWorlds = new Worlds();
```

## 资源搜索

### 基础搜索

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.Modrinth;

var modrinthMods = new Mods();
var searchResults = await modrinthMods.SearchAsync("sodium");

foreach (var result in searchResults)
{
    Console.WriteLine($"Mod 名称: {result.Name}");
    Console.WriteLine($"作者: {string.Join(", ", result.Authors)}");
    Console.WriteLine($"下载次数: {result.DownloadCount}");
    Console.WriteLine($"简介: {result.Summary}");
    Console.WriteLine();
}
```

### 高级搜索

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.Modrinth;

var modrinthMods = new Mods();
var searchResults = await modrinthMods.SearchAsync(
    "sodium",
    gameVersion: "1.20.1",
    loaders: new[] { "fabric" },
    categories: new[] { "optimization" },
    index: Index.Popularity,
    page: 0,
    pageSize: 20
);
```

## 资源详情获取

### 获取资源详细信息

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.Modrinth;

var modrinthMods = new Mods();
var modDetails = await modrinthMods.GetModDetailsAsync("AANobbMI");

Console.WriteLine($"Mod 名称: {modDetails.Name}");
Console.WriteLine($"作者: {string.Join(", ", modDetails.Authors)}");
Console.WriteLine($"描述: {modDetails.Description}");
Console.WriteLine($"下载次数: {modDetails.DownloadCount}");
Console.WriteLine($"最新版本: {modDetails.LatestVersion}");

// 获取所有版本
var versions = await modrinthMods.GetModVersionsAsync("AANobbMI");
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
using Qomicex.Core.Modules.Helpers.Resources.Expansion.Modrinth;

var modrinthMods = new Mods();
string modId = "AANobbMI"; // Sodium 的 Modrinth ID

// 获取最新版本信息
var modDetails = await modrinthMods.GetModDetailsAsync(modId);
var latestVersion = modDetails.LatestVersion;

// 下载资源
string savePath = @"C:\Downloads\Sodium-" + latestVersion + ".jar";
bool downloadSuccess = await modrinthMods.DownloadModAsync(modId, latestVersion, savePath);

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
using Qomicex.Core.Modules.Helpers.Resources.Expansion.Modrinth;

var modrinthMods = new Mods();
string modId = "AANobbMI"; // Sodium 的 Modrinth ID
string version = "0.4.14";

string savePath = @"C:\Downloads\Sodium-" + version + ".jar";
bool downloadSuccess = await modrinthMods.DownloadModAsync(modId, version, savePath);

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
using Qomicex.Core.Modules.Helpers.Resources.Expansion.Modrinth;

var modrinthMods = new Mods();
string modId = "AANobbMI"; // Sodium 的 Modrinth ID

// 获取 Mod 详情
var modDetails = await modrinthMods.GetModDetailsAsync(modId);

// 获取依赖列表
var dependencies = await modrinthMods.GetModDependenciesAsync(modId);

Console.WriteLine($"{modId} 的依赖项:");
foreach (var dependency in dependencies)
{
    Console.WriteLine($"  - {dependency.Name} (版本: {dependency.Version})");

    // 下载依赖项
    string savePath = $@"C:\Downloads\{dependency.Name}-{dependency.Version}.jar";
    bool downloadSuccess = await modrinthMods.DownloadModAsync(dependency.Id, dependency.Version, savePath);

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
using Qomicex.Core.Modules.Helpers.Resources.Expansion.Modrinth;

var modrinthMods = new Mods();

// 设置自定义下载源（可选）
modrinthMods.SetDownloadSource("https://your-custom-mirror.com/");

// 下载资源
await modrinthMods.DownloadModAsync("AANobbMI", "0.4.14", @"C:\Downloads\Sodium.jar");
```

### 调整请求超时

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.Modrinth;

var modrinthMods = new Mods();

// 调整请求超时（默认10秒）
modrinthMods.SetRequestTimeout(TimeSpan.FromSeconds(30));

// 搜索资源
var results = await modrinthMods.SearchAsync("sodium");
```

## 错误处理

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.Modrinth;

var modrinthMods = new Mods();

try
{
    var searchResults = await modrinthMods.SearchAsync("sodium");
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

1. **API 调用频率**：Modrinth API 有请求限制，建议实现适当的缓存
2. **错误处理**：实现适当的错误处理和重试机制
3. **缓存策略**：对搜索结果和资源信息实现缓存
4. **并发控制**：对大量下载和搜索操作实现适当的并发控制
5. **资源版本管理**：确保下载的资源与 Minecraft 版本兼容

## 资源元数据

Modrinth 资源包含丰富的元数据：

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.Modrinth;

var modrinthMods = new Mods();
var modDetails = await modrinthMods.GetModDetailsAsync("AANobbMI");

Console.WriteLine("资源元数据:");
Console.WriteLine($"ID: {modDetails.Id}");
Console.WriteLine($"Slug: {modDetails.Slug}");
Console.WriteLine($"许可证: {modDetails.License}");
Console.WriteLine($"项目主页: {modDetails.Homepage}");
Console.WriteLine($"源代码: {modDetails.SourceCode}");
Console.WriteLine($"问题追踪: {modDetails.IssueTracker}");
Console.WriteLine($"Discord: {modDetails.Discord}");
Console.WriteLine($"下载总数: {modDetails.DownloadCount}");
Console.WriteLine($"创建时间: {modDetails.CreatedAt}");
Console.WriteLine($"更新时间: {modDetails.UpdatedAt}");
Console.WriteLine($"标签: {string.Join(", ", modDetails.Tags)}");
```

## 批量操作

### 批量获取资源详情

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.Modrinth;

var modrinthMods = new Mods();
var modIds = new[] { "AANobbMI", "P7dR8mSH", "Mr4mRFp7" }; // Sodium, Lithium, Phosphor

var modDetailsList = new List<ModDetails>();

foreach (var modId in modIds)
{
    try
    {
        var details = await modrinthMods.GetModDetailsAsync(modId);
        modDetailsList.Add(details);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"获取资源 {modId} 详情失败: {ex.Message}");
    }
}

// 处理结果
foreach (var details in modDetailsList)
{
    Console.WriteLine($"资源: {details.Name}");
    Console.WriteLine($"作者: {string.Join(", ", details.Authors)}");
    Console.WriteLine($"下载次数: {details.DownloadCount}");
    Console.WriteLine();
}
```
