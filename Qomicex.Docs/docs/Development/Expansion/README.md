# Expansion（扩展资源管理）解析教程

## 概述

Qomicex.Core 的 Expansion 模块提供了对第三方资源平台的支持，目前主要支持 CurseForge 和 Modrinth 两个资源平台。这两个平台都是 Minecraft 资源的主要分发渠道，提供了大量的 Mod、整合包、资源包和数据包。

## 核心组件

### 1. 资源平台接口

所有资源平台都实现了统一的接口，提供了一致的操作方法。

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion;

public interface IResourcePlatform
{
    // 搜索资源
    Task<SearchResult> SearchAsync(SearchQuery query);

    // 获取资源详情
    Task<ResourceDetails> GetResourceDetailsAsync(string resourceId);

    // 下载资源
    Task<DownloadResult> DownloadResourceAsync(string resourceId, string destinationPath);

    // 获取资源文件列表
    Task<List<ResourceFile>> GetResourceFilesAsync(string resourceId);
}
```

### 2. CurseForge 平台

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;

// 创建 CurseForge 平台实例
var curseForge = new CurseForgePlatform("your-api-key");

// 搜索资源
var searchResult = await curseForge.SearchAsync(new SearchQuery
{
    Query = "sodium",
    GameVersion = "1.20.1",
    ResourceType = ResourceType.Mod
});

// 获取资源详情
var details = await curseForge.GetResourceDetailsAsync("394468"); // Sodium Mod ID

// 下载资源
var downloadResult = await curseForge.DownloadResourceAsync("394468", @"C:\Downloads\Sodium.jar");
```

### 3. Modrinth 平台

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.Modrinth;

// 创建 Modrinth 平台实例
var modrinth = new ModrinthPlatform();

// 搜索资源
var searchResult = await modrinth.SearchAsync(new SearchQuery
{
    Query = "sodium",
    GameVersion = "1.20.1",
    ResourceType = ResourceType.Mod
});

// 获取资源详情
var details = await modrinth.GetResourceDetailsAsync("AANobbMI"); // Sodium Mod ID

// 下载资源
var downloadResult = await modrinth.DownloadResourceAsync("AANobbMI", @"C:\Downloads\Sodium.jar");
```

## 资源类型

### 1. 资源类型枚举

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion;

public enum ResourceType
{
    Mod,              // 模组
    ModPack,          // 整合包
    ResourcePack,     // 资源包
    DataPack,         // 数据包
    ShaderPack        // 光影包
}
```

### 2. 搜索查询

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion;

var query = new SearchQuery
{
    Query = "sodium",            // 搜索关键词
    GameVersion = "1.20.1",      // 游戏版本
    ResourceType = ResourceType.Mod,  // 资源类型
    ModLoader = ModLoader.Fabric,     // 模组加载器
    Page = 0,                    // 页码
    PageSize = 20                // 每页大小
};
```

## 资源搜索

### 1. 基本搜索

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;

var curseForge = new CurseForgePlatform("your-api-key");

var searchResult = await curseForge.SearchAsync(new SearchQuery
{
    Query = "sodium",
    GameVersion = "1.20.1",
    ResourceType = ResourceType.Mod
});

foreach (var result in searchResult.Results)
{
    Console.WriteLine($"名称: {result.Name}");
    Console.WriteLine($"作者: {result.Author}");
    Console.WriteLine($"下载次数: {result.DownloadCount}");
    Console.WriteLine($"评分: {result.Rating}");
    Console.WriteLine($"描述: {result.Description}");
    Console.WriteLine();
}
```

### 2. 高级搜索

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;

var curseForge = new CurseForgePlatform("your-api-key");

var searchResult = await curseForge.SearchAsync(new SearchQuery
{
    Query = "sodium",
    GameVersion = "1.20.1",
    ResourceType = ResourceType.Mod,
    ModLoader = ModLoader.Fabric,
    SortBy = SortType.DownloadCount,
    Page = 0,
    PageSize = 20
});

foreach (var result in searchResult.Results)
{
    Console.WriteLine($"排名: {result.Rank}");
    Console.WriteLine($"名称: {result.Name}");
    Console.WriteLine($"下载次数: {result.DownloadCount}");
    Console.WriteLine($"评分: {result.Rating}");
    Console.WriteLine($"最后更新: {result.LastUpdated}");
    Console.WriteLine();
}
```

## 资源详情获取

### 1. 获取资源基本信息

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;

var curseForge = new CurseForgePlatform("your-api-key");
var details = await curseForge.GetResourceDetailsAsync("394468");

Console.WriteLine($"名称: {details.Name}");
Console.WriteLine($"作者: {details.Author}");
Console.WriteLine($"下载次数: {details.DownloadCount}");
Console.WriteLine($"评分: {details.Rating}");
Console.WriteLine($"描述: {details.Description}");
Console.WriteLine($"游戏版本: {string.Join(", ", details.SupportedVersions)}");
Console.WriteLine($"Mod 加载器: {string.Join(", ", details.SupportedModLoaders)}");
```

### 2. 获取资源文件列表

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;

var curseForge = new CurseForgePlatform("your-api-key");
var files = await curseForge.GetResourceFilesAsync("394468");

foreach (var file in files)
{
    Console.WriteLine($"文件名: {file.FileName}");
    Console.WriteLine($"下载链接: {file.DownloadUrl}");
    Console.WriteLine($"大小: {file.Size}");
    Console.WriteLine($"版本: {file.Version}");
    Console.WriteLine($"游戏版本: {string.Join(", ", file.SupportedVersions)}");
    Console.WriteLine($"上传时间: {file.UploadedAt}");
    Console.WriteLine();
}
```

## 资源下载

### 1. 基本下载

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;

var curseForge = new CurseForgePlatform("your-api-key");

var downloadResult = await curseForge.DownloadResourceAsync(
    "394468",
    @"C:\Downloads\Sodium.jar"
);

if (downloadResult.IsSuccess)
{
    Console.WriteLine($"下载成功！");
    Console.WriteLine($"文件大小: {downloadResult.Size} bytes");
    Console.WriteLine($"下载时间: {downloadResult.DownloadTime} ms");
}
else
{
    Console.WriteLine($"下载失败: {downloadResult.ErrorMessage}");
}
```

### 2. 下载进度监控

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;

var curseForge = new CurseForgePlatform("your-api-key");

var downloadResult = await curseForge.DownloadResourceAsync(
    "394468",
    @"C:\Downloads\Sodium.jar",
    (progress, totalSize, downloadedSize) =>
    {
        var percentage = (double)downloadedSize / totalSize * 100;
        Console.WriteLine($"下载进度: {percentage:F2}% ({downloadedSize}/{totalSize} bytes)");
    }
);

if (downloadResult.IsSuccess)
{
    Console.WriteLine($"下载成功！");
}
else
{
    Console.WriteLine($"下载失败: {downloadResult.ErrorMessage}");
}
```

## 资源管理

### 1. 资源缓存

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion;

// 配置资源缓存
var cacheOptions = new ResourceCacheOptions
{
    CacheLocation = @"C:\Cache\Resources",
    MaxCacheSize = 10 * 1024 * 1024 * 1024, // 10GB
    CacheDuration = TimeSpan.FromDays(7)
};

// 使用缓存的平台实例
var curseForge = new CurseForgePlatform("your-api-key", cacheOptions);
```

### 2. 资源验证

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;

var curseForge = new CurseForgePlatform("your-api-key");

var isValid = await curseForge.VerifyResourceAsync(
    "394468",
    @"C:\Downloads\Sodium.jar"
);

if (isValid)
{
    Console.WriteLine("资源验证成功！");
}
else
{
    Console.WriteLine("资源验证失败！");
}
```

## 常见问题

### 1. API 密钥问题

**问题描述**：CurseForge 平台需要 API 密钥，如何获取？

**解决方案**：

1. 访问 CurseForge 开发者页面：https://console.curseforge.com/
2. 注册或登录账号
3. 创建新的 API 密钥
4. 复制 API 密钥并在代码中使用

### 2. 搜索结果为空

**问题描述**：搜索资源时返回空结果。

**解决方案**：

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;

var curseForge = new CurseForgePlatform("your-api-key");

try
{
    var searchResult = await curseForge.SearchAsync(new SearchQuery
    {
        Query = "sodium",
        GameVersion = "1.20.1",
        ResourceType = ResourceType.Mod
    });

    if (searchResult.Results.Count == 0)
    {
        Console.WriteLine("未找到结果，请尝试调整搜索条件！");
    }
    else
    {
        foreach (var result in searchResult.Results)
        {
            Console.WriteLine($"名称: {result.Name}");
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine($"搜索出错: {ex.Message}");
}
```

### 3. 下载失败

**问题描述**：下载资源时失败。

**解决方案**：

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;

var curseForge = new CurseForgePlatform("your-api-key");

try
{
    var downloadResult = await curseForge.DownloadResourceAsync(
        "394468",
        @"C:\Downloads\Sodium.jar"
    );

    if (downloadResult.IsSuccess)
    {
        Console.WriteLine("下载成功！");
    }
    else
    {
        Console.WriteLine($"下载失败: {downloadResult.ErrorMessage}");

        if (downloadResult.Retryable)
        {
            Console.WriteLine("可以重试下载！");
            // 重试下载
            downloadResult = await curseForge.DownloadResourceAsync(
                "394468",
                @"C:\Downloads\Sodium.jar"
            );
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine($"下载出错: {ex.Message}");
}
```

### 4. 资源版本不匹配

**问题描述**：下载的资源版本与游戏版本不匹配。

**解决方案**：

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;

var curseForge = new CurseForgePlatform("your-api-key");

// 获取资源详情
var details = await curseForge.GetResourceDetailsAsync("394468");

// 检查是否支持所需版本
if (!details.SupportedVersions.Contains("1.20.1"))
{
    Console.WriteLine($"资源不支持 1.20.1 版本！");

    // 获取支持的版本列表
    Console.WriteLine($"支持的版本: {string.Join(", ", details.SupportedVersions)}");

    // 尝试获取其他版本
    var files = await curseForge.GetResourceFilesAsync("394468");
    var compatibleFiles = files.Where(f => f.SupportedVersions.Contains("1.20.1")).ToList();

    if (compatibleFiles.Any())
    {
        Console.WriteLine($"找到 {compatibleFiles.Count} 个兼容的文件！");

        // 下载兼容的文件
        var downloadResult = await curseForge.DownloadResourceAsync(
            compatibleFiles[0].FileId,
            @"C:\Downloads\Sodium.jar"
        );
    }
}
else
{
    // 下载资源
    var downloadResult = await curseForge.DownloadResourceAsync("394468", @"C:\Downloads\Sodium.jar");
}
```

## 最佳实践

### 1. 错误处理

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;

var curseForge = new CurseForgePlatform("your-api-key");

try
{
    var searchResult = await curseForge.SearchAsync(new SearchQuery
    {
        Query = "sodium",
        GameVersion = "1.20.1",
        ResourceType = ResourceType.Mod
    });

    foreach (var result in searchResult.Results)
    {
        Console.WriteLine($"名称: {result.Name}");
    }
}
catch (ApiException ex)
{
    Console.WriteLine($"API 错误: {ex.Message}");
    Console.WriteLine($"状态码: {ex.StatusCode}");
}
catch (NetworkException ex)
{
    Console.WriteLine($"网络错误: {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"未知错误: {ex.Message}");
    Console.WriteLine(ex.StackTrace);
}
```

### 2. 异步处理

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;

var curseForge = new CurseForgePlatform("your-api-key");

// 异步搜索资源
var searchTask = curseForge.SearchAsync(new SearchQuery
{
    Query = "sodium",
    GameVersion = "1.20.1",
    ResourceType = ResourceType.Mod
});

// 显示加载状态
Console.WriteLine("正在搜索资源...");

// 等待任务完成
await searchTask;

// 处理搜索结果
var searchResult = await searchTask;

foreach (var result in searchResult.Results)
{
    Console.WriteLine($"名称: {result.Name}");
}
```

### 3. 资源缓存管理

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion;

var cacheOptions = new ResourceCacheOptions
{
    CacheLocation = @"C:\Cache\Resources",
    MaxCacheSize = 10 * 1024 * 1024 * 1024,
    CacheDuration = TimeSpan.FromDays(7)
};

var curseForge = new CurseForgePlatform("your-api-key", cacheOptions);

// 清理过期缓存
await curseForge.ClearExpiredCacheAsync();

// 获取缓存统计信息
var cacheStats = curseForge.GetCacheStatistics();
Console.WriteLine($"缓存文件数: {cacheStats.FileCount}");
Console.WriteLine($"缓存大小: {cacheStats.TotalSize} bytes");
Console.WriteLine($"命中率: {cacheStats.HitRate:F2}%");
```

### 4. 资源批量操作

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;

var curseForge = new CurseForgePlatform("your-api-key");

// 搜索并下载多个资源
var searchResult = await curseForge.SearchAsync(new SearchQuery
{
    Query = "sodium",
    GameVersion = "1.20.1",
    ResourceType = ResourceType.Mod
});

foreach (var result in searchResult.Results)
{
    try
    {
        var downloadResult = await curseForge.DownloadResourceAsync(
            result.ResourceId,
            Path.Combine(@"C:\Downloads\Mods", $"{result.Name}.jar")
        );

        if (downloadResult.IsSuccess)
        {
            Console.WriteLine($"下载成功: {result.Name}");
        }
        else
        {
            Console.WriteLine($"下载失败: {result.Name} - {downloadResult.ErrorMessage}");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"处理资源 {result.Name} 时出错: {ex.Message}");
    }
}
```
