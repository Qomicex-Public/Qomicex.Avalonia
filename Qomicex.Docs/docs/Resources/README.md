# 资源管理模块 (Resources)

> 提供 Minecraft 游戏资源的获取、管理和下载功能。

---

## 概述

资源管理模块负责处理 Minecraft 相关的所有资源操作，包括：

- 获取 Minecraft 版本列表和版本清单
- 管理本地游戏资源（库文件、资源文件、主 Jar 等）
- 获取 Mod 加载器（Forge、Fabric 等）的版本信息
- 检查和补全缺失的游戏文件

```
Resources
├── GameResourceHelper      # 游戏资源获取（版本列表等）
├── LocalResourceHelper     # 本地资源管理（库文件检查等）
└── ModLoaderResourceHelper # Mod 加载器资源管理
```

---

## GameResourceHelper 类

用于获取 Minecraft 官方版本信息。

### 命名空间

```csharp
using Qomicex.Core.Modules.Helpers.Resources;
```

### 构造函数

```csharp
public GameResourceHelper()
```

### 方法

#### GetMinecraftListAsync

异步获取 Minecraft 版本列表。

```csharp
public async Task<List<VersionInfo>> GetMinecraftListAsync(int source = 1)
```

**参数：**
| 参数名 | 类型 | 默认值 | 说明 |
|--------|------|--------|------|
| `source` | `int` | `1` | 下载源（1=官方，2=BMCLAPI） |

**返回值：** `List<VersionInfo>` - 版本信息列表

**示例：**
```csharp
var helper = new GameResourceHelper();
var versions = await helper.GetMinecraftListAsync(1);

foreach (var version in versions.Take(10))
{
    Console.WriteLine($"版本: {version.Id}, 类型: {version.Type}, 发布时间: {version.ReleaseTime}");
}
```

---

#### GetMinecraftVersionManifest

异步获取 Minecraft 版本清单（原始 JSON）。

```csharp
public async Task<dynamic?> GetMinecraftVersionManifest(int DownloadScore = 1)
```

**参数：**
| 参数名 | 类型 | 默认值 | 说明 |
|--------|------|--------|------|
| `DownloadScore` | `int` | `1` | 下载源（1=官方，2=BMCLAPI） |

**返回值：** `dynamic?` - 版本清单 JSON 对象

---

#### ParseVersionList

解析版本清单为版本信息列表。

```csharp
public List<VersionInfo> ParseVersionList(dynamic versionManifest)
```

**参数：**
| 参数名 | 类型 | 说明 |
|--------|------|------|
| `versionManifest` | `dynamic` | 版本清单 JSON 对象 |

**返回值：** `List<VersionInfo>` - 版本信息列表

---

### 嵌套类

#### VersionInfo

版本信息类。

```csharp
public class VersionInfo
{
    public string? Id { get; set; }           // 版本 ID（如 "1.20.1"）
    public string? Type { get; set; }         // 版本类型（release/snapshot）
    public DateTime ReleaseTime { get; set; } // 发布时间
    public string? Url { get; set; }          // 版本 JSON 文件 URL
}
```

---

## LocalResourceHelper 类

用于管理本地游戏资源，检查缺失文件。

### 命名空间

```csharp
using Qomicex.Core.Modules.Helpers.Resources;
```

### 枚举

#### DownloadSources

下载源枚举。

```csharp
public enum DownloadSources
{
    Mojang,   // 官方源
    BMCLAPI   // BMCLAPI 镜像源
}
```

---

### 类

#### LibInfo

库文件信息类。

```csharp
public class LibInfo
{
    public bool IsNativesLib = false;  // 是否为 Natives 库
    public bool IsCpLib = false;       // 是否为 ClassPath 库
    public string FullName { get; set; }  // 完整名称（Maven 坐标）
    public string Name { get; set; }      // 简称
    public string Path { get; set; }      // 相对路径
    public string Version { get; }         // 版本号
    public string Hash = string.Empty;     // SHA1 哈希
    public string Url = string.Empty;      // 下载 URL

    public bool NameExists(string Name);
    public bool PathExists(string Path);
}
```

---

#### MissFileData

缺失文件数据类。

```csharp
public class MissFileData
{
    public string Name = string.Empty;  // 文件名
    public string Path = string.Empty;  // 本地路径
    public string Url = string.Empty;   // 下载 URL
    public string Sha1 = string.Empty;  // SHA1 哈希
}
```

---

#### DownloadSource

下载源配置类。

```csharp
public class DownloadSource
{
    public string librariesSource = "https://libraries.minecraft.net/";
    public string mainJarSource = string.Empty;
    public string assetsIndexSource = string.Empty;
    public string assetsSource = "http://resources.download.minecraft.net/";
}
```

---

### 静态方法

#### GetLibraries

从 JSON 数据中获取库文件列表。

```csharp
public static List<LibInfo> GetLibraries(string jsonData)
```

**参数：**
| 参数名 | 类型 | 说明 |
|--------|------|------|
| `jsonData` | `string` | 版本 JSON 内容 |

**返回值：** `List<LibInfo>` - 库文件信息列表

---

#### MavenToPath

将 Maven 坐标转换为文件路径。

```csharp
public static string MavenToPath(string maven)
```

**参数：**
| 参数名 | 类型 | 说明 |
|--------|------|------|
| `maven` | `string` | Maven 坐标（如 `com.google.gson:gson:2.8.9`） |

**返回值：** `string` - 文件路径

**示例：**
```csharp
string path = LocalResourceHelper.MavenToPath("com.google.gson:gson:2.8.9");
// 返回: "com/google/gson/gson/2.8.9/gson-2.8.9.jar"
```

---

### 实例方法

#### 构造函数

```csharp
public LocalResourceHelper(int downloadSourceId = 0)
```

**参数：**
| 参数名 | 类型 | 默认值 | 说明 |
|--------|------|--------|------|
| `downloadSourceId` | `int` | `0` | 下载源（0=Mojang，1=BMCLAPI） |

---

#### SetDownloadSource

设置下载源。

```csharp
public void SetDownloadSource(int source)
```

---

#### GetMissLibrariesAsync

异步获取缺失的库文件列表。

```csharp
public async Task<List<MissFileData>> GetMissLibrariesAsync(string version, string gameDir)
```

**参数：**
| 参数名 | 类型 | 说明 |
|--------|------|------|
| `version` | `string` | 游戏版本 |
| `gameDir` | `string` | 游戏目录 |

**返回值：** `List<MissFileData>` - 缺失文件列表

---

#### GetMissMainJarAsync

异步获取缺失的主 Jar 文件。

```csharp
public async Task<MissFileData?> GetMissMainJarAsync(string version, string gameDir)
```

---

#### GetMissAssetsAsync

异步获取缺失的资源文件列表。

```csharp
public async Task<List<MissFileData>> GetMissAssetsAsync(string version, string gameDir)
```

---

#### GetAllMissFilesAsync

异步获取所有缺失的文件（库文件 + 主 Jar + 资源文件）。

```csharp
public async Task<List<MissFileData>> GetAllMissFilesAsync(string version, string gameDir)
```

**示例：**
```csharp
var helper = new LocalResourceHelper(1); // 使用 BMCLAPI 源

// 获取所有缺失的文件
var missFiles = await helper.GetAllMissFilesAsync("1.20.1", @"C:\Minecraft\.minecraft");

Console.WriteLine($"共缺失 {missFiles.Count} 个文件:");
foreach (var file in missFiles)
{
    Console.WriteLine($"  - {file.Name}: {file.Path}");
}
```

---

## ModLoaderResourceHelper 类

用于获取 Mod 加载器的版本信息和下载链接。

### 命名空间

```csharp
using Qomicex.Core.Modules.Helpers.Resources;
```

### 枚举

#### ModLoaderType

Mod 加载器类型枚举。

```csharp
public enum ModLoaderType
{
    All,        // 全部类型
    Forge,      // Forge
    Fabric,     // Fabric
    NeoForge,   // NeoForge
    Quilt,      // Quilt
    LiteLoader, // LiteLoader
    Optifine    // OptiFine
}
```

---

### 类

#### ModLoaderInfo

Mod 加载器版本信息类。

```csharp
public class ModLoaderInfo
{
    public ModLoaderType Type { get; set; }           // 类型
    public string Version { get; set; } = string.Empty; // 版本号
    public string MinecraftVersion { get; set; } = string.Empty; // 对应的 Minecraft 版本
    public string DownloadUrl { get; set; } = string.Empty; // 下载 URL
    public string Sha1 { get; set; } = string.Empty;    // SHA1 哈希
    public bool IsRecommended { get; set; } = false;     // 是否为推荐版本

    // 派生属性
    public string InstallerFileName { get; }  // 安装器文件名
    public string VersionJsonPath { get; }     // 版本 JSON 路径
}
```

---

### 构造函数

```csharp
public ModLoaderResourceHelper(int downloadSourceId = 0)
```

**参数：**
| 参数名 | 类型 | 默认值 | 说明 |
|--------|------|--------|------|
| `downloadSourceId` | `int` | `0` | 下载源（0=Official，1=BMCLAPI） |

---

### 方法

#### GetAvailableModLoaders

异步获取可用的 Mod 加载器版本列表。

```csharp
public async Task<List<ModLoaderInfo>> GetAvailableModLoaders(
    string minecraftVersion,
    ModLoaderType modLoaderType = ModLoaderType.All
)
```

**参数：**
| 参数名 | 类型 | 说明 |
|--------|------|------|
| `minecraftVersion` | `string` | Minecraft 版本（如 "1.20.1"） |
| `modLoaderType` | `ModLoaderType` | Mod 加载器类型 |

**返回值：** `List<ModLoaderInfo>` - Mod 加载器版本列表

**示例：**
```csharp
var helper = new ModLoaderResourceHelper(1); // 使用 BMCLAPI

// 获取 Forge 版本
var forgeVersions = await helper.GetAvailableModLoaders("1.20.1", ModLoaderType.Forge);
Console.WriteLine($"找到 {forgeVersions.Count} 个 Forge 版本");

// 获取推荐版本
var recommended = forgeVersions.FirstOrDefault(v => v.IsRecommended);
if (recommended != null)
{
    Console.WriteLine($"推荐版本: {recommended.Version}");
    Console.WriteLine($"下载地址: {recommended.DownloadUrl}");
}

// 获取所有类型的 Mod 加载器
var allLoaders = await helper.GetAvailableModLoaders("1.20.1", ModLoaderType.All);
foreach (var loader in allLoaders)
{
    Console.WriteLine($"{loader.Type}: {loader.Version}");
}
```

---

#### GetForgeVersions

异步获取 Forge 版本列表（内部方法，可通过 GetAvailableModLoaders 调用）。

```csharp
public async Task<List<ModLoaderInfo>> GetForgeVersions(string minecraftVersion)
```

---

#### GetFabricVersions

异步获取 Fabric 版本列表（内部方法，可通过 GetAvailableModLoaders 调用）。

```csharp
public async Task<List<ModLoaderInfo>> GetFabricVersions(string minecraftVersion)
```

---

#### GetNeoForgeVersions

异步获取 NeoForge 版本列表（内部方法，可通过 GetAvailableModLoaders 调用）。

```csharp
public async Task<List<ModLoaderInfo>> GetNeoForgeVersions(string minecraftVersion)
```

---

#### GetQuiltVersions

异步获取 Quilt 版本列表（内部方法，可通过 GetAvailableModLoaders 调用）。

```csharp
public async Task<List<ModLoaderInfo>> GetQuiltVersions(string minecraftVersion)
```

---

#### GetOptifineVersions

异步获取 OptiFine 版本列表（内部方法，可通过 GetAvailableModLoaders 调用）。

```csharp
public async Task<List<ModLoaderInfo>> GetOptifineVersions(string minecraftVersion)
```

---

#### GetLiteloaderVersions

异步获取 LiteLoader 版本列表（内部方法，可通过 GetAvailableModLoaders 调用）。

```csharp
public async Task<List<ModLoaderInfo>> GetLiteloaderVersions(string minecraftVersion)
```

---

## 总结

Resources 模块提供了完整的 Minecraft 资源管理功能：

1. **GameResourceHelper** - 获取官方 Minecraft 版本列表和版本清单
2. **LocalResourceHelper** - 管理本地资源，检查缺失的库文件、资源文件和主 Jar
3. **ModLoaderResourceHelper** - 获取各种 Mod 加载器（Forge、Fabric、NeoForge 等）的版本信息

这些类协同工作，为 Minecraft 启动器提供完整的资源获取和管理能力。

---

## 下一步

- [安装器详解](../Installers/README.md) - 了解 Mod 加载器安装
- [启动器详解](../Launcher/README.md) - 学习游戏启动管理
- [数据模块详解](../DataModules/README.md) - 了解核心数据模型
