# 快速开始

欢迎来到 Qomicex.Core 的快速入门指南！本指南将帮助你在 15 分钟内开始使用这个强大的 Minecraft 启动核心。

---

## 环境要求

在开始之前，请确保你的开发环境满足以下条件：

### 必需条件

| 组件 | 版本 | 说明 |
|------|------|------|
| .NET SDK | 10.0 或更高 | [下载 .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) |
| IDE | 任意 | 推荐使用 Visual Studio 2022 或 VS Code |
| 操作系统 | Windows/Linux/macOS | 全平台支持 |

### 验证环境

打开终端，运行以下命令验证环境：

```bash
# 检查 .NET 版本
dotnet --version

# 应该输出类似 10.0.x 的版本号
```

---

## 创建第一个项目

### 步骤 1: 创建新项目

```bash
# 创建新的控制台应用
dotnet new console -n MyFirstLauncher
cd MyFirstLauncher
```

### 步骤 2: 添加 Qomicex.Core 包

```bash
# 添加 Qomicex.Core 包引用
dotnet add package Qomicex.Core

# 同时添加 Newtonsoft.Json（Qomicex.Core 的依赖）
dotnet add package Newtonsoft.Json
```

### 步骤 3: 编写代码

打开 `Program.cs`，替换为以下代码：

```csharp
using System;
using System.Linq;
using System.Threading.Tasks;
using Qomicex.Core.Modules.Helpers;
using Qomicex.Core.Modules.Helpers.Resources;
using Qomicex.Core.DataModules;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("=== Qomicex.Core 快速入门示例 ===\n");

        // 1. 搜索系统中的 Java
        Console.WriteLine("[步骤 1] 搜索系统中的 Java...");
        var javaOptions = new JavaHelper.JavaSearchOptions
        {
            Mode = JavaHelper.JavaSearchMode.Fast,
            IncludeJRE = true,
            IncludeJDK = true
        };
        var javaList = JavaHelper.SearchJava(javaOptions);

        Console.WriteLine($"✓ 找到 {javaList.Count} 个 Java 安装");
        foreach (var java in javaList.Take(3))
        {
            Console.WriteLine($"  - {java.Path} (版本: {java.Version})");
        }

        // 2. 获取可用的 Minecraft 版本列表
        Console.WriteLine("\n[步骤 2] 获取 Minecraft 版本列表...");
        var gameResourceHelper = new GameResourceHelper();
        var versionList = await gameResourceHelper.GetMinecraftListAsync(1);

        Console.WriteLine($"✓ 获取到 {versionList.Count} 个版本");
        var latestRelease = versionList.FirstOrDefault(v => v.Type == "release");
        var latestSnapshot = versionList.FirstOrDefault(v => v.Type == "snapshot");
        if (latestRelease != null)
            Console.WriteLine($"  最新正式版: {latestRelease.Id}");
        if (latestSnapshot != null)
            Console.WriteLine($"  最新快照版: {latestSnapshot.Id}");

        // 显示最近的 5 个版本
        Console.WriteLine("\n  最近的 5 个版本:");
        foreach (var version in versionList.Take(5))
        {
            Console.WriteLine($"    - {version.Id} ({version.Type})");
        }

        // 3. 获取 Mod 加载器版本信息
        Console.WriteLine("\n[步骤 3] 获取 Mod 加载器版本信息...");
        var modLoaderHelper = new ModLoaderResourceHelper();

        // 获取 Forge 版本列表
        var forgeVersions = await modLoaderHelper.GetForgeVersions("1.20.1");
        Console.WriteLine($"✓ Forge (1.20.1): {forgeVersions.Count} 个版本");
        if (forgeVersions.Any())
        {
            var latestForge = forgeVersions.FirstOrDefault(v => v.IsRecommended) ?? forgeVersions.First();
            Console.WriteLine($"  推荐版本: {latestForge.Version}");
        }

        // 获取 Fabric 版本列表
        var fabricVersions = await modLoaderHelper.GetFabricVersions("1.20.1");
        Console.WriteLine($"✓ Fabric (1.20.1): {fabricVersions.Count} 个版本");
        if (fabricVersions.Any())
        {
            Console.WriteLine($"  最新版本: {fabricVersions.First().Version}");
        }

        Console.WriteLine("\n=== 示例运行完成 ===");
        Console.WriteLine("\n接下来你可以:");
        Console.WriteLine("1. 查看完整文档: docs/DataModules/README.md");
        Console.WriteLine("2. 探索更多示例: docs/Installers/README.md");
        Console.WriteLine("3. 加入社区讨论: GitHub Issues");
    }
}
```

### 步骤 4: 运行项目

```bash
dotnet run
```

你应该会看到类似以下的输出：

```
=== Qomicex.Core 快速入门示例 ===

[步骤 1] 搜索系统中的 Java...
✓ 找到 3 个 Java 安装
  - C:\Program Files\Java\jdk-17\bin\java.exe (版本: 17.0.2)
  - C:\Program Files\Java\jdk-21\bin\java.exe (版本: 21.0.1)
  - C:\Users\YourName\.jdks\openjdk-17.0.2\bin\java.exe (版本: 17.0.2)

[步骤 2] 获取 Minecraft 版本列表...
✓ 获取到 800+ 个版本
  最新正式版: 1.21.4
  最新快照版: 25w03a
...
```

---

## 下一步

恭喜！你已经成功运行了第一个 Qomicex.Core 示例。现在你可以：

### 1. 深入学习核心模块

- [数据模块详解](DataModules/README.md) - 了解核心数据模型
- [辅助工具详解](Helpers/README.md) - 掌握各种工具类
- [安装器详解](Installers/README.md) - 学习 Mod 加载器安装

### 2. 探索高级功能

- [日志分析系统](LogAnalysis/README.md) - 智能分析崩溃日志
- [资源扩展 API](Expansion/README.md) - 集成 CurseForge/Modrinth
- [账户认证](Account/README.md) - 多类型账户支持

---

## 常见问题

### Q1: 运行示例时出现 "找不到 Java"？

确保你的系统已安装 Java，并且 `java` 命令在 PATH 环境变量中。你可以在终端运行 `java -version` 验证。

### Q2: 如何获取最新版本？

```bash
# 更新到最新版本
dotnet add package Qomicex.Core --version latest
```

### Q3: 支持哪些操作系统？

Qomicex.Core 支持 Windows 7+、Linux (主要发行版)、macOS 10.14+。

---

## 获取帮助

- 📖 [完整文档](https://docs.qomicex.io)
- 🐛 [GitHub Issues](https://github.com/qomicex/core/issues)

---

**准备好开始了吗？** 选择左侧导航栏的任意模块，开始你的 Qomicex.Core 之旅！
