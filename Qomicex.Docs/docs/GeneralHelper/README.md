# 通用工具

## 功能概述
GeneralHelper 提供了各种通用工具方法，包括 Mod 加载器检测、文件操作、加密/解密等。

## 使用示例

```csharp
using Qomicex.Core.Modules.Helpers;

// 检测版本文件中的 Mod 加载器类型
string gameDir = @"C:\Game\.minecraft";
string versionId = "1.20.1-forge-47.1.3";
string[] modLoaders = new GeneralHelper().GetModLoaderType(versionId, gameDir);
// 输出示例：["Forge 47.1.3"]

// 从 ZIP 文件中读取指定文件
string jarPath = @"C:\Game\.minecraft\versions\1.20.1\1.20.1.jar";
string manifest = GeneralHelper.ReadSpecifyFileFromZip(jarPath, "META-INF/MANIFEST.MF");

// 验证文件哈希
string filePath = @"C:\Game\.minecraft\versions\1.20.1\1.20.1.jar";
string expectedSha1 = "abc123...";
bool isValid = GeneralHelper.VerifyFileChecksum(filePath, expectedSha1, HashAlgorithmName.SHA1);

// 清理临时文件
GeneralHelper.ClearTempFiles();

// 转换文件大小格式
string sizeStr = GeneralHelper.FormatFileSize(1024 * 1024 * 100); // "100 MB"
```
