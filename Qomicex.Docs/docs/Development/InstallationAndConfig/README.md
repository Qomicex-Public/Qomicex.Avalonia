# 安装并配置 Qomicex.Core

[[toc]]

## 从 NuGet 安装

您可以方便地从 NuGet 上搜索并下载 Qomicex.Core 的软件包。

### Visual Studio 包管理器

在 Visual Studio 的包管理器中搜索 `Qomicex.Core` 并将其添加到您的项目中。

### .NET CLI

要通过 .NET CLI 来安装 Qomicex.Core，您只需要将终端切换到包含 .csproj 文件的项目目录，并在终端中执行：

```bash
dotnet add package Qomicex.Core --version 1.0.0
```

### PackageReference

您只需在项目的 **[项目名].csproj** 文件中添加：

```xml
<PackageReference Include="Qomicex.Core" Version="1.0.0" />
```

::: tip
其中，**1.0.0** 为 Qomicex.Core 的版本号，您可以将其替换为其他的版本号，
所有的发行版本都可以在 [Qomicex.Core - Nuget](https://www.nuget.org/packages/Qomicex.Core) 中查看。
:::

## 从源码引用

另外一种使用 Qomicex.Core 的方法是直接添加代码仓库到您的项目引用。

::: info
在执行下面的命令前，您可能需要先安装 [Git CLI](https://git-scm.com/)
:::

### 克隆 Qomicex.Avalonia 仓库

使用命令行切换到项目解决方案的根目录，并在命令行中执行下面的代码来完成仓库的克隆：

```bash
git clone https://github.com/TheMyceliumOfAntan/Qomicex.Avalonia.git
```

### 使用 Git Submodule（子模块）的方式拉取 Qomicex.Core

::: tip
Git Submodule 是一个非常实用的功能，在这里我们只展示了其最基本的用例。
在 [Git 官方文档](https://git-scm.com/book/en/v2/Git-Tools-Submodules) 中您可以查看到更多的使用案例。
:::

使用命令行切换到项目解决方案的根目录，并在命令行中执行下面的代码来完成仓库的克隆：

```bash
git submodule add https://github.com/TheMyceliumOfAntan/Qomicex.Avalonia.git
```

### 添加对 Qomicex.Core 的引用

接下来，在 Visual Studio 的 **解决方案资源管理器** 视图中，右键点击位于树状图顶层的解决方案名称。
并选择 **“添加”-“现有项目”**，并在文件浏览窗口中找到刚刚克隆的 Qomicex.Avalonia 项目文件夹中的 **Qomicex.Core.csproj**。

接着，在 **解决方案资源管理器** 找到您需要引用 Qomicex.Core 的项目，并右键单击，选择 **“添加”-“项目引用”**。
最后在弹出窗口中勾选 Qomicex.Core 即可完成对其的引用。

## 使用前配置

### 修改默认连接数

在使用 Qomicex.Core 之前，您需要在程序的入口点（通常是 **App.xaml.cs** 或 **Program.cs**）
中添加一些代码来初始化 Qomicex.Core 的相关服务。

由于 .NET 运行时默认的最大连接数限制，在使用 Qomicex.Core 下载模块时可能会遭遇性能瓶颈。
因此，您需要在入口处添加下面的代码来修改默认的最大连接数：

```csharp
using System.Net;

ServicePointManager.DefaultConnectionLimit = 512;
```

### 初始化下载服务

在初始化下载服务时您可以选择自定义请求时所使用的 User Agent（默认为 "QomicexCore"）。

```csharp
// 可选：配置下载服务
HttpClientHelper.Ua = "MyCustomUserAgent";
```

### 配置微软登录验证器

关于 Azure Active Directory 应用具体的注册方法请参考 Microsoft 官方文档。

::: tip
在配置微软验证器前，您需要在 Azure 注册您的应用，并对其进行正确的配置。
在您完成配置之后，您会获得一串 Client ID。

相关资料：

- [Azure 官网](https://azure.microsoft.com/zh-cn/)
- [设备代码流](https://learn.microsoft.com/zh-cn/azure/active-directory/develop/scenario-desktop-acquire-token-device-code-flow?tabs=dotnet)

:::

::: warning
CLIENT ID 为敏感的个人凭据，请妥善保存 CLIENT ID 并不要将其泄露给其他人。
:::

```csharp
using Qomicex.Core.Modules.Helpers.Account.Microsoft;

MicrosoftAuthenticator.Configure(new MicrosoftAuthenticatorAPISettings
{
    ClientId = "[YOUR CLIENT ID]",
    TenentId = "consumers",
    Scopes = new[] { "XboxLive.signin", "offline_access", "openid", "profile", "email" }
});
```

在取得 Client ID 后，将 **[YOUR CLIENT ID]** 替换为您的 Client ID。

### 配置 CurseForge API 服务（可选）

该服务为可选项目，如果您没有使用任何 CurseForge 相关服务，您可以忽略这个步骤。

::: tip
在使用 CurseForge 相关服务前，您需要准备 CurseForge 官方下发的 API KEY。
如果您还没有，请前往 [申请页面 - CurseForge](https://support.curseforge.com/en/support/solutions/articles/9000208346-about-the-curseforge-api-and-how-to-apply-for-a-key)
来获得您的 API KEY。
:::

::: warning
API KEY 为敏感的个人凭据，请妥善保存 API KEY 并不要将其泄露给其他人。
:::

```csharp
using Qomicex.Core.Modules.Helpers.Resources.Expansion.CurseForge;

CurseForgeAPIHelper.SetApiKey("[YOUR API KEY]");
```

将 **[YOUR API KEY]** 替换为您从 CurseForge 官方获取的 API KEY。

## 项目配置

### 应用程序清单文件

为了确保 Qomicex.Core 能够正常运行，您需要确保应用程序清单文件（app.manifest）包含以下配置：

```xml
<?xml version="1.0" encoding="utf-8"?>
<assembly manifestVersion="1.0" xmlns="urn:schemas-microsoft-com:asm.v1">
  <assemblyIdentity version="1.0.0.0" name="MyMinecraftLauncher"/>
  <trustInfo xmlns="urn:schemas-microsoft-com:asm.v2">
    <security>
      <requestedPrivileges xmlns="urn:schemas-microsoft-com:asm.v3">
        <requestedExecutionLevel level="requireAdministrator" uiAccess="false" />
      </requestedPrivileges>
    </security>
  </trustInfo>
  <compatibility xmlns="urn:schemas-microsoft-com:compatibility.v1">
    <application>
      <supportedOS Id="{8e0f7a12-bfb3-4fe8-b9a5-48fd50a15a9a}"/>
    </application>
  </compatibility>
</assembly>
```

### 构建配置

建议您在项目属性中进行以下配置：

1. **目标平台**：选择 "Any CPU" 并取消勾选 "Prefer 32-bit"
2. **目标框架**：选择 ".NET 8.0" 或更高版本
3. **输出类型**：选择 "Windows 应用程序"（如果是 GUI 应用）或 "控制台应用程序"（如果是命令行工具）

## 测试配置

为了确保您的应用程序能够正常工作，建议您在开发过程中进行以下测试：

1. 测试网络连接
2. 测试资源下载功能
3. 测试游戏启动功能
4. 测试不同版本的 Minecraft 兼容性
5. 测试不同操作系统的兼容性

## 常见问题

### 无法找到 Qomicex.Core 命名空间

确保您已经正确安装了 Qomicex.Core NuGet 包，并且项目引用已正确添加。

### 程序崩溃或无法启动

检查以下几个方面：

1. 确保您的应用程序具有足够的权限
2. 确保您的网络连接正常
3. 检查应用程序日志文件以获取详细错误信息
4. 尝试以管理员身份运行应用程序

### 资源下载失败

检查以下几个方面：

1. 确保您的网络连接正常
2. 尝试使用不同的资源源
3. 检查防火墙或安全软件是否阻止了下载请求
4. 尝试调整下载超时时间

### 游戏启动失败

检查以下几个方面：

1. 确保您已经正确安装了 Java
2. 检查 Java 路径是否正确
3. 检查游戏资源是否完整
4. 尝试调整内存分配
