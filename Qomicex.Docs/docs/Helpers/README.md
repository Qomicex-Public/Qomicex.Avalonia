# 辅助工具 (Helpers)

> 提供各种实用工具类，简化常见开发任务。

---

## 概述

Helpers 模块包含了一系列实用工具类，帮助开发者更高效地完成常见任务。这些工具类涵盖了 Java 管理、文件操作、系统信息获取等多个方面。

```
Helpers
├── GeneralHelper        # 通用工具
├── JavaHelper           # Java 管理
├── SystemInfoHelper     # 系统信息
├── Account              # 账户相关助手
├── Installers           # 安装器基类
├── Resources            # 资源管理助手
├── LogAnalysis          # 日志分析
└── MultiPlatforms       # 跨平台支持
```

---

## GeneralHelper 类

通用工具类，提供字符串处理、文件操作、压缩解压等常用功能。

### 命名空间

```csharp
using Qomicex.Core.Modules.Helpers;
```

### 方法

#### GetModLoaderType

获取指定版本使用的 Mod 加载器类型。

**参数：**
| 参数名 | 类型 | 说明 |
|--------|------|------|
| `Version` | `string` | Minecraft 版本号 |
| `GameDir` | `string` | 游戏目录路径 |

**返回值：** `string[]` - Mod 加载器类型数组

**示例：**
```csharp
var modLoaders = new GeneralHelper().GetModLoaderType("1.20.1-forge-47.0.0", @"C:\Minecraft\.minecraft");
foreach (var loader in modLoaders)
{
    Console.WriteLine($"检测到 Mod 加载器: {loader}");
}
```

---

#### CheckVersionAvailablity

检查指定版本是否可用。

**参数：**
| 参数名 | 类型 | 说明 |
|--------|------|------|
| `GameDir` | `string` | 游戏目录路径 |
| `Version` | `string` | 版本号 |

**返回值：** `State` - 状态结构体，包含可用性信息

**示例：**
```csharp
var state = new GeneralHelper().CheckVersionAvailablity(@"C:\Minecraft\.minecraft", "1.20.1");
Console.WriteLine($"版本状态: {state.Name}");
Console.WriteLine($"描述: {state.Describe}");
Console.WriteLine($"状态码: {state.Code}");
```

---

#### SearchVersions

搜索游戏目录中的所有版本。

**参数：**
| 参数名 | 类型 | 说明 |
|--------|------|------|
| `GameDir` | `string` | 游戏目录路径 |

**返回值：** `List<DataDetails.Version>` - 版本信息列表

**示例：**
```csharp
var versions = new GeneralHelper().SearchVersions(@"C:\Minecraft\.minecraft");
foreach (var version in versions)
{
    Console.WriteLine($"版本: {version.Name}");
    Console.WriteLine($"  类型: {string.Join(", ", version.Type)}");
    Console.WriteLine($"  游戏版本: {version.GameVersion}");
    Console.WriteLine($"  状态: {version.State}");
}
```

---

#### SearchVersionsFast

快速搜索游戏目录中的所有版本（仅返回版本名称）。

**参数：**
| 参数名 | 类型 | 说明 |
|--------|------|------|
| `GameDir` | `string` | 游戏目录路径 |

**返回值：** `List<string>` - 版本名称列表

**示例：**
```csharp
var versionNames = new GeneralHelper().SearchVersionsFast(@"C:\Minecraft\.minecraft");
Console.WriteLine($"找到 {versionNames.Count} 个版本:");
foreach (var name in versionNames)
{
    Console.WriteLine($"  - {name}");
}
```

---

#### Unzip

解压 ZIP 文件到指定目录。

**参数：**
| 参数名 | 类型 | 说明 |
|--------|------|------|
| `zipFilePath` | `string` | ZIP 文件路径 |
| `targetDir` | `string` | 解压目标目录 |

**返回值：** `bool` - 解压是否成功

**示例：**
```csharp
bool success = GeneralHelper.Unzip(
    @"C:\Downloads\modpack.zip",
    @"C:\Minecraft\modpacks\MyPack"
);

if (success)
{
    Console.WriteLine("✓ 解压成功");
}
else
{
    Console.WriteLine("✗ 解压失败");
}
```

---

#### VerifyFileSha1

验证文件的 SHA1 校验和。

**参数：**
| 参数名 | 类型 | 说明 |
|--------|------|------|
| `filePath` | `string` | 文件路径 |
| `expectedHash` | `string` | 预期的 SHA1 哈希值 |

**返回值：** `bool` - 校验是否通过

**示例：**
```csharp
bool isValid = GeneralHelper.VerifyFileSha1(
    @"C:\Minecraft\libraries\library.jar",
    "a1b2c3d4e5f6..."
);

if (isValid)
{
    Console.WriteLine("✓ 文件校验通过");
}
else
{
    Console.WriteLine("✗ 文件校验失败，可能需要重新下载");
}
```

---

#### DeleteExcept

删除目录中除指定后缀外的所有文件。

**参数：**
| 参数名 | 类型 | 说明 |
|--------|------|------|
| `folderPath` | `string` | 目录路径 |
| `keepSuffix` | `string` | 保留的文件后缀（如 ".json"） |

**返回值：** `bool` - 操作是否成功

**示例：**
```csharp
// 删除 logs 目录中除 .json 外的所有文件
bool success = GeneralHelper.DeleteExcept(
    @"C:\Minecraft\.minecraft\logs",
    ".json"
);

if (success)
{
    Console.WriteLine("✓ 清理完成");
}
```

---

## JavaHelper 类

Java 管理工具类，提供 Java 搜索、验证和选择功能。

### 命名空间

```csharp
using Qomicex.Core.Modules.Helpers;
```

### 枚举

#### JavaSearchMode

Java 搜索模式。

```csharp
public enum JavaSearchMode
{
    Quick,   // 快速搜索（搜索常用路径）
    Deep,    // 深度搜索（全面扫描系统）
    Custom   // 自定义搜索
}
```

#### JavaState

Java 状态。

```csharp
public enum JavaState
{
    Valid,                  // 有效
    InvalidPath,           // 路径无效
    MissingReleaseFile,    // 缺少 release 文件
    CorruptedReleaseFile,  // release 文件损坏
    UnknownError           // 未知错误
}
```

### 类

#### JavaSearchOptions

Java 搜索选项。

```csharp
public class JavaSearchOptions
{
    /// <summary>
    /// 搜索模式
    /// </summary>
    public JavaSearchMode Mode { get; set; } = JavaSearchMode.Quick;

    /// <summary>
    /// 游戏目录（可选）
    /// </summary>
    public string? GameDir { get; set; }

    /// <summary>
    /// 是否包含 JRE
    /// </summary>
    public bool IncludeJRE { get; set; } = true;

    /// <summary>
    /// 是否包含 JDK
    /// </summary>
    public bool IncludeJDK { get; set; } = true;

    /// <summary>
    /// 最大搜索深度
    /// </summary>
    public int MaxDepth { get; set; } = 5;

    /// <summary>
    /// 最大结果数
    /// </summary>
    public int MaxResults { get; set; } = 100;

    /// <summary>
    /// 是否扫描隐藏文件夹
    /// </summary>
    public bool ScanHiddenFolders { get; set; } = false;

    /// <summary>
    /// 是否包含网络驱动器
    /// </summary>
    public bool IncludeNetworkDrives { get; set; } = false;

    /// <summary>
    /// 自定义根路径
    /// </summary>
    public string? CustomRootPath { get; set; }

    /// <summary>
    /// 自定义排除路径列表
    /// </summary>
    public List<string> CustomExcludePaths { get; set; } = new();
}
```

#### JavaInfoExtended

Java 信息扩展类，继承自 `DataModules.DataDetails.Java`。

```csharp
public class JavaInfoExtended : DataModules.DataDetails.Java
{
    /// <summary>
    /// Java 状态
    /// </summary>
    public JavaState State { get; set; } = JavaState.UnknownError;

    /// <summary>
    /// 状态消息
    /// </summary>
    public string StateMessage { get; set; } = string.Empty;

    /// <summary>
    /// 发现方式
    /// </summary>
    public string DiscoveredBy { get; set; } = string.Empty;
}
```

### 静态方法

#### SearchJava

搜索系统中的 Java 安装。

**参数：**
| 参数名 | 类型 | 说明 |
|--------|------|------|
| `options` | `JavaSearchOptions?` | 搜索选项（可选） |

**返回值：** `List<JavaInfoExtended>` - Java 信息列表

**示例：**
```csharp
// 快速搜索
var quickOptions = new JavaHelper.JavaSearchOptions
{
    Mode = JavaHelper.JavaSearchMode.Fast,
    IncludeJRE = true,
    IncludeJDK = true
};
var quickResults = JavaHelper.SearchJava(quickOptions);
Console.WriteLine($"快速搜索找到 {quickResults.Count} 个 Java");

// 深度搜索
var deepOptions = new JavaHelper.JavaSearchOptions
{
    Mode = JavaHelper.JavaSearchMode.Deep,
    MaxDepth = 10,
    ScanHiddenFolders = true
};
var deepResults = JavaHelper.SearchJava(deepOptions);
Console.WriteLine($"深度搜索找到 {deepResults.Count} 个 Java");

// 显示结果
foreach (var java in deepResults)
{
    Console.WriteLine($"Java 路径: {java.Path}");
    Console.WriteLine($"  版本: {java.Version} (ID: {java.VersionID})");
    Console.WriteLine($"  类型: {java.Type}");
    Console.WriteLine($"  架构: {java.Arch}");
    Console.WriteLine($"  状态: {java.State}");
    Console.WriteLine();
}
```

---

#### CheckJavaCompatibility

检查 Java 是否与指定的 Minecraft 版本兼容。

**参数：**
| 参数名 | 类型 | 说明 |
|--------|------|------|
| `java` | `JavaInfoExtended` | Java 信息 |
| `minecraftVersion` | `string` | Minecraft 版本 |
| `gameDir` | `string` | 游戏目录 |

**返回值：** `bool` - 是否兼容

**示例：**
```csharp
var java = JavaHelper.SearchJava().First();
bool isCompatible = JavaHelper.CheckJavaCompatibility(java, "1.20.1", @"C:\Minecraft\.minecraft");

if (isCompatible)
{
    Console.WriteLine($"✓ Java {java.Version} 与 Minecraft 1.20.1 兼容");
}
else
{
    Console.WriteLine($"✗ Java {java.Version} 与 Minecraft 1.20.1 不兼容");
}
```

---

#### GetRecommendedJava

从 Java 列表中获取推荐用于指定 Minecraft 版本的 Java。

**参数：**
| 参数名 | 类型 | 说明 |
|--------|------|------|
| `javaList` | `List<JavaInfoExtended>` | Java 列表 |
| `minecraftVersion` | `string` | Minecraft 版本 |
| `gameDir` | `string` | 游戏目录 |

**返回值：** `List<JavaInfoExtended>` - 按推荐程度排序的 Java 列表

**示例：**
```csharp
var allJava = JavaHelper.SearchJava();
var recommended = JavaHelper.GetRecommendedJava(allJava, "1.20.1", @"C:\Minecraft\.minecraft");

Console.WriteLine("推荐的 Java 排序:");
foreach (var java in recommended.Take(3))
{
    Console.WriteLine($"  {java.Version} - {java.Path}");
}
```

---

## SystemInfoHelper 类

系统信息帮助类，提供操作系统、硬件信息获取功能。

### 命名空间

```csharp
using Qomicex.Core.Modules.Helpers;
```

### 静态属性

#### OsName

操作系统名称。

**类型：** `string`

**示例：**
```csharp
Console.WriteLine($"操作系统: {SystemInfoHelper.OsName}");
// 输出: Windows 10 或 macOS 或 Ubuntu
```

---

#### OsArch

操作系统架构。

**类型：** `string`

**示例：**
```csharp
Console.WriteLine($"系统架构: {SystemInfoHelper.OsArch}");
// 输出: x64 或 ARM64
```

---

#### Separator

系统路径分隔符。

**类型：** `string`

**示例：**
```csharp
Console.WriteLine($"路径分隔符: {SystemInfoHelper.Separator}");
// Windows 输出: \
// Linux/macOS 输出: /
```

### 静态方法

#### GetSystemInfo

获取完整的系统信息。

**返回值：** `DataModules.SystemInfo` - 系统信息结构体

**示例：**
```csharp
var sysInfo = SystemInfoHelper.GetSystemInfo();

Console.WriteLine("系统信息:");
Console.WriteLine($"  操作系统: {sysInfo.OS}");
Console.WriteLine($"  OS 版本: {sysInfo.OSVersion}");
Console.WriteLine($"  OS 名称: {sysInfo.OSName}");
Console.WriteLine($"  架构: {sysInfo.Architecture}");
Console.WriteLine($"  OS 版本ID: {sysInfo.OSVersionID}");
```

---

## 总结

Helpers 模块提供了以下类别的工具方法：

| 类别 | 类 | 主要功能 |
|------|------|----------|
| 通用工具 | `GeneralHelper` | 获取 Mod 加载器类型、检查版本可用性、搜索版本、解压 ZIP、验证 SHA1、删除文件 |
| Java 管理 | `JavaHelper` | 搜索 Java、检查兼容性、获取推荐 Java |
| 系统信息 | `SystemInfoHelper` | 获取操作系统、架构、系统信息 |

---

## 下一步

- [JavaHelper 详解](JavaHelper.md) - 学习 Java 管理工具
- [安装器详解](../Installers/README.md) - 了解 Mod 加载器安装
- [数据模块详解](../DataModules/README.md) - 了解核心数据模型
