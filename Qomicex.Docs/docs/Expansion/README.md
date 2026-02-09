# 扩展资源管理

## 功能概述
Expansion 模块提供了对第三方资源平台的集成支持，目前包括两个主要平台：

1. **CurseForge** - 最大的 Minecraft 资源分享平台，提供 Mod、纹理包、地图等资源
2. **Modrinth** - 开源的 Minecraft 资源平台，专注于现代 Mod 生态系统

这些模块允许应用程序直接从这些平台搜索、获取和管理 Minecraft 相关资源。

## 平台支持

### CurseForge
- **资源类型**：Mod、Modpack、纹理包、数据包、光影包、地图
- **API支持**：完整的搜索、获取和下载功能
- **认证方式**：API Key 认证
- **使用场景**：需要访问大量资源的启动器或管理工具

### Modrinth
- **资源类型**：Mod、Modpack、纹理包、数据包、光影包、地图
- **API支持**：搜索、获取和下载功能
- **认证方式**：无密钥认证（公开API）
- **使用场景**：需要开源和现代资源的应用程序

## 基本架构

Expansion 模块采用抽象设计，允许轻松添加新的资源平台支持。每个平台实现都继承自统一的接口，提供一致的访问方式。

## 使用示例

### 初始化 CurseForge 平台

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;

string apiKey = "your-curseforge-api-key";
var curseForge = new Mods(apiKey);

// 或者直接使用特定资源类型
var modpacks = new Modpacks(apiKey);
var resourcePacks = new ResourcePacks(apiKey);
```

### 初始化 Modrinth 平台

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.Modrinth;

var modrinth = new Mods();

// 或者直接使用特定资源类型
var modpacks = new ModPacks();
var resourcePacks = new ResourcePacks();
```

## 资源类型说明

所有资源平台支持以下资源类型：

1. **Mods** - 游戏模组，增强或修改 Minecraft 的功能
2. **Modpacks** - 预配置的模组组合，提供完整的游戏体验
3. **ResourcePacks** - 纹理包，改变游戏的视觉效果
4. **DataPacks** - 数据包，改变游戏规则和行为
5. **Shaders** - 光影包，增强游戏的图形效果
6. **Worlds** - 存档地图，提供自定义游戏世界

## 通用功能

每个资源平台都提供以下通用功能：

1. **搜索** - 根据关键词、分类、版本等条件搜索资源
2. **详情获取** - 获取资源的详细信息、作者、版本等
3. **下载** - 下载资源文件
4. **版本管理** - 获取资源的不同版本信息
5. **依赖处理** - 解析和获取资源的依赖项

## 最佳实践

1. **API密钥管理**：对于 CurseForge，确保妥善管理 API 密钥，避免硬编码
2. **错误处理**：实现适当的错误处理和重试机制
3. **缓存策略**：对搜索结果和资源信息实现缓存，减少 API 调用
4. **并发控制**：对大量下载和搜索操作实现适当的并发控制
