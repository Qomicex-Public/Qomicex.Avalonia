# 资源补全器

在 Qomicex.Core 中，我们为开发者提供了用于补全 Minecraft 核心资源文件的补全器。这些资源包括：游戏音频、材质、贴图、语言文件、启动所必须的库文件等。

[[toc]]

## 资源补全器概述

资源补全器是 Qomicex.Core 提供的一个核心功能，它负责下载和管理 Minecraft 游戏所需的各种资源文件。资源补全器会根据游戏版本和 Mod 加载器类型自动判断需要下载哪些资源文件。

## 使用方法

### 基本用法

```csharp
using Qomicex.Core.Modules.Helpers.Resources;

// 创建资源补全器实例
var completer = new ResourceCompleter(@"C:\Games\.minecraft");

try
{
    // 补全资源
    var result = await completer.CompleteResourcesAsync("1.20.1");

    if (result.IsSuccess)
    {
        Console.WriteLine("资源补全成功！");
        Console.WriteLine($"下载资源数: {result.DownloadedResources.Count}");
        Console.WriteLine($"总大小: {result.TotalSize}");
    }
    else
    {
        Console.WriteLine($"资源补全失败: {result.ErrorMessage}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"资源补全过程中发生错误: {ex.Message}");
}
```

### 高级用法

```csharp
using Qomicex.Core.Modules.Helpers.Resources;

// 创建资源补全器实例
var completer = new ResourceCompleter(@"C:\Games\.minecraft");

// 配置补全选项
var options = new ResourceCompleteOptions
{
    SourceType = DownloadSource.Official, // 下载源类型
    DownloadProgressChanged = (sender, args) =>
    {
        Console.WriteLine($"下载进度: {args.ProgressPercentage}%");
        Console.WriteLine($"已下载: {args.DownloadedSize} / {args.TotalSize}");
    },
    ExtractionProgressChanged = (sender, args) =>
    {
        Console.WriteLine($"提取进度: {args.ProgressPercentage}%");
        Console.WriteLine($"当前文件: {args.CurrentFile}");
    }
};

try
{
    // 补全资源
    var result = await completer.CompleteResourcesAsync("1.20.1", options);

    if (result.IsSuccess)
    {
        Console.WriteLine("资源补全成功！");
        Console.WriteLine($"下载资源数: {result.DownloadedResources.Count}");
        Console.WriteLine($"总大小: {result.TotalSize}");
    }
    else
    {
        Console.WriteLine($"资源补全失败: {result.ErrorMessage}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"资源补全过程中发生错误: {ex.Message}");
}
```

## 资源补全结果

资源补全器会返回一个详细的补全结果对象：

```csharp
public class ResourceCompleteResult
{
    public bool IsSuccess { get; set; }
    public List<string> DownloadedResources { get; set; }
    public List<string> ExtractedFiles { get; set; }
    public long TotalSize { get; set; }
    public string ErrorMessage { get; set; }
}
```

## 资源类型

### 游戏核心资源

```csharp
using Qomicex.Core.Modules.Helpers.Resources;

var completer = new ResourceCompleter(@"C:\Games\.minecraft");

// 补全游戏核心资源
var result = await completer.CompleteCoreResourcesAsync("1.20.1");
```

### 材质资源

```csharp
using Qomicex.Core.Modules.Helpers.Resources;

var completer = new ResourceCompleter(@"C:\Games\.minecraft");

// 补全材质资源
var result = await completer.CompleteAssetResourcesAsync("1.20.1");
```

### 库文件资源

```csharp
using Qomicex.Core.Modules.Helpers.Resources;

var completer = new ResourceCompleter(@"C:\Games\.minecraft");

// 补全库文件资源
var result = await completer.CompleteLibraryResourcesAsync("1.20.1");
```

### 语言文件资源

```csharp
using Qomicex.Core.Modules.Helpers.Resources;

var completer = new ResourceCompleter(@"C:\Games\.minecraft");

// 补全语言文件资源
var result = await completer.CompleteLanguageResourcesAsync("1.20.1", "zh_cn");
```

## 资源验证

您可以使用资源验证功能来检查已下载的资源是否完整：

```csharp
using Qomicex.Core.Modules.Helpers.Resources;

var completer = new ResourceCompleter(@"C:\Games\.minecraft");

// 验证资源
var validationResult = await completer.ValidateResourcesAsync("1.20.1");

if (validationResult.IsValid)
{
    Console.WriteLine("资源验证成功！");
}
else
{
    Console.WriteLine($"资源验证失败: {validationResult.ErrorMessage}");

    // 列出所有验证问题
    foreach (var issue in validationResult.Issues)
    {
        Console.WriteLine($"问题: {issue.Description} ({issue.Severity})");
    }
}
```

## 资源下载选项

### 下载源配置

```csharp
using Qomicex.Core.Modules.Helpers.Resources;

// 使用 BMCLAPI 下载源
var options = new ResourceCompleteOptions
{
    SourceType = DownloadSource.Bmclapi
};

var completer = new ResourceCompleter(@"C:\Games\.minecraft");
var result = await completer.CompleteResourcesAsync("1.20.1", options);
```

### 下载进度监控

```csharp
using Qomicex.Core.Modules.Helpers.Resources;

var options = new ResourceCompleteOptions
{
    DownloadProgressChanged = (sender, args) =>
    {
        Console.WriteLine($"文件: {args.FileName}");
        Console.WriteLine($"进度: {args.ProgressPercentage}%");
        Console.WriteLine($"速度: {args.DownloadSpeed} KB/s");
        Console.WriteLine($"已下载: {args.DownloadedSize} / {args.TotalSize}");
    }
};

var completer = new ResourceCompleter(@"C:\Games\.minecraft");
var result = await completer.CompleteResourcesAsync("1.20.1", options);
```

### 文件提取进度监控

```csharp
using Qomicex.Core.Modules.Helpers.Resources;

var options = new ResourceCompleteOptions
{
    ExtractionProgressChanged = (sender, args) =>
    {
        Console.WriteLine($"文件: {args.CurrentFile}");
        Console.WriteLine($"进度: {args.ProgressPercentage}%");
        Console.WriteLine($"提取文件数: {args.ExtractedFiles} / {args.TotalFiles}");
    }
};

var completer = new ResourceCompleter(@"C:\Games\.minecraft");
var result = await completer.CompleteResourcesAsync("1.20.1", options);
```

## 资源缓存

### 启用资源缓存

```csharp
using Qomicex.Core.Modules.Helpers.Resources;

var options = new ResourceCompleteOptions
{
    EnableCache = true,
    CacheLocation = @"C:\Games\.minecraft\cache",
    CacheDuration = TimeSpan.FromDays(7)
};

var completer = new ResourceCompleter(@"C:\Games\.minecraft");
var result = await completer.CompleteResourcesAsync("1.20.1", options);
```

### 清除资源缓存

```csharp
using Qomicex.Core.Modules.Helpers.Resources;

var completer = new ResourceCompleter(@"C:\Games\.minecraft");

// 清除所有缓存
await completer.ClearCacheAsync();

// 清除特定版本的缓存
await completer.ClearCacheAsync("1.20.1");
```

## 资源修复

如果资源文件损坏或缺失，您可以使用资源修复功能：

```csharp
using Qomicex.Core.Modules.Helpers.Resources;

var completer = new ResourceCompleter(@"C:\Games\.minecraft");

// 修复资源
var repairResult = await completer.RepairResourcesAsync("1.20.1");

if (repairResult.IsSuccess)
{
    Console.WriteLine("资源修复成功！");
    Console.WriteLine($"修复资源数: {repairResult.RepairedResources.Count}");
}
else
{
    Console.WriteLine($"资源修复失败: {repairResult.ErrorMessage}");
}
```

## 资源检查

### 检查资源完整性

```csharp
using Qomicex.Core.Modules.Helpers.Resources;

var completer = new ResourceCompleter(@"C:\Games\.minecraft");

// 检查资源完整性
var checkResult = await completer.CheckResourceIntegrityAsync("1.20.1");

if (checkResult.IsComplete)
{
    Console.WriteLine("所有资源文件完整！");
}
else
{
    Console.WriteLine($"缺少以下资源文件: {string.Join(", ", checkResult.MissingResources)}");
}
```

### 检查资源更新

```csharp
using Qomicex.Core.Modules.Helpers.Resources;

var completer = new ResourceCompleter(@"C:\Games\.minecraft");

// 检查资源更新
var updateResult = await completer.CheckResourceUpdatesAsync("1.20.1");

if (updateResult.HasUpdates)
{
    Console.WriteLine($"有 {updateResult.UpdateCount} 个资源文件需要更新");

    // 更新资源
    var result = await completer.UpdateResourcesAsync("1.20.1");

    if (result.IsSuccess)
        Console.WriteLine("资源更新成功！");
}
else
{
    Console.WriteLine("资源已经是最新版本！");
}
```

## 资源管理

### 获取资源信息

```csharp
using Qomicex.Core.Modules.Helpers.Resources;

var completer = new ResourceCompleter(@"C:\Games\.minecraft");

// 获取资源信息
var resourceInfo = await completer.GetResourceInfoAsync("1.20.1");

Console.WriteLine($"资源版本: {resourceInfo.Version}");
Console.WriteLine($"资源类型: {resourceInfo.Type}");
Console.WriteLine($"资源大小: {resourceInfo.Size}");
Console.WriteLine($"资源数量: {resourceInfo.Count}");
```

### 导出资源

```csharp
using Qomicex.Core.Modules.Helpers.Resources;

var completer = new ResourceCompleter(@"C:\Games\.minecraft");

// 导出资源
var exportResult = await completer.ExportResourcesAsync("1.20.1", @"C:\Temp\MinecraftResources");

if (exportResult.IsSuccess)
{
    Console.WriteLine($"资源导出成功！导出路径: {exportResult.ExportPath}");
}
else
{
    Console.WriteLine($"资源导出失败: {exportResult.ErrorMessage}");
}
```

### 导入资源

```csharp
using Qomicex.Core.Modules.Helpers.Resources;

var completer = new ResourceCompleter(@"C:\Games\.minecraft");

// 导入资源
var importResult = await completer.ImportResourcesAsync("1.20.1", @"C:\Temp\MinecraftResources");

if (importResult.IsSuccess)
{
    Console.WriteLine($"资源导入成功！导入资源数: {importResult.ImportedResources.Count}");
}
else
{
    Console.WriteLine($"资源导入失败: {importResult.ErrorMessage}");
}
```

## 常见问题

### 资源下载失败

如果资源下载失败，可以检查以下几个方面：

1. 网络连接是否正常
2. 下载源是否可用
3. 磁盘空间是否充足
4. 游戏目录是否有写入权限
5. 防火墙是否阻止了下载请求

### 资源验证失败

如果资源验证失败，可以检查：

1. 资源文件是否被病毒扫描程序损坏
2. 磁盘是否有坏道
3. 文件权限是否正确
4. 是否有其他程序正在使用该文件

### 资源提取失败

如果资源提取失败，可以检查：

1. 归档文件是否完整
2. 归档文件是否被加密
3. 磁盘空间是否充足
4. 磁盘是否有坏道

### 资源不完整

如果资源不完整，可以尝试：

1. 重新补全资源
2. 使用修复功能
3. 检查网络连接
4. 检查磁盘空间
