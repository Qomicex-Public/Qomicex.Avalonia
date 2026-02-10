# Qomicex.Core

## .NET 10 开发的 Minecraft 游戏启动核心

[![.NET](https://img.shields.io/badge/.NET-10.0-purple)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/license-MIT-blue)](LICENSE)

---

## 什么是 Qomicex.Core？

**Qomicex.Core** 是一个为 Minecraft 游戏启动器开发的高性能 .NET 核心库。无论你是想开发自己的启动器，还是扩展现有功能，Qomicex.Core 都能为你提供坚实的基础。

### 核心特性

| 特性 | 说明 |
|------|------|
| **多版本支持** | 支持 Minecraft 从旧版到最新版的所有版本 |
| **Mod 加载器** | 完整支持 Forge、Fabric、NeoForge、Quilt、LiteLoader、OptiFine 等 |
| **账户认证** | 支持 Microsoft 账户、离线账户、Yggdrasil 第三方认证 |
| **资源管理** | 智能下载和管理游戏资源、库文件、Mod 等资源 |
| **日志分析** | 智能分析崩溃日志，自动诊断问题和提供解决方案 |
| **跨平台** | 支持 Windows、Linux、macOS |

---

## 快速开始

### 安装

```bash
# 通过 NuGet 安装
dotnet add package Qomicex.Core
```

### 第一个示例

```csharp
using Qomicex.Core.Modules.Helpers;
using Qomicex.Core.Modules.Helpers.Resources;

// 创建 Java 助手
var javaHelper = new JavaHelper();

// 搜索系统中的 Java
var javaList = await javaHelper.SearchJavaAsync(new JavaSearchOptions
{
    SearchMode = JavaSearchMode.Fast,
    CheckVersion = true
});

Console.WriteLine($"找到 {javaList.Count} 个 Java 安装");
```

---

## 文档导航

### 入门指南
- [快速开始](docs/getting-started.md) - 环境配置和第一个项目
- [项目介绍](docs/introduction.md) - 架构设计和核心概念

### 核心模块
- [数据模块](docs/DataModules/) - 核心数据模型
- [辅助工具](docs/Helpers/) - 通用工具类
- [账户认证](docs/Account/) - 认证系统
- [安装器](docs/Installers/) - Mod 加载器安装
- [资源管理](docs/Resources/) - 资源管理
- [扩展资源](docs/Expansion/) - CurseForge/Modrinth API
- [日志分析](docs/LogAnalysis/) - 崩溃日志分析
- [游戏启动](docs/Launcher/) - 游戏启动器

### API 参考
- [完整 API 文档](api/) - 自动生成的 API 文档

---

## 示例项目

查看我们的示例项目，了解如何在实际项目中使用 Qomicex.Core：

- [基础启动器](https://github.com/example/basic-launcher)
- [带 Mod 支持的启动器](https://github.com/example/modded-launcher)

---

## 贡献

我们欢迎社区贡献！请查看 [贡献指南](CONTRIBUTING.md) 了解如何参与项目。

---

## 许可证

Qomicex.Core 使用 [MIT 许可证](LICENSE) 开源。

---

## 支持

- 📧 邮箱: support@qomicex.io
- 💬 Discord: [加入我们的 Discord](https://discord.gg/qomicex)
- 🐛 问题反馈: [GitHub Issues](https://github.com/yourusername/qomicex/issues)

---

<p align="center">Made with ❤️ for Minecraft players</p>
