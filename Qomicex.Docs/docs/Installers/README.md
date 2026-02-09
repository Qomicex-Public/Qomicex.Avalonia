# 安装器

## 功能概述
Qomicex.Core 提供了多种 Minecraft 模组加载器的安装器，包括 Forge、Fabric、Quilt、LiteLoader 和 OptiFine。所有安装器都实现了 IInstaller 接口。

## 使用示例

### 安装 Fabric

```csharp
using Qomicex.Core.Modules.Helpers.Installers;

// 创建 Fabric 安装器实例
var fabricInstaller = new FabricInstaller((int)InstallerBase.DownloadSource.Official, @"C:\Game\.minecraft");

// 安装 Fabric 到指定版本
string versionId = "1.20.1-fabric-0.14.24";
string fabricVersion = "0.14.24";
string gameVersion = "1.20.1";

try
{
    fabricInstaller.InstallAsync(versionId, null, fabricVersion, gameVersion, null, null);
    Console.WriteLine("Fabric 安装成功！");
}
catch (Exception ex)
{
    Console.WriteLine($"Fabric 安装失败: {ex.Message}");
}
```

### 安装 Forge

```csharp
using Qomicex.Core.Modules.Helpers.Installers;

// 创建 Forge 安装器实例
var forgeInstaller = new ForgeInstaller((int)InstallerBase.DownloadSource.Official, @"C:\Game\.minecraft");

// 安装 Forge 到指定版本
string versionId = "1.20.1-forge-47.1.3";
string forgeVersion = "47.1.3";
string gameVersion = "1.20.1";
string installerPath = @"C:\Downloads\forge-1.20.1-47.1.3-installer.jar";

try
{
    forgeInstaller.InstallAsync(versionId, null, forgeVersion, gameVersion, installerPath, null);
    Console.WriteLine("Forge 安装成功！");
}
catch (Exception ex)
{
    Console.WriteLine($"Forge 安装失败: {ex.Message}");
}
```

### 安装 Quilt

```csharp
using Qomicex.Core.Modules.Helpers.Installers;

// 创建 Quilt 安装器实例
var quiltInstaller = new QuiltInstaller((int)InstallerBase.DownloadSource.Official, @"C:\Game\.minecraft");

// 安装 Quilt 到指定版本
string versionId = "1.20.1-quilt-0.18.10";
string quiltVersion = "0.18.10";
string gameVersion = "1.20.1";

try
{
    quiltInstaller.InstallAsync(versionId, null, quiltVersion, gameVersion, null, null);
    Console.WriteLine("Quilt 安装成功！");
}
catch (Exception ex)
{
    Console.WriteLine($"Quilt 安装失败: {ex.Message}");
}
```
