# 扩展模块 (Expansion)

> 提供与 CurseForge 和 Modrinth 两大 Minecraft 资源平台的集成支持。

---

## 概述

扩展模块为 Qomicex.Core 提供了与主流 Minecraft 资源平台的 API 对接能力，支持搜索、浏览和下载各种资源类型（Mod、整合包、资源包等）。

```
Expansion
├── CurseForge          # CurseForge 平台集成
│   ├── CurseForgeBase  # 基础类
│   ├── Mods            # Mod 资源
│   ├── Modpacks        # 整合包
│   ├── ResourcePacks   # 资源包
│   └── ...           # 其他资源类型
└── Modrinth            # Modrinth 平台集成
    ├── ModrinthBase    # 基础类
    ├── Mods            # Mod 资源
    ├── ModPacks        # 整合包
    └── ...           # 其他资源类型
```

---

## 命名空间

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;
using Qomicex.Core.Modules.Helpers.Resources.Expansion.Modrinth;
```

---

## CurseForge 模块

CurseForge 是全球最大的 Minecraft 资源平台之一，提供海量的 Mod、整合包、资源包等资源。

### CurseForgeBase 类

CurseForge 功能的基础类，提供 API 调用和数据获取的核心功能。

#### 构造函数

```csharp
public CurseForgeBase(string apiKey, string searchUrl, string modUrl)
```

**参数：**
| 参数名 | 类型 | 说明 |
|--------|------|------|
| `apiKey` | `string` | CurseForge API 密钥 |
| `searchUrl` | `string` | 搜索 API 端点 URL |
| `modUrl` | `string` | 获取 Mod 详情的 API 端点 URL |

#### SortField 枚举

排序字段选项。

```csharp
public enum SortField
{
    Featured = 1,           // 推荐
    Popularity = 2,         // 人气
    LastUpdated = 3,        // 最近更新
    Name = 4,               // 名称
    Author = 5,             // 作者
    TotalDownloads = 6,     // 总下载量
    Category = 7,           // 分类
    GameVersion = 8,        // 游戏版本
    EarlyAccess = 9,        // 抢先体验
    FeaturedReleased = 10,  // 推荐发布
    ReleasedDate = 11,      // 发布日期
    Rating = 12             // 评分
}
```

#### ModLoaderType 静态类

Mod 加载器类型常量。

```csharp
public static class ModLoaderType
{
    public const string Any = "Any";               // 任意
    public const string Forge = "Forge";           // Forge
    public const string LiteLoader = "LiteLoader"; // LiteLoader
    public const string Fabric = "Fabric";         // Fabric
    public const string Quilt = "Quilt";           // Quilt
    public const string NeoForge = "NeoForge";     // NeoForge

    public static readonly List<string> All = new()
    {
        Forge, LiteLoader, Fabric, Quilt, NeoForge
    };
}
```

#### 数据模型类

##### CurseForgeSearchResult

搜索结果项。

```csharp
public class CurseForgeSearchResult
{
    public string Id { get; set; } = string.Empty;                    // 资源 ID
    public string Name { get; set; } = string.Empty;                  // 资源名称
    public string Slug { get; set; } = string.Empty;                  // URL 友好标识
    public string Summary { get; set; } = string.Empty;                // 简介
    public string Status { get; set; } = string.Empty;                 // 状态
    public string GameVersion { get; set; } = string.Empty;            // 游戏版本
    public string DownloadCount { get; set; } = string.Empty;          // 下载次数
    public bool IsFeatured { get; set; } = false;                       // 是否推荐
    public List<CategoryMeta> Categories { get; set; } = new();     // 分类列表
    public string IconUrl { get; set; } = string.Empty;                // 图标 URL
    public List<AuthorMeta> Authors { get; set; } = new();            // 作者列表
    public List<ScreenshotsMeta> Screenshots { get; set; } = new();   // 截图列表
}
```

##### CurseForgeInfo

资源详细信息。

```csharp
public class CurseForgeInfo
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public int Status { get; set; }
    public int DownloadCount { get; set; }
    public bool IsFeatured { get; set; }
    public List<CategoryMeta> Categories { get; set; } = new();
    public string IconUrl { get; set; } = string.Empty;
    public List<AuthorMeta> Authors { get; set; } = new();
    public List<ScreenshotsMeta> Screenshots { get; set; } = new();
    public List<CurseForgeFilesMeta> Files { get; set; } = new();
    public List<CurseForgeDependenciesMeta> Dependencies { get; set; } = new();
}
```

##### 其他元数据类

```csharp
public class CategoryMeta
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}

public class AuthorMeta
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}

public class ScreenshotsMeta
{
    public int Id { get; set; }
    public int ModId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ThumbnailUrl { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}

public class CurseForgeFilesMeta
{
    public string FileId { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public int ReleaseType { get; set; }
    public string GameVersion { get; set; } = string.Empty;
    public int ModLoader { get; set; }
}

public class CurseForgeDependenciesMeta
{
    public int Id { get; set; }
    public int Type { get; set; }
}
```

### CurseForge 资源类型类

CurseForge 为不同类型的资源提供了专门的类：

| 类名 | 资源类型 | 说明 |
|------|----------|------|
| `Mods` | Mod | Minecraft 模组 |
| `Modpacks` | 整合包 | 预配置的 Mod 集合 |
| `ResourcePacks` | 资源包 | 纹理、音效等资源 |
| `DataPacks` | 数据包 | 游戏数据修改 |
| `Shaders` | 着色器 | 光影效果 |
| `Worlds` | 世界存档 | 地图存档 |

所有资源类型类都继承自 `CurseForgeBase`，具有相同的基础功能。

---

## Modrinth 模块

Modrinth 是一个现代化的 Minecraft 资源平台，以其简洁的界面和快速的搜索体验著称。

### ModrinthBase 类

Modrinth 功能的基础类。

#### 构造函数

```csharp
public ModrinthBase()
```

#### 常量

```csharp
internal string BASEURL = "https://api.modrinth.com/";
internal string StagingURL = "https://staging-api.modrinth.com/";
```

#### 索引常量

```csharp
public static class Index
{
    public const string Relevance = "relevance";       // 相关度
    public const string Downloads = "downloads";       // 下载量
    public const string Follows = "follows";            // 关注数
    public const string Newest = "newest";             // 最新发布
    public const string Updated = "updated";           // 最近更新
}
```

#### 数据模型类

##### ProjectInfo

项目（资源）详细信息。

```csharp
public class ProjectInfo
{
    public string ProjectId { get; set; } = string.Empty;          // 项目ID
    public string Title { get; set; } = string.Empty;              // 标题
    public string Description { get; set; } = string.Empty;      // 描述
    public List<string> Categories { get; set; } = new();          // 分类列表
    public List<ModrinthTag> Tags { get; set; } = new();           // 标签列表
    public string IconUrl { get; set; } = string.Empty;            // 图标URL
    public string Author { get; set; } = string.Empty;             // 作者
    public string Slug { get; set; } = string.Empty;               // 别名
    public string WebsiteUrl { get; set; } = string.Empty;         // 网站URL
    public int DownloadCount { get; set; }                           // 下载次数
    public int FollowerCount { get; set; }                           // 关注者数量
    public DateTime PublishedAt { get; set; }                        // 发布时间
    public DateTime UpdatedAt { get; set; }                        // 更新时间
    public bool IsFeatured { get; set; }                           // 是否推荐
    public List<GalleryItem> Gallery { get; set; } = new();         // 画廊图片列表
    public string License { get; set; } = string.Empty;             // 许可证
    public string ProjectType { get; set; } = string.Empty;         // 项目类型
    public string Body { get; set; } = string.Empty;                // 项目详情（Markdown）
}
```

##### 其他重要模型类

```csharp
public class ProjectVersionInfo
{
    public string Name { get; set; } = string.Empty;               // 版本名称
    public string VersionNumber { get; set; } = string.Empty;      // 版本号
    public string Changelog { get; set; } = string.Empty;         // 更新日志
    public DateTime PublishedAt { get; set; }                    // 发布时间
    public bool Featured { get; set; }                            // 是否推荐
    public List<string> GameVersions { get; set; } = new();        // 支持的游戏版本
    public List<string> Loaders { get; set; } = new();             // 支持的Mod加载器
    public string DownloadUrl { get; set; } = string.Empty;        // 下载URL
    public int Downloads { get; set; }                               // 下载次数
    public string FileName { get; set; } = string.Empty;           // 文件名
    public string FileSize { get; set; } = string.Empty;           // 文件大小
    public List<DependenciesInfo> Dependencies { get; set; } = new(); // 依赖列表
    public FileHashes Hashes { get; set; } = new();                // 文件哈希值
}

public class SearchResult
{
    public int Hits { get; set; }                                   // 搜索结果数量
    public int Offset { get; set; }                                 // 偏移量
    public int Limit { get; set; }                                  // 限制数量
    public List<SearchResultInfo> Results { get; set; } = new();   // 搜索结果列表
}

public class SearchResultInfo
{
    public string ProjectId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> Categories { get; set; } = new();
    public List<string> Tags { get; set; } = new();
    public string IconUrl { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public int DownloadCount { get; set; }
    public DateTime PublishedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsFeatured { get; set; }
    public string ProjectType { get; set; } = string.Empty;
}

public class GalleryItem
{
    public string Url { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Width { get; set; }
    public int Height { get; set; }
}

public class DependenciesInfo
{
    public string ModId { get; set; } = string.Empty;
    public string VersionId { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string DependencyType { get; set; } = string.Empty;  // required, optional, incompatible, embedded
}

public class FileHashes
{
    public string Sha1 { get; set; } = string.Empty;
    public string Sha512 { get; set; } = string.Empty;
    public string Md5 { get; set; } = string.Empty;
}

public class ModrinthTag
{
    public string Icon { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
}
```

### Modrinth 资源类型类

| 类名 | 资源类型 | 说明 |
|------|----------|------|
| `Mods` | Mod | Minecraft 模组 |
| `ModPacks` | 整合包 | 预配置的 Mod 集合 |
| `ResourcePacks` | 资源包 | 纹理、音效等资源 |
| `DataPacks` | 数据包 | 游戏数据修改 |
| `Shaders` | 着色器 | 光影效果 |
| `Worlds` | 世界存档 | 地图存档 |

---

## 使用示例

### CurseForge 搜索示例

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;

// 创建 CurseForge Mods 实例
var mods = new Mods(
    apiKey: "your-api-key",
    searchUrl: "https://api.curseforge.com/v1/mods/search",
    modUrl: "https://api.curseforge.com/v1/mods"
);

// 搜索 Mod
var results = await mods.SearchAsync(
    searchFilter: "jei",
    gameVersions: new[] { "1.20.1" },
    categories: null,
    modLoaderTypes: new[] { "Forge" },
    sortField: SortField.Popularity,
    page: 1,
    pageSize: 20
);

Console.WriteLine($"找到 {results.Count} 个结果");
foreach (var mod in results)
{
    Console.WriteLine($"- {mod.Name} ({mod.DownloadCount} 下载)");
}
```

### Modrinth 搜索示例

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.Modrinth;

// 创建 Modrinth Mods 实例
var mods = new Mods();

// 搜索 Mod
var results = await mods.SearchAsync(
    query: "sodium",
    projectType: "mod",
    gameVersion: "1.20.1",
    categories: null,
    loaders: new[] { "fabric" },
    index: Index.Downloads,
    page: 0,
    pageSize: 20
);

Console.WriteLine($"找到 {results.Hits} 个结果");
foreach (var mod in results.Results)
{
    Console.WriteLine($"- {mod.Title} ({mod.DownloadCount} 下载)");
}

// 获取项目详情
var projectInfo = await mods.GetProjectAsync("sodium");
Console.WriteLine($"项目: {projectInfo.Title}");
Console.WriteLine($"描述: {projectInfo.Description}");
Console.WriteLine($"作者: {projectInfo.Author}");
```

---

## 总结

Expansion 模块提供了完整的第三方资源平台集成能力：

1. **CurseForge** - 支持全类型资源搜索和获取
2. **Modrinth** - 现代化的资源平台，API 设计简洁

两个平台都支持：
- 多类型资源（Mod、整合包、资源包等）
- 高级搜索（按版本、加载器、分类过滤）
- 排序和分页
- 详细信息获取

---

## 下一步

- [资源管理详解](../Resources/README.md) - 学习资源下载和管理
- [安装器详解](../Installers/README.md) - 了解 Mod 加载器安装
