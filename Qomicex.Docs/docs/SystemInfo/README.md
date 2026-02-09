# 系统信息获取

## 功能概述
SystemInfoHelper 提供了跨平台的系统信息获取功能，包括操作系统名称、架构、内存信息等。

## 使用示例

```csharp
using Qomicex.Core.Modules.Helpers;

// 获取操作系统信息
string osName = SystemInfoHelper.OsName; // 例如："Windows"
string osArch = SystemInfoHelper.OsArch; // 例如："x64"
string separator = SystemInfoHelper.Separator; // 例如："\\"

// 获取系统内存信息
ulong totalMemory = SystemInfoHelper.GetTotalMemory(); // 总内存（字节）
ulong availableMemory = SystemInfoHelper.GetAvailableMemory(); // 可用内存（字节）

// 获取系统信息字符串
string systemInfo = SystemInfoHelper.GetSystemInfo();
// 输出示例："Windows 10.0.19045 64位 (X64) - 16.0GB总内存，8.5GB可用"

// 打印系统信息
Console.WriteLine($"操作系统: {osName} ({osArch})");
Console.WriteLine($"内存: {totalMemory / (1024*1024*1024)}GB 总，{availableMemory / (1024*1024*1024)}GB 可用");
```
