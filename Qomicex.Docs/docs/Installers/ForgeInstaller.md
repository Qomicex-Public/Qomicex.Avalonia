# Forge 安装器 (ForgeInstaller)

> 用于安装 Minecraft Forge Mod 加载器的安装器。

---

## 概述

`ForgeInstaller` 是 Qomicex.Core 提供的 Forge Mod 加载器安装器。它支持从 Minecraft 1.6.4 到最新版本的全系列 Forge 安装，能够自动处理不同版本的安装逻辑、库文件下载、处理器执行等复杂流程。

### 支持的版本

| 版本范围 | 安装方式 | 说明 |
|---------|---------|------|
| 1.17+ | 新版安装器 | 使用新版的 install_profile.json |
| 1.13 - 1.16.5 | 过渡版安装器 | 混合新旧格式 |
| 1.6.4 - 1.12.2 | 旧版安装器 | 使用旧版安装格式（自动降级处理） |

---

## 命名空间

```csharp
using Qomicex.Core.Modules.Helpers.Installers;
```

---

## 构造函数

```csharp
public ForgeInstaller(int sourceId, string gameDir, string gameVersion)
```

**参数：**
| 参数名 | 类型 | 说明 |
|--------|------|------|
| `sourceId` | `int` | 下载源（0=官方，1=BMCLAPI） |
| `gameDir` | `string` | 游戏目录（.minecraft 文件夹路径） |
| `gameVersion` | `string` | 基础 Minecraft 版本（如 "1.20.1"） |

**示例：**
```csharp
var installer = new ForgeInstaller(
    sourceId: 1,  // 使用 BMCLAPI 加速
    gameDir: @"C:\Minecraft\.minecraft",
    gameVersion: "1.20.1"
);
```

---

## 主要方法

### InstallAsync

异步安装 Forge。

```csharp
public async void InstallAsync(
    string versionId,
    string inheritsFromJson,
    string? javaPath,
    string? forgeInstallerPath,
    string? para3,
    string? para4
)
```

**参数：**
| 参数名 | 类型 | 说明 |
|--------|------|------|
| `versionId` | `string` | 生成的版本 ID（如 "1.20.1-forge-47.0.0"） |
| `inheritsFromJson` | `string` | 继承自的原版版本 JSON 内容（可为空） |
| `javaPath` | `string?` | Java 可执行文件路径（第1参数） |
| `forgeInstallerPath` | `string?` | Forge 安装器 jar 文件路径（第2参数） |
| `para3` | `string?` | 保留参数（未使用） |
| `para4` | `string?` | 保留参数（未使用） |

**完整安装示例：**
```csharp
var installer = new ForgeInstaller(1, @"C:\Minecraft\.minecraft", "1.20.1");

// 执行安装
installer.InstallAsync(
    versionId: "1.20.1-forge-47.0.0",
    inheritsFromJson: null,  // 可选：原版版本 JSON
    javaPath: @"C:\Program Files\Java\jdk-17\bin\java.exe",
    forgeInstallerPath: @"C:\Downloads\forge-1.20.1-47.0.0-installer.jar",
    para3: null,
    para4: null
);
```

---

### IsLegacyForgeInstaller

检查是否是旧版 Forge 安装器（1.12.2 及以下版本）。

```csharp
public bool IsLegacyForgeInstaller(string forgeInstallerPath)
```

**参数：**
| 参数名 | 类型 | 说明 |
|--------|------|------|
| `forgeInstallerPath` | `string` | Forge 安装器 jar 文件路径 |

**返回值：** `bool` - 是否是旧版安装器

---

### GetMissForgeLibraries

获取缺失的 Forge 库文件列表。

```csharp
public List<LocalResourceHelper.MissFileData> GetMissForgeLibraries(
    string forgeInstallerPath,
    string versionId
)
```

**参数：**
| 参数名 | 类型 | 说明 |
|--------|------|------|
| `forgeInstallerPath` | `string` | Forge 安装器 jar 文件路径 |
| `versionId` | `string` | 版本 ID |

**返回值：** `List<LocalResourceHelper.MissFileData>` - 缺失的库文件列表

---

## 安装流程详解

### 新版 Forge 安装流程（1.13+）

```
1. 读取安装器
   ├── 解压 version.json
   ├── 解压 install_profile.json
   └── 解压 client.lzma

2. 生成版本配置
   ├── 修改 version.json 的 id 和 inheritsFrom
   ├── 合并原版版本 JSON（如果有）
   └── 写出版本 JSON 文件

3. 解压客户端 LZMA
   └── 写出 client.lzma 到 libraries

4. 解压 Forge 主 Jar
   └── 写出到 libraries/maven 路径

5. 下载缺失的库文件
   ├── 解析 install_profile.json 的 libraries
   └── 下载缺失的 jar 到 libraries

6. 执行 Processor 后处理
   ├── 解析 install_profile.json 的 processors
   ├── 下载 processor 所需的工具
   └── 执行每个 processor（包括客户端处理）

7. 完成安装
```

### 旧版 Forge 安装流程（1.12.2-）

旧版 Forge 使用不同的安装格式，主要区别：
- 使用 `install.py` 或 `forge-installer.jar` 直接安装
- 不依赖复杂的 processor 系统
- 直接复制库文件和修改 JSON

---

## 完整安装示例

### 完整安装流程示例

```csharp
using Qomicex.Core.Modules.Helpers.Installers;
using Qomicex.Core.Modules.Helpers.Resources;
using System.Diagnostics;

public async Task InstallForgeExample()
{
    // 1. 配置参数
    string gameDir = @"C:\Minecraft\.minecraft";
    string gameVersion = "1.20.1";
    string forgeVersion = "47.0.0";
    string javaPath = @"C:\Program Files\Java\jdk-17\bin\java.exe";

    // 2. 下载 Forge 安装器（需要先获取下载地址）
    var modLoaderHelper = new ModLoaderResourceHelper(1);
    var forgeVersions = await modLoaderHelper.GetForgeVersions(gameVersion);
    var targetForge = forgeVersions.FirstOrDefault(v => v.Version == forgeVersion);

    if (targetForge == null)
    {
        throw new Exception($"未找到 Forge {forgeVersion} 版本");
    }

    // 3. 下载安装器
    string installerPath = Path.Combine(Path.GetTempPath(), $"forge-{gameVersion}-{forgeVersion}-installer.jar");
    using (var http = new HttpClient())
    {
        var data = await http.GetByteArrayAsync(targetForge.DownloadUrl);
        await File.WriteAllBytesAsync(installerPath, data);
    }
    Console.WriteLine($"Forge 安装器已下载到: {installerPath}");

    // 4. 创建安装器实例
    var installer = new ForgeInstaller(
        sourceId: 1,  // BMCLAPI
        gameDir: gameDir,
        gameVersion: gameVersion
    );

    // 5. 检查是否是旧版安装器
    bool isLegacy = installer.IsLegacyForgeInstaller(installerPath);
    Console.WriteLine($"Forge 版本类型: {(isLegacy ? "旧版 (<= 1.12.2)" : "新版 (>= 1.13)")}");

    // 6. 执行安装
    string versionId = $"{gameVersion}-forge-{forgeVersion}";

    try
    {
        Console.WriteLine("开始安装 Forge...");
        installer.InstallAsync(
            versionId: versionId,
            inheritsFromJson: null,
            javaPath: javaPath,
            forgeInstallerPath: installerPath,
            para3: null,
            para4: null
        );

        // 注意：InstallAsync 是 void 方法，实际安装是异步执行的
        // 等待一段时间让安装完成（实际应用中应该使用事件或回调）
        Console.WriteLine("Forge 安装已启动，请等待安装完成...");

        // 检查安装结果
        string versionJsonPath = Path.Combine(gameDir, "versions", versionId, $"{versionId}.json");
        int waitTime = 0;
        while (!File.Exists(versionJsonPath) && waitTime < 120)  // 最多等待120秒
        {
            await Task.Delay(1000);
            waitTime++;
            Console.WriteLine($"等待安装完成... ({waitTime}s)");
        }

        if (File.Exists(versionJsonPath))
        {
            Console.WriteLine($"✓ Forge 安装成功！");
            Console.WriteLine($"  版本: {versionId}");
            Console.WriteLine($"  路径: {versionJsonPath}");
        }
        else
        {
            Console.WriteLine($"✗ Forge 安装可能失败，未找到版本文件");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"✗ Forge 安装失败: {ex.Message}");
        Console.WriteLine($"详细错误: {ex.StackTrace}");
    }
    finally
    {
        // 清理临时文件
        if (File.Exists(installerPath))
        {
            File.Delete(installerPath);
            Console.WriteLine($"已清理临时安装器文件");
        }
    }
}
```

---

## 注意事项

### 1. 安装器来源

- 请确保从官方或可信来源下载 Forge 安装器
- 验证安装器的 SHA1 哈希值（如果可用）

### 2. Java 版本

- 不同 Minecraft 版本需要不同的 Java 版本
- 1.17+ 需要 Java 17+
- 1.16.5 及以下通常需要 Java 8

### 3. 网络问题

- 安装过程需要下载大量库文件
- 建议使用国内镜像源（如 BMCLAPI）加速下载
- 如果下载失败，可以重试或手动下载缺失的库文件

### 4. 旧版安装器

- 1.12.2 及以下的 Forge 使用旧版安装格式
- `IsLegacyForgeInstaller` 方法可以检测安装器类型
- 旧版安装流程相对简单，不需要执行 Processor
