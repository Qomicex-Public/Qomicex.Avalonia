# 数据模块

## 功能概述
DataModules 提供了 Qomicex 项目的数据结构定义，包括游戏配置、系统信息、版本信息等。

## 使用示例

```csharp
using Qomicex.Core.DataModules;

// 游戏配置
var launcherConfig = new DataModules.DataDetails.Launcher
{
    MemoryLimit = 4096, // MB
    WindowSize = new DataModules.DataDetails.Launcher.WindowSize
    {
        Width = 854,
        Height = 480
    },
    JavaPath = @"C:\Program Files\Java\jre1.8.0_311\bin\javaw.exe",
    GameDir = @"C:\Game\.minecraft"
};

// 系统信息
var systemInfo = new DataModules.SystemInfo
{
    OsName = SystemInfoHelper.OsName,
    OsArch = SystemInfoHelper.OsArch,
    TotalMemory = SystemInfoHelper.GetTotalMemory(),
    AvailableMemory = SystemInfoHelper.GetAvailableMemory()
};

// 账户信息
var account = new DataModules.DataDetails.Account
{
    Username = "PlayerName",
    AccessToken = "your-access-token",
    ClientToken = "your-client-token",
    Selected = true
};
```
