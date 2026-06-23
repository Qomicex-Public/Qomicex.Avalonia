# Qomicex.Avalonia 项目审查报告

> 生成日期：2026-06-23 | 审查范围：Downloader / Core / PluginSDK / Launcher 四个项目

---

## 项目依赖关系

```
Qomicex.Downloader (独立，无外部依赖)
    ↑
Qomicex.Core (引用 Downloader，依赖 Newtonsoft.Json + SkiaSharp)
    ↑
Qomicex.PluginSDK (引用 Core，依赖 Avalonia)
    ↑
Qomicex.Launcher (WinExe，引用 Core + PluginSDK，依赖 Avalonia 全家桶)
```

---

# 一、Qomicex.Downloader

**目标框架：** net10.0 | **包引用：** 无 | **源文件：** 4 个 .cs | **总行数：** ~545

## 文件清单

### Qomicex.Downloader.csproj
- **用途：** 项目构建配置
- **行数：** 9
- **状态：** 极简，无冗余配置

### IDownloadEngine.cs
- **用途：** 下载引擎接口契约
- **定义：** `IDownloadEngine` 接口 — `DownloadFileAsync()`, `Pause()`, `Resume()`, `Cancel()`, `UpdateProgress()`
- **行数：** 39
- **依赖：** 无 NuGet，纯 BCL
- **问题：** `IProgress<Core.FileProgress>` 参数将接口与唯一实现类中的嵌套类型耦合

### Core.cs
- **用途：** `IDownloadEngine` 的唯一实现 — 多线程、支持断点的 HTTP 下载器
- **定义：** `Core : IDownloadEngine`, `Core.FileProgress`（嵌套类）
- **关键方法：** 构造函数(threadCount, maxRetries, autoUpdate), `DownloadFileAsync()`, `Pause()`, `Resume()`, `Cancel()`, `UpdateProgress()`
- **行数：** 132
- **依赖：** `System.Net.Http`, `System.IO`, `System.Threading`
- **问题：**
  - 静态 `HttpClient` 实例（整个 AppDomain 共享）——多实例 User-Agent 冲突
  - `IProgress<FileProgress>` 参数从未被消费（调用方始终传 null）——进度系统已断裂
  - `FileProgress` 字段（Speed/DownloadedBytes/TotalBytes/IsCompleted）从未被写入——死数据
  - 暂停自旋锁 `while(_isPaused)` 在持有 `fs` 锁时阻塞——潜在死锁
  - 两个独立的锁（`lockObj` + `lock(fs)`）不必要地增加复杂度
  - 类名 `Core` 过于通用（建议 `HttpMultiThreadedDownloadEngine`）

### DownloadTask.cs
- **用途：** 文件下载批量管理 — 并发控制、批量暂停/继续/停止
- **定义：** `DownloadTask`, `FileMeta`, `FileStatus`（枚举）, `TaskInfo`
- **行数：** 186
- **关键方法：** `AddFile()`, `StartDownloadAsync()`, `StopDownload()`, `PauseDownload()`, `ContinueDownload()`, `UpdateProgress()`, `GetTaskInfo()`
- **问题：**
  - `FileMeta.Speed` 存储为 `int` 但赋值来源是 `double`（精度丢失）
  - `FileMeta.Size` 和 `DownloadedBytes` 声明但从未赋值——死数据
  - `FileMeta.Status` 存储为 `int` 而非 `FileStatus` 枚举
  - `_threadNum` 含义不明确：是并发文件数还是每文件线程数？实际传入 `Core` 作为每文件线程数
  - `-1` 魔法数字作为"所有文件"的哨兵值（`PauseDownload(-1)`）
  - 未使用的 using：`System.Net.Http`, `System.Text`

### DownloadManager.cs
- **用途：** 全局下载编排器 — 多任务生命周期 + 定时器驱动进度报告
- **定义：** `DownloadManager : IDisposable`, `GlobalInfo`（嵌套类）
- **行数：** 179
- **事件：** `OnTaskProgressUpdated`, `OnTaskCompleted`, `OnGlobalProgressUpdated`
- **问题：**
  - 中文注释/字符串编码损坏（存储为 CP-1252 而非 UTF-8）——乱码
  - `Dictionary<int, DownloadTask>` 在定时器回调中非线程安全枚举
  - NRE 风险：`GetFileMeta(f.Id)?.DownloadedBytes!` 中空包容运算符掩盖潜在问题
  - `GetTaskInfo()` 被同一方法中重复调用（不必要的分配）

## 过度工程总结

| 严重程度 | 问题 |
|---------|------|
| **高** | 进度系统整个链路断裂——`FileProgress` 字段从未被写入，`IProgress<T>` 始终传 null，唯一进度来源是 `Core._progressDouble` 的手动轮询 |
| **中** | 三层层级的速度计算（Core → DownloadTask → DownloadManager），但 `FileMeta.Speed` 从未被填充 |
| **中** | 锁定设计脆弱：双锁 + 持锁时暂停自旋可能导致死锁 |
| **中** | 编码损坏：`DownloadManager.cs` 中文字符串为乱码 |

---

# 二、Qomicex.Core

**目标框架：** net10.0 | **包引用：** Newtonsoft.Json 13.0.5-beta1, SkiaSharp 2.88.7 | **源文件：** 57 个 .cs | **总行数：** ~14,500+

## 文件清单（按目录分组）

### 根目录

| 文件 | 用途 | 行数 | 关键定义 |
|------|------|------|----------|
| Qomicex.Core.csproj | 项目构建配置 | 49 | 嵌入 `error-patterns.json` + `java_launch_wrapper.jar` 资源 |
| Class1.cs | 空占位类（死代码） | 7 | `class Class1` — 无成员，可安全删除 |
| DataModules.cs | 核心数据模型定义 | 124 | `DataModules` 类、嵌套 `DataDetails`（Account/Java/Launcher/Version）、`State` 结构体、`SystemInfo`、`LoaderInfo` |

### Common/

| 文件 | 用途 | 行数 | 关键定义 |
|------|------|------|----------|
| Result.cs | Railway-Oriented Programming 结果类型 | 156 | `Result<TValue, TError>`, `Result<TValue>`, `LogAnalysisError` |

### Modules/Launcher/

| 文件 | 用途 | 行数 | 关键定义 |
|------|------|------|----------|
| Launcher.cs | Minecraft 启动参数构建器 | 537 | `Launcher` 类, `LauncherParam`, `ReadVersionJson()`, `SelectParam()`（300+行）, `GetJVMParams()`, `GetGameParams()`, `UnzipNatives()` |

### Modules/Helpers/

| 文件 | 用途 | 行数 | 关键定义 |
|------|------|------|----------|
| GeneralHelper.cs | 杂项工具类（上帝类） | 598 | `GetModLoaderType()`（300行）, `VerifyFileSha1()`, `SearchVersions()`, `GetJavaVersion()`, `Unzip()`, `DeleteExcept()` |
| SystemInfoHelper.cs | 跨平台系统信息检测 | 128 | `OsName`, `OsArch`, `Separator`, `GetSystemInfo()` |
| JavaHelper.cs | Java 运行时发现引擎 | 756 | `SearchJava()`, `SearchQuick()`, `SearchDeep()`（并行全盘扫描）, `SearchRegistry()`（Windows）, `GetJavaInfo()` |
| SkinHelper.cs | Minecraft 皮肤渲染器（SkiaSharp） | 451 | `SkinHelper`, `SkinRenderer` — 头像/全身/部件图集/模型检测 |
| AccountHelper.cs | 离线 UUID 生成器 | 29 | `NameToUuid()` |

### Modules/Helpers/MultiPlatforms/

| 文件 | 用途 | 行数 | 关键定义 |
|------|------|------|----------|
| SystemMemoryHelper.cs | 跨平台系统内存信息 | 249 | Windows P/Invoke + Linux `/proc/meminfo` + macOS `sysctl` |

### Modules/Helpers/Resources/

| 文件 | 用途 | 行数 | 关键定义 |
|------|------|------|----------|
| LocalResourceHelper.cs | 本地 Minecraft 资源管理 | 818 | `CheckRules()`, `GetLibraries()`, `MavenToPath()`, `GetMissLibrariesAsync()`, `GetMissMainJarAsync()`, `GetMissAssetsAsync()` |
| GameResourceHelper.cs | Minecraft 版本清单获取 | 69 | `GetMinecraftListAsync()`, `GetMinecraftVersionManifest()`, `VersionInfo` |
| ModLoaderResourceHelper.cs | Mod 加载器版本发现（最大文件） | 1384 | `GetAvailableModLoaders()`（并行获取 Forge/Fabric/NeoForge/Quilt/OptiFine/LiteLoader）, Forge HTML 解析 |

### Modules/Helpers/Resources/Expansion/

| 文件 | 用途 | 行数 |
|------|------|------|
| CurseForgeBase.cs | CurseForge API 基类 | 458 |
| Mods.cs | CurseForge Mod 搜索（classId=6） | 122 |
| Modpacks.cs | CurseForge 整合包（classId=4471） | 91 |
| Worlds.cs | CurseForge 世界（classId=17） | 71 |
| ResourcePacks.cs | CurseForge 资源包（classId=12） | 87 |
| Shaders.cs | CurseForge 光影（classId=6552） | 73 |
| DataPacks.cs | CurseForge 数据包（classId=6945） | 78 |
| FTBBase.cs | FTB API 客户端 | 615 |
| Modpacks.cs | FTB 整合包封装 | 94 |
| ModrinthBase.cs | Modrinth API v2 客户端 | 704 |
| IModrinthSource.cs | Modrinth 源接口 | 32 |
| ModrinthSourceBase.cs | Modrinth 源抽象基类 | 67 |
| Mods.cs | Modrinth Mod（ProjectType="mod"） | 7 |
| ModPacks.cs | Modrinth 整合包（ProjectType="modpack"） | 7 |
| DataPacks.cs | Modrinth 数据包（ProjectType="datapack"） | 9 |
| ResourcePacks.cs | Modrinth 资源包（ProjectType="resourcepack"） | 7 |
| Shaders.cs | Modrinth 光影（ProjectType="shader"） | 9 |
| Worlds.cs | Modrinth 世界（ProjectType="mod" — 疑似 bug，与 Mods 相同） | 9 |

### Modules/Helpers/Installers/

| 文件 | 用途 | 行数 | 关键定义 |
|------|------|------|----------|
| IInstaller.cs | 安装器接口 | 12 | `InstallAsync(string versionId, string inheritsFromJson, string? para1..para4)` |
| InstallerBase.cs | 安装器基类 | 338 | `MergeJson()`, `MergeVersion()`, `DownloadFileAsync()`, `MavenToPath()`, `RunInstallProcess()` |
| ForgeInstallerBase.cs | Forge/NeoForge 共享基类 | 298 | `RunProcessor()`, `ReplaceArguments()`, `ResolveUrl()` |
| ForgeInstaller.cs | Forge 安装器 | 493 | `InstallAsync()`, `InstallForge()`（高版本）, `InstallLegacyForge()`（旧版）, `BackInstall()`（回滚） |
| NeoForgeInstaller.cs | NeoForge 安装器 | 190 | `InstallAsync()`, `InstallNeoForge()` |
| FabricInstaller.cs | Fabric 安装器 | 155 | `InstallAsync()`, `InstallFabricAsync()`, `BuildJson()` |
| QuiltInstaller.cs | Quilt 安装器 | 156 | `InstallAsync()`, `InstallQuiltAsync()`, `BuildJson()` |
| OptiFineInstaller.cs | OptiFine 安装器 | 390 | `InstallAsync()`, `RunInstallerAsync()`, `CreateVersionJsonAsync()` |
| LiteloaderInstaller.cs | LiteLoader 安装器 | 699 | `InstallAsync()`, `InstallLiteLoaderCoreAsync()`, `BuildVersionJsonAsync()` |

### Modules/Helpers/Account/

| 文件 | 用途 | 行数 | 关键定义 |
|------|------|------|----------|
| Microsoft.cs | Microsoft OAuth 认证管道 | 431 | `OAuthLogin()`, `GetUserInfo()`（300行管道）, `RefreshUserInfo()` |
| Yggdrasil.cs | Yggdrasil 认证协议客户端 | 513 | `AuthenticateAsync()`, `RefreshTokenAsync()`, `ValidateTokenAsync()`, `GetSkinTextureAsync()`, `YggdrasilAccount` |
| Tongyi.cs | 统一通行证（中国第三方 Yggdrasil 提供商）| 485 | 与 Yggdrasil 几乎相同，仅 endpoint 不同 |

### Modules/Helpers/LogAnalysis/

| 文件 | 用途 | 行数 |
|------|------|------|
| ILogAnalyzer.cs | 日志分析器接口 | 34 |
| MinecraftLogAnalyzer.cs | 主日志分析编排器 | 444 |
| Models/IssueSeverity.cs | 严重级别枚举 | 17 |
| Models/IssueCategory.cs | 问题分类枚举 | 21 |
| Models/SuggestedSolution.cs | 建议解决方案 record | 24 |
| Models/DetectedIssue.cs | 检测到的问题 record | 51 |
| Models/LogAnalysisResult.cs | 分析结果 record | 103 |
| Analyzers/CrashReportAnalyzer.cs | 崩溃报告解析器 | 344 |
| Analyzers/JavaExceptionAnalyzer.cs | Java 异常模式匹配 | 187 |
| Analyzers/ModConflictAnalyzer.cs | Mod 冲突检测管线 | 420 |
| Analyzers/MemoryIssueAnalyzer.cs | 内存问题启发式分析 | 336 |
| Patterns/LogPatternDatabase.cs | 错误模式数据库 | 322 |

### Tests/

| 文件 | 用途 | 行数 |
|------|------|------|
| DebugLogAnalysisTest.cs | 手动调试测试 | 120 |

---

## Core 过度工程总结

| 严重程度 | 问题 | 位置 |
|---------|------|------|
| **高** | `Class1.cs` — 死代码空类 | 根目录 |
| **高** | `ModLoaderResourceHelper.cs` — 上帝类 1384 行，混合 6 种加载器发现 + 多种数据源 | Resources/ |
| **高** | `FabricInstaller` 与 `QuiltInstaller` ~95% 代码重复（仅 API URL 不同） | Installers/ |
| **高** | `Yggdrasil` 与 `Tongyi` ~95% 代码重复（仅认证服务器 URL 不同） | Account/ |
| **高** | `IInstaller.para1-para4` 参数反模式——无类型安全 | Installers/ |
| **中** | `MavenToPath()` 逻辑在 `LocalResourceHelper` 和 `InstallerBase` 中重复 | Resources/ + Installers/ |
| **中** | `ForgeInstaller.cs` 中 `InstallForge()` 和 `InstallLegacyForge()` 60-70% 重复 | Installers/ |
| **中** | `Version` 包装类在 `OptiFineInstaller` 和 `LiteloaderInstaller` 中重复 | Installers/ |
| **中** | `CurseForge` 6 个子类仅 `classId` 不同——应参数化 | Resources/Expansion/ |
| **中** | `Microsoft.GetUserInfo()` 300 行包含完整 OAuth→XBL→XSTS→Minecraft 管道 | Account/ |
| **中** | `DataModules.Version.Name` setter 中包含业务逻辑（Helper 实例化 + 磁盘检查） | 根目录 |
| **中** | `SelectParam()` 300+ 行方法——应拆分 | Launcher/ |
| **低** | `GeneralHelper.cs` 上帝类——不相关的工具方法混在一起 | Helpers/ |
| **低** | Modrinth `Worlds.cs` 的 `ProjectType = "mod"`——疑似复制粘贴错误 | Resources/Expansion/ |

---

# 三、Qomicex.PluginSDK

**目标框架：** net10.0 | **包引用：** Avalonia 11.3.12 | **项目引用：** Qomicex.Core | **源文件：** 8 个 .cs | **总行数：** ~140

## 文件清单

| 文件 | 用途 | 行数 | 关键定义 |
|------|------|------|----------|
| Qomicex.PluginSDK.csproj | 构建配置 | 17 | — |
| PluginManager.cs | 空桩文件（死代码） | 7 | `class Class1` — 无成员，等待实现 |
| Attributes/PluginAttribute.cs | 插件声明特性 | 22 | `[PluginAttribute]` — 需清理未使用的 using |
| Models/PluginError.cs | 插件错误值类型 | 12 | `readonly record struct PluginError` — 需清理未使用的 using |
| Core/PluginLoadContext.cs | 隔离插件程序集加载 | 27 | `PluginLoadContext : AssemblyLoadContext` — 支持可回收加载 |
| Interfaces/IPlugin.cs | 基础插件契约 | 20 | `InitializeAsync(IServiceProvider)`, `ShutdownAsync()` — 使用 `Result<bool, PluginError>` |
| Interfaces/IToastService.cs | 通知服务接口 | 13 | `Show()`, `Success()`, `Error()`, `Info()`, `Warning()` |
| Interfaces/IThemeProvider.cs | 主题提供者插件接口 | 10 | `GetResourceDictionary()`, `ThemeName` |
| Interfaces/ISettingsPageProvider.cs | 设置页面插件接口 | 11 | `GetViewModel()` 和 `GetView()` 返回 `object`——类型不安全 |

## PluginSDK 过度工程总结

| 严重程度 | 问题 | 位置 |
|---------|------|------|
| **中** | `PluginManager.cs` 是空桩——整个插件发现和加载编排逻辑缺失 | 根目录 |
| **中** | `ISettingsPageProvider.GetViewModel()` / `GetView()` 返回 `object`——失去编译时类型安全，依赖运行时转换 | Interfaces/ |
| **低** | 4 个文件存在未使用的 using 语句 | 多个文件 |
| **低** | 整个项目引用 Qomicex.Core 仅为了 `Result<TValue, TError>` 类型——高耦合成本 | .csproj |

---

# 四、Qomicex.Launcher

**目标框架：** net10.0 | **输出类型：** WinExe | **包引用：** Avalonia 11.3.12, CommunityToolkit.Mvvm 8.4.0, Semi.Avalonia, Ursa, Grpc.Tools 等 | **文件数：** ~120+ | **总行数：** ~12,000+

## 根目录文件

| 文件 | 用途 | 行数 | 关键定义 |
|------|------|------|----------|
| Qomicex.Launcher.csproj | 构建配置（WinExe, Protobuf 代码生成） | 68 | — |
| App.axaml + .cs | 应用程序入口 + DI 容器注册所有服务/ViewModel | 49+149 | `OnFrameworkInitializationCompleted()`, 40+ AddSingleton |
| Program.cs | .NET 程序入口 | 22 | `Main()`, `BuildAvaloniaApp()` |
| ViewLocator.cs | MVVM View-ViewModel 自动解析 | 40 | 按约定匹配 `FooViewModel` → `FooView` |
| ApiKeysConfig.cs | API 密钥（硬编码 CurseForge） | 11 | — |

## Protos/

| 文件 | 用途 | 行数 |
|------|------|------|
| config.proto | Protobuf 配置格式定义（魔数 + 压缩 + 加密） | 45 |

## Interfaces/

| 文件 | 用途 | 行数 |
|------|------|------|
| IToastService.cs | Toast 通知服务接口 | 14 |

## Services/（18 个文件）

| 文件 | 用途 | 行数 | 关键定义 |
|------|------|------|----------|
| AccountService.cs | 账号管理服务 | 482 | 完整 Microsoft OAuth/Xbox/XSTS/Minecraft 认证链 + 离线/Yggdrasil 账号 |
| AvatarService.cs | 头像渲染服务 | 336 | `GetAvatarAsync()`, SkiaSharp → Avalonia Bitmap 转换 |
| ConfigMigrationService.cs | 配置版本迁移（0.8→0.9→1.0） | 160 | `NeedsMigration()`, `MigrateAsync()` |
| ConfigService.cs | JSON 配置管理（防抖保存 + 变更事件） | 137 | `LoadConfig()`, `SaveConfig()`, Timer 防抖 |
| ConfigurationService.cs | Protobuf 配置持久化（AES-256-CBC + HMAC + GZip） | 354 | PBKDF2 100k 迭代, `Encrypt()`, `Decrypt()`, `GetMachineCode()` |
| FileSelectionService.cs | 文件/文件夹选择（Avalonia Storage Provider） | 101 | `SelectFilesAsync()`, `PickFolderAsync()` |
| IConfigurationService.cs | 配置接口 | 62 | 10+ 泛型同步/异步方法 |
| IFileSelectionService.cs | 文件选择接口 | 26 | — |
| IMemoryMonitor.cs | 内存监控接口 | 8 | — |
| IServiceContainer.cs | 自定义 DI 容器（死代码） | 31 | 未被 DI 框架使用 |
| LanguageManager.cs | 国际化语言管理（zh-CN/en-US） | 94 | 索引器 `this[key]`, `{me:L}` 标记扩展 |
| MemoryMonitor.cs | 跨平台内存监控 | 173 | Windows kernel32 + Linux free + macOS sysctl |
| Messages.cs | 事件总线服务 + 消息实体 | 103 | `EventBus`, `PinnedInstanceChangedMessage`, `LaunchInstanceMessage` |
| NavigationService.cs | 页面导航服务 | 43 | `NavigateTo()`, `PendingSearchKeyword`（竞态风险） |
| PluginService.cs | 插件加载管理（主题/设置页插件） | 172 | `LoadAllPluginsAsync()`, `GetExtensions<T>()` |
| ResourceService.cs | 资源中心后端（仅 CurseForge） | 146 | `GetResourcesAsync()`, `SearchResourcesAsync()` |
| RunningInstanceManager.cs | 多实例运行状态管理 | 415 | `RegisterInstance()`, `StopInstanceAsync()`, 每秒刷新运行时长, ConcurrentDictionary |
| UrsaToastService.cs | Ursa 框架 Toast 实现 | 56 | 同时实现 Launcher 和 PluginSDK 的 IToastService |

## ViewModels/

| 文件 | 用途 | 行数 |
|------|------|------|
| ViewModelBase.cs | ViewModel 基类 | 8 |
| PageViewModelBase.cs | 页面级 ViewModel 基类（含 Title/Icon） | 10 |
| MainWindowViewModel.cs | 主窗口 VM — 侧边栏导航 + 页面切换 + 页面缓存 | 140 |
| HomeViewModel.cs | 首页 VM — 欢迎信息 + 统计数据 + 固定实例 + 快捷操作 | 362 |
| InstancesViewModel.cs | **实例管理 VM（上帝类——1511 行）** — 实例解析/启动/删除/复制/固定/崩溃分析/Java 选择/目录管理 | 1511 |
| GameSettingsViewModel.cs | 游戏设置 VM — Java 选择 + 内存分配（带动画） | 306 |
| JavaManagerViewModel.cs | Java 环境管理 VM | 515 |
| LauncherSettingsViewModel.cs | 启动器设置 VM（部分功能注释掉） | 62 |
| SettingsViewModel.cs | 设置容器 VM — 左侧分类 + 子模块切换 | 95 |
| ResourceCenterViewModel.cs | 空壳类（死代码——Pages 中有同名独立类） | 10 |
| PluginManagementViewModel.cs | 插件管理 VM | 115 |
| PluginHostViewModel.cs | 插件设置页宿主 VM（嵌入插件 View/ViewModel） | 29 |
| AccountManagementViewModel.cs | 账号管理 VM | 250 |
| AboutSettingsViewModel.cs | 关于页 VM | 178 |
| AppearanceSettingsViewModel.cs | 外观设置 VM（主题/语言/展示模式） | 131 |

## ViewModels/Pages/

| 文件 | 用途 | 行数 |
|------|------|------|
| DownloadViewModel.cs | 游戏版本下载页 | 272 |
| ResourceCenterViewModel.cs | 资源中心主 VM — 分类/来源/排序/搜索 | 344 |
| ModListViewModel.cs | 模组列表 VM（分页 + 展示模式） | 73 |
| ModpackListViewModel.cs | 整合包列表 VM | 91 |
| ShaderListViewModel.cs | 光影列表 VM | 73 |
| ResourcePackListViewModel.cs | 资源包列表 VM | 73 |
| IResourceListViewModel.cs | 资源列表公共接口 | 15 |
| ModResourcePage.cs | 空壳类（死代码） | 10 |
| SearchResultViewModel.cs | 搜索结果页 VM | 179 |

## ViewModels/Dialogs/

| 文件 | 用途 | 行数 |
|------|------|------|
| DialogBaseViewModel.cs | 对话框 VM 基类 | 19 |
| ConfirmDialogViewModel.cs | 确认对话框 VM | 53 |
| CreateInstanceDialogViewModel.cs | 创建实例向导 VM | 222 |
| CrashAnalysisDialogViewModel.cs | 崩溃分析对话框 VM（含 ZIP 导出 + QR 码上传） | 531 |
| MicrosoftLoginDialogViewModel.cs | Microsoft OAuth 登录对话框（含剪贴板 + 倒计时） | 444 |
| OfflineLoginDialogViewModel.cs | 离线账户登录对话框 | 96 |
| ExternalLoginDialogViewModel.cs | 外置验证/统一通行证登录对话框 | 483 |
| InstanceSettingsDialogViewModel.cs | 实例设置对话框 | 123 |
| ManageDirectoriesDialogViewModel.cs | 目录管理对话框（含拖拽） | 292 |
| RunningInstancesDialogViewModel.cs | 运行中实例管理对话框 | 151 |
| AddDirectoryDialogViewModel.cs | 添加目录对话框 | 93 |

## Models/ 和 Models/Config/

| 文件 | 用途 | 行数 |
|------|------|------|
| Models/AccountModel.cs | 账号数据模型 + 枚举 | 148 |
| Models/AppConfig.cs | 应用配置（外置验证预设） | 40 |
| Models/InstanceModel.cs | 实例数据模型（含 UI 属性混合） | 209 |
| Models/InstanceMetadata.cs | 实例元数据（游玩时长等） | 145 |
| Models/RunningInstanceInfo.cs | 运行中实例信息 | 175 |
| Models/ResourceItem.cs | 资源中心数据模型 | 118 |
| Models/ResourceCategory.cs | 资源分类菜单项模型 | 48 |
| Models/ResourceFilterOption.cs | 来源/排序/分类筛选选项 | 59 |
| Models/SettingCategory.cs | 设置分类项模型 | 34 |
| Models/VersionItem.cs | 版本项模型 | 15 |
| Models/LoaderConstraint.cs | 加载器约束规则 | 35 |
| Config/LauncherConfig.cs | 启动器配置根对象 | 101 |
| Config/AccountStorageConfig.cs | 账号存储配置 + 序列化模型 | 82 |
| Config/DownloadSettings.cs | 下载设置 | 18 |
| Config/GameDefaults.cs | 游戏默认设置 | 45 |
| Config/GameDirectoryConfig.cs | 游戏目录配置 | 98 |
| Config/ResourceCenterSettings.cs | 资源中心展示模式设置 | 33 |
| Config/ThemeColors.cs | 主题颜色定义 + 自动生成算法（可能未使用） | 121 |
| Config/ThemeSettings.cs | 主题设置 | 44 |
| Config/WindowSettings.cs | 窗口大小设置 | 23 |

## Helpers/（14 个文件）

| 文件 | 用途 | 行数 |
|------|------|------|
| ConfigHelper.cs | 配置读写助手（JSON + Protobuf + 加密字段）——三套存储方案 | 362 |
| CryptHelper.cs | AES 加密/解密 + HMAC + 机器码（跨平台） | 340 |
| CrashUploadHeler.cs | 崩溃日志上传 mclo.gs + QR 码生成（文件名拼错：Heler→Helper） | 125 |
| DialogEx.cs | 对话框辅助（大小限制 80% 父窗口 + 重试循环） | 143 |
| Installer.cs | 空桩类（死代码） | 10 |
| JavaSelectionHelper.cs | Java 可执行文件验证和提取 | 107 |
| LaunchHelper.cs | 游戏启动核心逻辑——进程管理 + 日志记录 + 崩溃检测与分析 | 542 |
| LicenseClient.cs | RSA + 机器码许可证验证（未使用） | 61 |
| MessageBoxEx.cs | 扩展 MessageBox（反射调用 Ursa + 大小限制） | 146 |
| MessageBoxProperties.cs | MessageBox 附加属性（未使用） | 26 |
| ModNameHelper.cs | Mod 名称哈希表查找（中/英文 CurseForge/Modrinth 映射） | 122 |
| ModpackHelper.cs | 整合包类型检测和清单解析 | 210 |
| ProtobufConfigHelper.cs | Protobuf 配置底层序列化逻辑（与 ConfigurationService 大量重复） | 394 |
| ResourceCategoryHelper.cs | CurseForge 分类 ID → 本地化键映射 | 147 |
| ThemeHelper.cs | 主题切换辅助 | 16 |

## Converters/（11 个文件）

| 文件 | 用途 | 行数 |
|------|------|------|
| StringIsNotEmptyConverter.cs | 字符串非空判断 | 23 |
| StepConnectorVisibilityConverter.cs | 向导步骤连接线可见性（命名空间错误：在 Converters/ 下但声明为 Views.Dialogs） | 31 |
| ResourceTypeToSymbolConverter.cs | ResourceType → FluentIcons Symbol | 34 |
| ResourceDisplayModeConverters.cs | 展示模式可见性转换器群（4 个转换器，部分未使用） | 63 |
| PercentageConverter.cs | 百分比值转换器 | 31 |
| MemToGridConverter.cs | 内存值 → GridLength 格式转换 | 25 |
| IsRunningConverter.cs | 运行状态 → 布尔值转换器 | 61 |
| InstancePlayTimeConverter.cs | 游玩时长 → 本地化字符串（IMultiValueConverter） | 54 |
| IconPathConverter.cs | 图标路径 → Bitmap | 45 |
| DownloadCountConverter.cs | 下载量缩写（1.2M/3.4K） | 28 |
| ColorConverters.cs | 颜色/标签转换器群（**14 个转换器**，部分功能重叠） | 279 |

## Controls/（4 个控件 = 8 个文件）

| 控件 | 用途 | XAML 行 | CS 行 |
|------|------|---------|-------|
| AsyncImage | 异步图片加载（HTTP URL + FluentIcon 占位） | — | 117 |
| GridCard | 资源中心网格卡片 | 58 | 9 |
| InstanceCard | **实例卡片（最复杂控件——25+ StyledProperties）** | 217 | 397 |
| ResourceCard | 资源中心展示卡片 | 122 | 11 |
| VersionCard | 版本选择卡片 | 75 | 84 |

## Views/ 和 Dialogs/（22+ 个 .axaml/.cs 文件）

- **MainWindow.axaml**（285 行）— 侧边栏导航 + 内容区 + 内联 CSS 动画样式
- **HomeView.axaml**（~317 行）— 首页视图
- **InstancesView.axaml** — 实例管理视图
- **GameSettingsView.axaml** — 游戏设置视图
- 其他页面视图：Settings / LauncherSettings / JavaManager / AccountManagement / About / Appearance / PluginManagement
- Pages 子视图：Download / ResourceCenter
- 对话框视图：Confirm / CreateInstance / CrashAnalysis / MicrosoftLogin / OfflineLogin / ExternalLogin / InstanceSettings / ManageDirectories / RunningInstances / AddDirectory

## 样式和主题

| 文件 | 用途 | 行数 |
|------|------|------|
| Styles/Themes.axaml | 通用主题无关资源（阴影/圆角/间距/字体） | 111 |
| Styles/NavListBoxStyles.axaml | 导航列表盒样式 | 27 |
| Themes/Dark/DarkTheme.axaml | 深色主题完整颜色定义 | 217 |
| Themes/Light/LightTheme.axaml | 浅色主题完整颜色定义 | 211 |

## 语言文件

| 文件 | 行数 |
|------|------|
| Assets/Languages/zh-CN.json | 559 |
| Assets/Languages/en-US.json | 559 |

## MarkupExtensions/

| 文件 | 用途 | 行数 |
|------|------|------|
| L.cs | `{me:L Key}` XAML 标记扩展（i18n） | 32 |

## Animations/

| 文件 | 用途 | 行数 |
|------|------|------|
| SlidePageTransition.cs | 滑动页面过渡动画（仅 Horizontal 模式） | 38 |

---

## Launcher 过度工程总结

| 严重程度 | 问题 | 位置 |
|---------|------|------|
| **高** | **双配置存储体系** — ConfigService(JSON) + ConfigurationService(Protobuf) + ConfigHelper + ProtobufConfigHelper，四套配置读写方案功能重叠 | Services/ + Helpers/ |
| **高** | **InstancesViewModel "上帝类"** — 1511 行，包含实例列表/运行管理/目录管理/删除确认/复制/固定/崩溃分析/Java 选择/游戏设置等所有功能 | ViewModels/InstancesViewModel.cs |
| **高** | **通过反射访问私有 `_process` 字段**（`System.Reflection.BindingFlags`）——绕过类型安全，脆弱设计 | InstancesViewModel.cs:691 |
| **高** | ConfigService 和 ConfigurationService 存储路径不同（`%AppData%` vs `AppContext.BaseDirectory/QML/Config/`），数据可能不一致 | Services/ |
| **中** | 重复的加密/AES/HMAC/机器码逻辑——ConfigurationService + CryptHelper + ProtobufConfigHelper 三者有大量重复代码 | Services/ + Helpers/ |
| **中** | 4 个近乎相同的 ListViewModel（ModList/ModpackList/ShaderList/ResourcePackList）——可提取泛型基类 | ViewModels/Pages/ |
| **中** | 自定义 DI 容器 `IServiceContainer` / `DefaultServiceContainer` 是死代码（DI 已使用 Microsoft.Extensions.DependencyInjection） | Services/IServiceContainer.cs |
| **中** | 反射调用 MessageBox（参数名匹配 `ShowOverlayAsync`）——脆弱且复杂 | Helpers/MessageBoxEx.cs |
| **中** | OAuth 认证逻辑在多处重复——AccountService.cs + MicrosoftLoginDialogViewModel + ExternalLoginDialogViewModel | Services/ + ViewModels/Dialogs/ |
| **中** | `NavigationService.PendingSearchKeyword` 作为临时传参——竞态条件风险 | Services/NavigationService.cs |
| **中** | `InstanceModel` 包含 3 级回退的文件系统搜索逻辑（IconPath 属性）——数据模型与业务逻辑混合 | Models/InstanceModel.cs |
| **低** | 14 个颜色/标签转换器部分功能重叠（5 个 TagType 转换器本质相同） | Converters/ColorConverters.cs |
| **低** | 空桩类/死代码：`ResourceCenterViewModel.cs`, `ModResourcePage.cs`, `Installer.cs` | ViewModels/ + Helpers/ |
| **低** | `LicenseClient.cs` 许可证验证引入但未被激活 | Helpers/ |
| **低** | `StepConnectorVisibilityConverter` 命名空间声明错误（在 Converters/ 目录但声明 `Views.Dialogs`） | Converters/ |
| **低** | `CrashUploadHeler.cs` 文件名拼写错误（应为 Helper）+ 手动 SkiaSharp 绘制 QR 但已引入 QRCoder NuGet | Helpers/ |
| **低** | `ApiKeysConfig.cs` 硬编码 CurseForge API 密钥 | 根目录 |

---

# 五、全局跨项目问题

| 问题 | 涉及项目 |
|------|----------|
| Core.Downloader 依赖链中的进度系统断裂——`FileProgress` 字段从未被写入，`IProgress<T>` 始终传 null | Downloader, Core |
| 双认证实现——`Core.Modules.Helpers.Account.Microsoft` vs `Launcher.Services.AccountService` 中都有 OAuth 管道 | Core, Launcher |
| Launcher 的 `AccountService` 使用 `static Instance` 单例 + DI 双轨道管理 | Launcher |
| Downloader 项目的 `Core` 类命名过于通用 | Downloader |
| 多处 `using var http = new HttpClient()` 局部创建（非 `IHttpClientFactory` 模式）——套接字耗尽风险 | Core, Launcher |

---

# 六、优化建议（优先级排序）

## 高优先级

1. **修复或移除断裂的进度系统** — `Core.FileProgress` 字段要么填充，要么删除整个 `IProgress<FileProgress>` 参数（删掉不需要的代码 = YAGNI）

2. **拆分 `InstancesViewModel`**（1511 行）— 提取出 `InstanceLaunchService`、`InstanceDirectoryService`、`InstanceCrashService` 等独立服务

3. **统一配置存储** — 四套配置方案（JSON/Protobuf/ConfigHelper/ProtobufConfigHelper）选一套，建议保留 Protobuf 方案，删除 JSON 方案

4. **消除反射访问私有字段** — InstancesViewModel.cs 中直接暴露 Process 属性，不再用 `System.Reflection.BindingFlags`

5. **删除死代码** — `Class1.cs`（Core + PluginSDK）、`ResourceCenterViewModel.cs`、`ModResourcePage.cs`、`Installer.cs`、`IServiceContainer.cs`/`DefaultServiceContainer.cs`

## 中优先级

6. **合并重复安装器** — `FabricInstaller` + `QuiltInstaller` 合并为参数化基类；`Yggdrasil` + `Tongyi` 合并（认证服务器 URL 作为参数）

7. **合并重复加密逻辑** — `ConfigurationService` + `CryptHelper` + `ProtobufConfigHelper` 去重

8. **提取通用 ListViewModel 基类** — `ModListViewModel`/`ModpackListViewModel`/`ShaderListViewModel`/`ResourcePackListViewModel` 提取泛型基类

9. **OAuth 管道重构** — 将 AccountService + MicrosoftLoginDialogViewModel + ExternalLoginDialogViewModel 中的认证管道提取为独立的 `AuthenticationService`

10. **修复编码损坏** — `DownloadManager.cs` 另存为 UTF-8

11. **IInstaller 接口改进** — 将 `para1-para4` 替换为类型安全的参数 record 或字典

12. **合并 CurseForge 子类** — 6 个子类仅 `classId` 不同，在基类中参数化

## 低优先级

13. 清理所有未使用的 using 语句（PluginSDK 4 个文件 + DownloadTask.cs）
14. 移除 `LicenseClient.cs`（如确实不用）或将其集成进 DI
15. 修复 `CrashUploadHeler.cs` 文件名拼写
16. 修复 `StepConnectorVisibilityConverter` 命名空间声明
17. 将 `NavigationService.PendingSearchKeyword` 替换为导航参数对象
18. 用 `IHttpClientFactory` 替换 `new HttpClient()` 局部创建
