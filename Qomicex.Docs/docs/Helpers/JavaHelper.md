# JavaHelper 详解

> 用于搜索、验证和管理 Java 运行时环境的工具类。

---

## 概述

`JavaHelper` 是 Qomicex.Core 中用于管理 Java 运行时的核心工具类。它能够：

- 自动搜索系统中已安装的 Java
- 验证 Java 版本是否满足要求
- 检测 Java 的架构和供应商信息
- 支持自定义搜索路径

---

## 命名空间

```csharp
using Qomicex.Core.Modules.Helpers;
```

---

## 类定义

```csharp
public class JavaHelper
{
    // 构造函数
    public JavaHelper();

    // 核心方法
    public Task<List<JavaInfo>> SearchJavaAsync(JavaSearchOptions options);
    public Task<JavaValidationResult> ValidateJavaAsync(string javaPath);
    public Task<JavaInfo> GetJavaInfoAsync(string javaPath);

    // 辅助方法
    public bool IsVersionCompatible(int majorVersion, string targetMinecraftVersion);
    public List<string> GetDefaultSearchPaths();
}
```

---

## 核心数据结构

### JavaInfo 类

表示一个 Java 安装的信息。

```csharp
public class JavaInfo
{
    public string Path { get; set; }                    // Java 可执行文件路径
    public string Version { get; set; }                 // 完整版本号（如 "17.0.2"）
    public int MajorVersion { get; set; }               // 主版本号（如 17）
    public int UpdateVersion { get; set; }              // 更新版本号（如 2）
    public string Architecture { get; set; }            // 架构（x64, x86, arm64）
    public string Vendor { get; set; }                  // 供应商
    public bool IsValid { get; set; }                   // 是否有效
    public JavaState State { get; set; }                // 状态
    public DateTime DetectedAt { get; set; }             // 检测时间
}
```

### JavaSearchOptions 类

配置 Java 搜索选项。

```csharp
public class JavaSearchOptions
{
    public JavaSearchMode SearchMode { get; set; } = JavaSearchMode.Fast;
    public bool CheckValidity { get; set; } = true;
    public bool CheckVersion { get; set; } = true;
    public List<string> CustomPaths { get; set; } = new();
    public bool IncludeEnvironmentPath { get; set; } = true;
    public bool IncludeRegistry { get; set; } = true;
    public bool IncludeCommonPaths { get; set; } = true;
    public int TimeoutSeconds { get; set; } = 30;
    public int? MinMajorVersion { get; set; }
    public int? MaxMajorVersion { get; set; }
}
```

### JavaSearchMode 枚举

```csharp
public enum JavaSearchMode
{
    Fast,               // 快速模式 - 只搜索常见位置
    Thorough,           // 彻底模式 - 扫描整个系统
    EnvironmentOnly,    // 仅环境变量 - 只检查 PATH 中的 Java
    CustomPathsOnly     // 自定义路径 - 只在指定路径中搜索
}
```

### JavaState 枚举

```csharp
public enum JavaState
{
    Valid,                  // 正常可用
    VersionTooLow,          // 版本过低
    VersionTooHigh,         // 版本过高
    ArchitectureMismatch,   // 架构不匹配
    Corrupted,              // 文件损坏或缺失
    PermissionDenied,       // 执行权限不足
    Unknown                 // 未知错误
}
```

---

## 核心方法详解

### SearchJavaAsync

搜索系统中的 Java 安装。

#### 方法签名

```csharp
public async Task<List<JavaInfo>> SearchJavaAsync(JavaSearchOptions options)
```

#### 参数

| 参数名 | 类型 | 说明 |
|--------|------|------|
| `options` | `JavaSearchOptions` | 搜索选项配置 |

#### 返回值

`Task<List<JavaInfo>>` - 找到的 Java 列表

#### 使用示例

```csharp
// 示例 1: 基本搜索
var javaHelper = new JavaHelper();
var javaList = await javaHelper.SearchJavaAsync(new JavaSearchOptions());

foreach (var java in javaList)
{
    Console.WriteLine($"{java.Path} - {java.Version}");
}

// 示例 2: 快速模式（只搜索常见位置）
var fastOptions = new JavaSearchOptions
{
    SearchMode = JavaSearchMode.Fast,
    CheckVersion = true,
    CheckValidity = true
};

var fastResults = await javaHelper.SearchJavaAsync(fastOptions);

// 示例 3: 只搜索指定路径
var customOptions = new JavaSearchOptions
{
    SearchMode = JavaSearchMode.CustomPathsOnly,
    CustomPaths = new List<string>
    {
        @"C:\Program Files\Java",
        @"C:\Program Files\Eclipse Adoptium",
        @"C:\Users\YourName\.jdks"
    }
};

var customResults = await javaHelper.SearchJavaAsync(customOptions);

// 示例 4: 筛选特定版本范围的 Java
var filteredOptions = new JavaSearchOptions
{
    MinMajorVersion = 17,
    MaxMajorVersion = 21,
    CheckVersion = true
};

var filteredJava = await javaHelper.SearchJavaAsync(filteredOptions);

// 示例 5: 完整的生产环境示例
public async Task<List<JavaInfo>> FindSuitableJavaForMinecraft(string minecraftVersion)
{
    var helper = new JavaHelper();

    // 根据 Minecraft 版本确定需要的 Java 版本
    int minJavaVersion = minecraftVersion switch
    {
        var v when v.StartsWith("1.20") || v.StartsWith("1.21") => 17,
        var v when v.StartsWith("1.18") || v.StartsWith("1.19") => 17,
        var v when v.StartsWith("1.17") => 16,
        _ => 8
    };

    var options = new JavaSearchOptions
    {
        SearchMode = JavaSearchMode.Fast,
        CheckVersion = true,
        CheckValidity = true,
        MinMajorVersion = minJavaVersion,
        IncludeRegistry = true,
        IncludeEnvironmentPath = true,
        IncludeCommonPaths = true
    };

    var javaList = await helper.SearchJavaAsync(options);

    // 按版本排序，优先返回较新的 Java
    return javaList
        .Where(j => j.IsValid && j.State == JavaState.Valid)
        .OrderByDescending(j => j.MajorVersion)
        .ThenByDescending(j => j.UpdateVersion)
        .ToList();
}

// 使用示例
var suitableJava = await FindSuitableJavaForMinecraft("1.20.1");
if (suitableJava.Any())
{
    Console.WriteLine($"推荐使用: {suitableJava.First().Path}");
}
```

---

## 其他方法

### GetJavaInfoAsync

获取指定路径 Java 的详细信息。

```csharp
public async Task<JavaInfo> GetJavaInfoAsync(string javaPath)
```

### ValidateJavaAsync

验证指定路径的 Java 是否有效。

```csharp
public async Task<JavaValidationResult> ValidateJavaAsync(string javaPath)
```

### IsVersionCompatible

检查 Java 版本是否与目标 Minecraft 版本兼容。

```csharp
public bool IsVersionCompatible(int majorVersion, string targetMinecraftVersion)
```

---

## 总结

JavaHelper 提供了完整的 Java 管理功能：

| 功能 | 说明 |
|------|------|
| 自动搜索 | 在系统中自动查找已安装的 Java |
| 版本检测 | 获取 Java 的详细版本信息 |
| 有效性验证 | 检查 Java 是否可用 |
| 兼容性检查 | 根据 Minecraft 版本推荐合适的 Java |

---

## 下一步

- [GeneralHelper 详解](GeneralHelper.md) - 通用工具方法
- [系统信息详解](../SystemInfo/README.md) - 获取系统硬件信息
