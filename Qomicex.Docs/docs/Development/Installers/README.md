# 安装器

在 Qomicex.Core 中，我们已经为开发者实现了您在 Minecraft 开发过程中可能遇到的大部分模组基础设施。

## 支持列表

|      项目名称       |    支持状态     |
|:---------------:|:-----------:|:---:|
|   Forge （旧版）    |     受支持     |  ✅   |
|   Forge （新版）    |     受支持     |  ✅  |
|   LiteLoader    |     受支持     |  ✅  |
|     Fabric      |     受支持     |  ✅  |
|    Optifine     |     受支持     |  ✅  |
|      Quilt      |     受支持     |  ✅  |
| CurseForge 整合包  |     受支持     |  ✅  |

[[toc]]

## 通用安装接口

所有的安装器都实现了相同的接口，这使得在代码中切换不同的安装器变得非常简单。

```csharp
using Qomicex.Core.Modules.Helpers.Installers;

public interface IInstaller
{
    // 获取安装器信息
    InstallerInfo GetInstallerInfo();

    // 安装 Mod 加载器
    Task<InstallResult> InstallAsync(string versionId, string inheritsFromJson, string para1, string para2, string para3, string para4);

    // 验证安装
    Task<ValidationResult> ValidateAsync(string versionId, string gameDirectory);

    // 获取支持的版本
    Task<IEnumerable<VersionInfo>> GetSupportedVersionsAsync(string gameVersion);
}
```

## 安装器基类

所有的安装器都继承自 InstallerBase 类，它提供了通用的安装功能。

```csharp
using Qomicex.Core.Modules.Helpers.Installers;

public abstract class InstallerBase : IInstaller
{
    // 通用下载方法
    protected async Task<string> DownloadFileAsync(string url, string destinationPath);

    // 通用文件操作方法
    protected void ExtractArchive(string archivePath, string destinationPath);

    // 通用配置文件处理方法
    protected string MergeVersionJson(string mainVersionJson, string mergedVersionJson, string? defaultVersionId);

    // 通用依赖检查方法
    protected async Task<bool> CheckDependenciesAsync(string versionId);
}
```

## Forge 安装器

### 使用方法

```csharp
using Qomicex.Core.Modules.Helpers.Installers;

// 创建 Forge 安装器实例
var forgeInstaller = new ForgeInstaller((int)DownloadSource.Official, @"C:\Games\.minecraft");

try
{
    // 安装 Forge
    var result = await forgeInstaller.InstallAsync(
        "1.20.1-forge-47.1.3", // 版本 ID
        null, // 继承版本 JSON（可选）
        "1.20.1", // 游戏版本
        "47.1.3", // Forge 版本
        null, // 额外参数 1
        null // 额外参数 2
    );

    if (result.IsSuccess)
    {
        Console.WriteLine("Forge 安装成功！");
        Console.WriteLine($"安装路径: {result.InstallPath}");
    }
    else
    {
        Console.WriteLine($"安装失败: {result.ErrorMessage}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"安装过程中发生错误: {ex.Message}");
}
```

### 高级用法

```csharp
using Qomicex.Core.Modules.Helpers.Installers;

var forgeInstaller = new ForgeInstaller((int)DownloadSource.Official, @"C:\Games\.minecraft");

// 检查 Forge 版本是否与游戏版本兼容
var compatible = await forgeInstaller.CheckCompatibilityAsync("1.20.1", "47.1.3");
if (compatible)
    Console.WriteLine("版本兼容");

// 获取支持的 Forge 版本
var supportedVersions = await forgeInstaller.GetSupportedVersionsAsync("1.20.1");
foreach (var version in supportedVersions)
{
    Console.WriteLine($"版本: {version.Version}");
    Console.WriteLine($"类型: {version.Type}");
    Console.WriteLine($"下载链接: {version.DownloadUrl}");
}
```

## Fabric 安装器

### 使用方法

```csharp
using Qomicex.Core.Modules.Helpers.Installers;

// 创建 Fabric 安装器实例
var fabricInstaller = new FabricInstaller((int)DownloadSource.Official, @"C:\Games\.minecraft");

try
{
    // 安装 Fabric
    var result = await fabricInstaller.InstallAsync(
        "1.20.1-fabric-0.14.24", // 版本 ID
        null, // 继承版本 JSON（可选）
        "1.20.1", // 游戏版本
        "0.14.24", // Fabric 版本
        null, // 额外参数 1
        null // 额外参数 2
    );

    if (result.IsSuccess)
    {
        Console.WriteLine("Fabric 安装成功！");
        Console.WriteLine($"安装路径: {result.InstallPath}");
    }
    else
    {
        Console.WriteLine($"安装失败: {result.ErrorMessage}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"安装过程中发生错误: {ex.Message}");
}
```

### 高级用法

```csharp
using Qomicex.Core.Modules.Helpers.Installers;

var fabricInstaller = new FabricInstaller((int)DownloadSource.Official, @"C:\Games\.minecraft");

// 获取支持的 Fabric 版本
var supportedVersions = await fabricInstaller.GetSupportedVersionsAsync("1.20.1");
foreach (var version in supportedVersions)
{
    Console.WriteLine($"版本: {version.Version}");
    Console.WriteLine($"类型: {version.Type}");
    Console.WriteLine($"下载链接: {version.DownloadUrl}");
}

// 验证 Fabric 安装
var validationResult = await fabricInstaller.ValidateAsync("1.20.1-fabric-0.14.24", @"C:\Games\.minecraft");
if (validationResult.IsValid)
    Console.WriteLine("Fabric 安装验证成功！");
else
    Console.WriteLine($"验证失败: {validationResult.ErrorMessage}");
```

## Quilt 安装器

### 使用方法

```csharp
using Qomicex.Core.Modules.Helpers.Installers;

// 创建 Quilt 安装器实例
var quiltInstaller = new QuiltInstaller((int)DownloadSource.Official, @"C:\Games\.minecraft");

try
{
    // 安装 Quilt
    var result = await quiltInstaller.InstallAsync(
        "1.20.1-quilt-0.18.10", // 版本 ID
        null, // 继承版本 JSON（可选）
        "1.20.1", // 游戏版本
        "0.18.10", // Quilt 版本
        null, // 额外参数 1
        null // 额外参数 2
    );

    if (result.IsSuccess)
    {
        Console.WriteLine("Quilt 安装成功！");
        Console.WriteLine($"安装路径: {result.InstallPath}");
    }
    else
    {
        Console.WriteLine($"安装失败: {result.ErrorMessage}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"安装过程中发生错误: {ex.Message}");
}
```

## LiteLoader 安装器

### 使用方法

```csharp
using Qomicex.Core.Modules.Helpers.Installers;

// 创建 LiteLoader 安装器实例
var liteLoaderInstaller = new LiteloaderInstaller((int)DownloadSource.Official, @"C:\Games\.minecraft");

try
{
    // 安装 LiteLoader
    var result = await liteLoaderInstaller.InstallAsync(
        "1.12.2-liteloader-1.12.2-SNAPSHOT", // 版本 ID
        null, // 继承版本 JSON（可选）
        "1.12.2", // 游戏版本
        null, // LiteLoader 版本（自动获取）
        null, // 额外参数 1
        null // 额外参数 2
    );

    if (result.IsSuccess)
    {
        Console.WriteLine("LiteLoader 安装成功！");
        Console.WriteLine($"安装路径: {result.InstallPath}");
    }
    else
    {
        Console.WriteLine($"安装失败: {result.ErrorMessage}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"安装过程中发生错误: {ex.Message}");
}
```

## OptiFine 安装器

### 使用方法

```csharp
using Qomicex.Core.Modules.Helpers.Installers;

// 创建 OptiFine 安装器实例
var optifineInstaller = new OptiFineInstaller((int)DownloadSource.Official, @"C:\Games\.minecraft");

try
{
    // 安装 OptiFine
    var result = await optifineInstaller.InstallAsync(
        "1.20.1-optifine-HD_U_I5", // 版本 ID
        null, // 继承版本 JSON（可选）
        "1.20.1", // 游戏版本
        "HD_U_I5", // OptiFine 版本
        null, // 额外参数 1
        null // 额外参数 2
    );

    if (result.IsSuccess)
    {
        Console.WriteLine("OptiFine 安装成功！");
        Console.WriteLine($"安装路径: {result.InstallPath}");
    }
    else
    {
        Console.WriteLine($"安装失败: {result.ErrorMessage}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"安装过程中发生错误: {ex.Message}");
}
```

## CurseForge 整合包安装器

### 使用方法

```csharp
using Qomicex.Core.Modules.Helpers.Installers;

// 创建 CurseForge 整合包安装器实例
var modpackInstaller = new CurseForgeModPackInstaller((int)DownloadSource.Official, @"C:\Games\.minecraft");

try
{
    // 安装 CurseForge 整合包
    var result = await modpackInstaller.InstallAsync(
        "my-modpack", // 版本 ID
        null, // 继承版本 JSON（可选）
        "curseforge-modpack-id", // CurseForge 整合包 ID
        "1.0.0", // 整合包版本
        null, // 额外参数 1
        null // 额外参数 2
    );

    if (result.IsSuccess)
    {
        Console.WriteLine("CurseForge 整合包安装成功！");
        Console.WriteLine($"安装路径: {result.InstallPath}");
    }
    else
    {
        Console.WriteLine($"安装失败: {result.ErrorMessage}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"安装过程中发生错误: {ex.Message}");
}
```

## 安装结果

所有的安装器都会返回一个统一的安装结果对象：

```csharp
public class InstallResult
{
    public bool IsSuccess { get; set; }
    public string InstallPath { get; set; }
    public string ErrorMessage { get; set; }
    public string Log { get; set; }
}
```

## 验证安装

在安装完成后，您可以使用 ValidateAsync 方法来验证安装是否成功：

```csharp
using Qomicex.Core.Modules.Helpers.Installers;

var installer = new FabricInstaller((int)DownloadSource.Official, @"C:\Games\.minecraft");

var validationResult = await installer.ValidateAsync("1.20.1-fabric-0.14.24", @"C:\Games\.minecraft");

if (validationResult.IsValid)
{
    Console.WriteLine("安装验证成功！");
}
else
{
    Console.WriteLine($"验证失败: {validationResult.ErrorMessage}");

    // 列出所有验证问题
    foreach (var issue in validationResult.Issues)
    {
        Console.WriteLine($"问题: {issue.Description} ({issue.Severity})");
    }
}
```

## 安装过程监控

您可以通过安装事件来监控安装过程：

```csharp
using Qomicex.Core.Modules.Helpers.Installers;

var installer = new ForgeInstaller((int)DownloadSource.Official, @"C:\Games\.minecraft");

// 安装进度事件
installer.ProgressChanged += (sender, args) =>
{
    Console.WriteLine($"安装进度: {args.ProgressPercentage}%");
    Console.WriteLine($"当前任务: {args.CurrentTask}");
    Console.WriteLine($"已下载: {args.DownloadedSize} / {args.TotalSize}");
};

// 下载完成事件
installer.DownloadCompleted += (sender, args) =>
{
    Console.WriteLine("下载完成！");
};

// 提取完成事件
installer.ExtractionCompleted += (sender, args) =>
{
    Console.WriteLine("文件提取完成！");
};

// 配置完成事件
installer.ConfigurationCompleted += (sender, args) =>
{
    Console.WriteLine("配置完成！");
};

try
{
    var result = await installer.InstallAsync(...);
}
catch (Exception ex)
{
    Console.WriteLine($"安装过程中发生错误: {ex.Message}");
}
```

## 安装优化

### 多线程下载

```csharp
using Qomicex.Core.Modules.Helpers.Installers;

// 配置下载选项
var downloadOptions = new DownloadOptions
{
    MaxConcurrentDownloads = 8, // 最大并发下载数
    ChunkSize = 4 * 1024 * 1024, // 分块大小
    RetryCount = 3, // 重试次数
    Timeout = TimeSpan.FromSeconds(30) // 超时时间
};

var installer = new ForgeInstaller((int)DownloadSource.Official, @"C:\Games\.minecraft", downloadOptions);
```

### 缓存配置

```csharp
using Qomicex.Core.Modules.Helpers.Installers;

// 配置缓存选项
var cacheOptions = new CacheOptions
{
    EnableCache = true, // 启用缓存
    CacheLocation = @"C:\Games\.minecraft\cache", // 缓存位置
    CacheDuration = TimeSpan.FromDays(7), // 缓存有效期
    MaxCacheSize = 10 * 1024 * 1024 * 1024 // 最大缓存大小（10GB）
};

var installer = new FabricInstaller((int)DownloadSource.Official, @"C:\Games\.minecraft", cacheOptions);
```

## 常见问题

### 安装失败

如果安装失败，可以检查以下几个方面：

1. 网络连接是否正常
2. 游戏目录是否有写入权限
3. 下载源是否可用
4. 磁盘空间是否充足
5. 安装文件是否完整

### 依赖检查失败

如果依赖检查失败，可以检查：

1. 是否缺少必要的依赖库
2. 依赖库的版本是否匹配
3. 依赖库是否已正确安装

### 配置文件错误

如果配置文件错误，可以检查：

1. 配置文件是否已正确生成
2. 配置文件中的路径是否正确
3. 配置文件是否有语法错误
