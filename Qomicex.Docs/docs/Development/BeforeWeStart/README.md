# 在我们开始之前

在我们正式开始使用 Qomicex.Core，您需要对您的项目属性做一下必要的检查和调整以满足 Qomicex.Core 的运行需要。

[[toc]]

## 运行时要求

您需要保证您项目的 .NET 框架至少运行在 .NET 6.0 及更高的版本当中。

目前受支持的 .NET 版本：
- .NET 6.0
- .NET 7.0
- .NET 8.0
- .NET 10.0（推荐）

::: warning
Qomicex.Core 已不再支持 .NET 5.0 及更早版本。
:::

## 项目属性

由于 Windows 系统机制，您需要在项目属性中关闭 **首选 32 位** 的生成选项。否则您在使用 Qomicex.Core 部分组件时会出现预料之外的结果。

您需要在 Visual Studio 中切换到项目的属性页面，并找到 **首选 32 位** 的勾选框，并将其取消勾选。

## 32 位系统支持

::: warning
Qomicex.Core 从项目立项开始就决定放弃对 32 位系统的全部支持，因为它已经过时了。
:::

## 开发环境要求

### Visual Studio

- 推荐使用 Visual Studio 2022 或更高版本
- 确保已安装 .NET 桌面开发工作负载
- 安装 .NET 8.0 或更高版本的 SDK

### Rider

- 推荐使用 Rider 2023 或更高版本
- 确保已安装 .NET 8.0 或更高版本的 SDK

### 其他开发工具

- .NET SDK 8.0 或更高版本
- Git 版本控制工具
- NuGet 包管理器

## 开发前准备

### 项目结构

建议您的项目结构如下：

```
MyMinecraftLauncher/
├── MyMinecraftLauncher.csproj
├── Program.cs
├── App.xaml
├── App.xaml.cs
├── Views/
│   ├── MainWindow.xaml
│   └── MainWindow.xaml.cs
└── ViewModels/
    └── MainWindowViewModel.cs
```

### 依赖项

在开始使用 Qomicex.Core 之前，您需要确保项目已经安装了以下 NuGet 包：

- `Qomicex.Core` - 主核心库
- `Newtonsoft.Json` - JSON 解析库（Qomicex.Core 依赖）
- `System.Net.Http` - HTTP 请求库（Qomicex.Core 依赖）

## 快速测试

在开始正式开发之前，您可以创建一个简单的测试项目来验证 Qomicex.Core 是否正常工作：

```csharp
using System;
using System.Threading.Tasks;
using Qomicex.Core.Modules.Helpers.Resources;

class Program
{
    static async Task Main(string[] args)
    {
        try
        {
            Console.WriteLine("正在测试 Qomicex.Core...");

            // 测试游戏资源助手
            var resourceHelper = new GameResourceHelper();
            Console.WriteLine("正在获取 Minecraft 版本列表...");

            var versions = await resourceHelper.GetMinecraftListAsync(1); // 使用官方源
            Console.WriteLine($"成功获取到 {versions.Count} 个 Minecraft 版本");

            if (versions.Count > 0)
            {
                var latestVersion = versions[0];
                Console.WriteLine($"最新版本: {latestVersion.Id}");
                Console.WriteLine($"类型: {latestVersion.Type}");
                Console.WriteLine($"发布时间: {latestVersion.ReleaseTime}");
            }

            Console.WriteLine("\nQomicex.Core 测试成功！");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"测试失败: {ex.Message}");
            if (ex.InnerException != null)
                Console.WriteLine($"内部错误: {ex.InnerException.Message}");
        }

        Console.WriteLine("\n按任意键退出...");
        Console.ReadKey();
    }
}
```

如果您能看到输出的 Minecraft 版本信息，说明 Qomicex.Core 已经正常工作了。

## 下一步

现在您已经准备好了开发环境，可以继续学习如何使用 Qomicex.Core 的其他功能：

- [安装并配置 Qomicex.Core](./../InstallationAndConfig/README.md)
- [验证模型](./../Authenticators/README.md)
- [安装器](./../Installers/README.md)
- [资源补全器](./../ResourceCompleter/README.md)
