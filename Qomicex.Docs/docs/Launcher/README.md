# 启动器

## 功能概述
Launcher 模块提供了 Minecraft 游戏启动功能，包括启动参数配置、游戏启动过程管理等。

## 使用示例

```csharp
using Qomicex.Core.Modules.Launcher;
using Qomicex.Core.Modules.Launcher.Launcher;

// 创建启动器实例
var launcher = new Launcher();

// 配置启动参数
var launchParams = new LauncherParam
{
    GameDir = @"C:\Game\.minecraft",
    Version = "1.20.1-fabric-0.14.24",
    JavaPath = @"C:\Program Files\Java\jre1.8.0_311\bin\javaw.exe",
    MaxMemory = 4096, // 4GB
    MinMemory = 1024, // 1GB
    WindowWidth = 854,
    WindowHeight = 480,
    Fullscreen = false,
    Server = null, // 单机游戏
    Username = "PlayerName",
    AuthenticationToken = "your-auth-token"
};

// 启动 Minecraft
var launchResult = launcher.StartGameAsync(launchParams);

// 监听启动事件
launcher.OnGameStarted += () => Console.WriteLine("游戏启动成功！");
launcher.OnGameError += (error) => Console.WriteLine($"游戏启动失败: {error}");

// 停止游戏
// launcher.StopGame();
```
