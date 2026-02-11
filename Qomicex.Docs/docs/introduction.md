# Qomicex.Core 项目介绍

> 深入了解 Qomicex.Core 的设计理念、架构设计和核心概念。

---

## 项目背景

### 为什么创建 Qomicex.Core？

Minecraft 启动器的开发一直面临以下挑战：

1. **技术门槛高** - 需要理解 Minecraft 的复杂启动流程
2. **版本兼容性** - 不同版本的游戏使用不同的资源格式
3. **Mod 生态复杂** - 各种 Mod 加载器的安装逻辑各不相同
4. **跨平台需求** - 需要在多个操作系统上稳定运行

**Qomicex.Core** 应运而生，它是一个基于 .NET 10 开发的高性能、模块化、易于扩展的 Minecraft 启动核心。

---

## 设计理念

### 1. 简单至上 (Simplicity First)

> "复杂的系统应该建立在简单的抽象之上"

Qomicex.Core 的设计目标是让开发者能够在几分钟内开始编写代码，而不是需要阅读大量文档。

```csharp
// 搜索 Java - 只需要 3 行代码
var javaHelper = new JavaHelper();
var javaList = await javaHelper.SearchJavaAsync(new JavaSearchOptions());
```

### 2. 模块化设计 (Modular Design)

每个功能都被封装在独立的模块中，你可以：
- 只使用你需要的模块
- 轻松替换或扩展特定功能
- 独立测试每个组件

```
Qomicex.Core
├── DataModules          # 数据模型
├── Helpers              # 辅助工具
│   ├── JavaHelper       # Java 管理
│   ├── Installers       # Mod 加载器安装
│   ├── Resources        # 资源管理
│   └── LogAnalysis      # 日志分析
├── Launcher             # 游戏启动
└── ...
```

### 3. 类型安全 (Type Safety)

充分利用 .NET 10 的强类型系统，提供编译时检查，减少运行时错误。

```csharp
// 枚举类型确保参数安全
public enum JavaSearchMode
{
    Fast,       // 快速模式
    Thorough    // 彻底模式
}

// 不可变配置对象
public class JavaSearchOptions
{
    public JavaSearchMode SearchMode { get; set; }
    public bool CheckVersion { get; set; }
    public int TimeoutSeconds { get; set; }
}
```

### 4. 异步优先 (Async-First)

所有 I/O 操作都采用异步设计，避免阻塞主线程，提升应用响应性。

```csharp
// 异步方法命名约定
public async Task<List<JavaInfo>> SearchJavaAsync(JavaSearchOptions options)
public async Task<bool> DownloadFileAsync(string url, string destination)
public async Task<VersionManifest> GetVersionManifestAsync()
```

---

## 架构设计

### 整体架构

```
┌─────────────────────────────────────────────────────────────────┐
│                     你的应用程序                                 │
│         (WPF / Avalonia / WinForms / Console)                  │
└─────────────────────────────────────────────────────────────────┘
                                │
                                ▼
┌─────────────────────────────────────────────────────────────────┐
│                     Qomicex.Core                                 │
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│   ┌─────────────┐  ┌─────────────┐  ┌─────────────┐             │
│   │ DataModules │  │   Helpers   │  │  Launcher   │             │
│   │  (数据模型)  │  │  (工具类)   │  │  (启动器)   │             │
│   └─────────────┘  └──────┬──────┘  └─────────────┘             │
│                           │                                      │
│              ┌────────────┼────────────┐                        │
│              ▼            ▼            ▼                        │
│   ┌─────────────┐  ┌─────────────┐  ┌─────────────┐         │
│   │ JavaHelper  │  │ Installers  │  │ Resources   │         │
│   │ (Java管理)  │  │ (Mod加载器)  │  │ (资源管理)   │         │
│   └─────────────┘  └─────────────┘  └─────────────┘         │
│                                                         │
│   ┌─────────────┐  ┌─────────────┐  ┌─────────────┐         │
│   │   Account   │  │ LogAnalysis │  │  Expansion  │         │
│   │  (账户认证)  │  │  (日志分析)  │  │  (API扩展)   │         │
│   └─────────────┘  └─────────────┘  └─────────────┘         │
│                                                         │
└─────────────────────────────────────────────────────────┘
                                │
                                ▼
┌─────────────────────────────────────────────────────────────────┐
│                     外部服务/API                                 │
│  Minecraft API │ Microsoft API │ CurseForge │ Modrinth │ ...  │
└─────────────────────────────────────────────────────────────────┘
```

### 模块依赖关系

```
                    ┌──────────────────┐
                    │   Launcher       │
                    │   (游戏启动器)    │
                    └────────┬─────────┘
                             │ 依赖
         ┌───────────────────┼───────────────────┐
         ▼                   ▼                   ▼
┌──────────────────┐ ┌──────────────────┐ ┌──────────────────┐
│  DataModules     │ │  Installers      │ │  Account         │
│  (数据模型)       │ │  (Mod 加载器)     │ │  (账户认证)       │
└────────┬─────────┘ └────────┬─────────┘ └────────┬─────────┘
         │                    │                    │
         └────────────────────┼────────────────────┘
                            ▼
                   ┌──────────────────┐
                   │  Helpers         │
                   │  (辅助工具)       │
                   └────────┬─────────┘
                            │
         ┌──────────────────┼──────────────────┐
         ▼                  ▼                  ▼
┌──────────────────┐ ┌──────────────────┐ ┌──────────────────┐
│  JavaHelper      │ │  Resources       │ │  LogAnalysis     │
│  (Java 管理)      │ │  (资源管理)       │ │  (日志分析)       │
└──────────────────┘ └──────────────────┘ └──────────────────┘
```

---

## 核心概念

### 1. 资源 (Resources)

Minecraft 的运行需要各种资源文件：

- **游戏资源** - 游戏本体、版本 JSON 文件
- **库文件** - Java 库、Native 库
- **资源文件** - 语言文件、纹理、声音
- **Mod 文件** - 各种 Mod 加载器和 Mod

Qomicex.Core 提供了完整的资源管理功能，自动处理下载、验证和缓存。

### 2. 安装器 (Installers)

Mod 加载器的安装逻辑复杂且各不相同。Qomicex.Core 提供了统一的安装器接口：

```csharp
// 所有安装器都实现 IInstaller 接口
public interface IInstaller
{
    Task<InstallResult> InstallAsync(InstallOptions options);
    Task<bool> IsInstalledAsync(string versionId);
    Task<bool> UninstallAsync(string versionId);
}
```

支持的 Mod 加载器：
- **Forge** - 最成熟的 Mod 加载器
- **Fabric** - 轻量级 Mod 加载器
- **NeoForge** - Forge 的继任者
- **Quilt** - Fabric 的替代品
- **LiteLoader** - 轻量级客户端 Mod 加载器
- **OptiFine** - 高清修复和优化

### 3. 认证系统 (Account)

Minecraft 支持多种账户类型：

```
┌─────────────────────────────────────────────────────────┐
│                   账户类型                               │
├─────────────────────────────────────────────────────────┤
│                                                          │
│  ┌─────────────────┐    ┌─────────────────┐            │
│  │ Microsoft 账户  │    │  离线账户        │            │
│  │ (正版账户)      │    │  (无需登录)      │            │
│  └────────┬────────┘    └────────┬────────┘            │
│           │                       │                    │
│           │              ┌────────┴────────┐            │
│           │              │  Yggdrasil      │            │
│           │              │  (第三方认证)    │            │
│           │              └─────────────────┘            │
│           │                                             │
│           ▼                                             │
│    Microsoft API ──► 获取 Token ──► 获取 Minecraft 档案 │
│                                                          │
└─────────────────────────────────────────────────────────┘
```

### 4. 日志分析 (LogAnalysis)

游戏崩溃时，分析日志是定位问题的关键。Qomicex.Core 的智能日志分析系统可以：

- 自动解析崩溃报告
- 识别常见问题（内存不足、Mod 冲突、Java 版本不兼容等）
- 提供针对性的解决方案
- 支持自定义分析规则

---

## 下一步

现在你已经了解了 Qomicex.Core 的基本概念，可以继续学习：

1. [数据模块详解](DataModules/README.md) - 了解核心数据模型
2. [辅助工具详解](Helpers/README.md) - 掌握各种工具类的用法
3. [安装器详解](Installers/README.md) - 学习如何安装 Mod 加载器

准备好开始构建你的启动器了吗？让我们一起开始吧！
