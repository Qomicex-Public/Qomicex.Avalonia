# 验证模型

在 Qomicex.Core 中，我们已经为开发者实现了您在 Minecraft 开发过程中可能遇到的所有的验证情形。

## 支持列表

|          模型名称           |    适用情形     |
|:-----------------------:|:-----------:|
|  OfflineAuthenticator   |   离线验证模型    |
| YggdrasilAuthenticator  | 适用于旧版本的登录模型 |
| MicrosoftAuthenticator  |  新版的微软验证模型  |

[[toc]]

## OfflineAuthenticator（离线验证模型）

### 概述

离线验证模型是 Qomicex.Core 提供的最简单的验证方式，它不需要任何网络连接或用户凭证。使用该模型可以快速启动游戏，但只能进行单人游戏或局域网游戏。

### 使用方法

```csharp
using Qomicex.Core.Modules.Helpers.Account;
using Qomicex.Core.Modules.Helpers.Account.Offline;

// 创建离线验证器实例
var authenticator = new OfflineAuthenticator
{
    Username = "Player" // 自定义玩家名称
};

try
{
    // 执行验证
    var result = await authenticator.AuthenticateAsync();

    if (result.IsSuccess)
    {
        Console.WriteLine("离线验证成功！");
        Console.WriteLine($"玩家名称: {result.PlayerName}");
        Console.WriteLine($"UUID: {result.UUID}");
    }
    else
    {
        Console.WriteLine($"验证失败: {result.ErrorMessage}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"验证过程中发生错误: {ex.Message}");
}
```

### 特点

- 不需要网络连接
- 不需要用户凭证
- 验证过程非常快速
- 支持自定义玩家名称
- 可以快速启动游戏
- 适用于开发和测试环境

## YggdrasilAuthenticator（旧版登录模型）

### 概述

Yggdrasil 验证模型是 Mojang 官方提供的验证方式，适用于使用 Mojang 账号登录的用户。该验证模型需要网络连接，并使用用户名和密码进行验证。

### 使用方法

```csharp
using Qomicex.Core.Modules.Helpers.Account.Yggdrasil;

// 创建 Yggdrasil 验证器实例
var authenticator = new YggdrasilAuthenticator
{
    Username = "your-email@example.com", // 您的 Mojang 账号
    Password = "your-password" // 您的密码
};

try
{
    // 执行验证
    var result = await authenticator.AuthenticateAsync();

    if (result.IsSuccess)
    {
        Console.WriteLine("Yggdrasil 验证成功！");
        Console.WriteLine($"玩家名称: {result.PlayerName}");
        Console.WriteLine($"UUID: {result.UUID}");
        Console.WriteLine($"访问令牌: {result.AccessToken}");
        Console.WriteLine($"客户端令牌: {result.ClientToken}");
    }
    else
    {
        Console.WriteLine($"验证失败: {result.ErrorMessage}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"验证过程中发生错误: {ex.Message}");
}
```

### 特点

- 支持 Mojang 账号登录
- 需要网络连接
- 支持离线模式（通过访问令牌）
- 支持刷新访问令牌
- 支持验证访问令牌有效性

### 高级功能

```csharp
using Qomicex.Core.Modules.Helpers.Account.Yggdrasil;

// 创建验证器实例
var authenticator = new YggdrasilAuthenticator
{
    Username = "your-email@example.com",
    Password = "your-password"
};

// 验证
var result = await authenticator.AuthenticateAsync();

if (result.IsSuccess)
{
    // 验证访问令牌
    var validateResult = await authenticator.ValidateTokenAsync(result.AccessToken, result.ClientToken);
    Console.WriteLine($"访问令牌有效: {validateResult.IsSuccess}");

    // 刷新访问令牌
    var refreshResult = await authenticator.RefreshTokenAsync(result.AccessToken, result.ClientToken);
    if (refreshResult.IsSuccess)
    {
        Console.WriteLine($"刷新访问令牌成功！");
        Console.WriteLine($"新访问令牌: {refreshResult.AccessToken}");
    }

    // 失效访问令牌
    var invalidateResult = await authenticator.InvalidateTokenAsync(result.AccessToken, result.ClientToken);
    Console.WriteLine($"失效访问令牌成功: {invalidateResult.IsSuccess}");
}
```

## MicrosoftAuthenticator（新版微软验证模型）

### 概述

Microsoft 验证模型是 Mojang 官方推荐的验证方式，适用于使用 Microsoft 账号登录的用户。该验证模型需要网络连接，并使用 Microsoft 账号进行验证。

### 配置

在使用 Microsoft 验证模型之前，您需要先配置您的应用程序：

```csharp
using Qomicex.Core.Modules.Helpers.Account.Microsoft;

// 配置微软验证器
MicrosoftAuthenticator.Configure(new MicrosoftAuthenticatorAPISettings
{
    ClientId = "your-client-id",
    TenentId = "consumers",
    Scopes = new[] { "XboxLive.signin", "offline_access", "openid", "profile", "email" }
});
```

### 使用方法

```csharp
using Qomicex.Core.Modules.Helpers.Account.Microsoft;

// 创建微软验证器实例
var authenticator = new MicrosoftAuthenticator();

try
{
    // 获取授权 URL
    var authUrl = authenticator.GetAuthorizationUrl();
    Console.WriteLine($"请访问以下 URL 进行授权: {authUrl}");

    // 获取用户输入的授权码
    Console.Write("请输入授权码: ");
    var code = Console.ReadLine();

    // 执行验证
    var result = await authenticator.AuthorizeAsync(code);

    if (result.IsSuccess)
    {
        Console.WriteLine("Microsoft 验证成功！");
        Console.WriteLine($"玩家名称: {result.PlayerName}");
        Console.WriteLine($"UUID: {result.UUID}");
        Console.WriteLine($"访问令牌: {result.AccessToken}");
        Console.WriteLine($"刷新令牌: {result.RefreshToken}");
        Console.WriteLine($"过期时间: {result.ExpiresIn} 秒");
    }
    else
    {
        Console.WriteLine($"验证失败: {result.ErrorMessage}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"验证过程中发生错误: {ex.Message}");
}
```

### 特点

- 支持 Microsoft 账号登录
- 需要网络连接
- 支持多因素认证
- 支持刷新访问令牌
- 支持设备代码流（Device Code Flow）

### 设备代码流（Device Code Flow）

```csharp
using Qomicex.Core.Modules.Helpers.Account.Microsoft;

var authenticator = new MicrosoftAuthenticator();

try
{
    // 启动设备代码流
    var deviceCode = await authenticator.StartDeviceCodeFlowAsync();

    Console.WriteLine($"请访问: {deviceCode.VerificationUri}");
    Console.WriteLine($"输入代码: {deviceCode.UserCode}");
    Console.WriteLine($"过期时间: {deviceCode.ExpiresIn} 秒");
    Console.WriteLine($"轮询间隔: {deviceCode.Interval} 秒");

    // 等待用户授权
    var result = await authenticator.WaitForDeviceCodeFlowCompletionAsync(deviceCode);

    if (result.IsSuccess)
    {
        Console.WriteLine("Microsoft 验证成功！");
        Console.WriteLine($"玩家名称: {result.PlayerName}");
        Console.WriteLine($"UUID: {result.UUID}");
        Console.WriteLine($"访问令牌: {result.AccessToken}");
        Console.WriteLine($"刷新令牌: {result.RefreshToken}");
    }
    else
    {
        Console.WriteLine($"验证失败: {result.ErrorMessage}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"验证过程中发生错误: {ex.Message}");
}
```

## 验证结果处理

### 通用验证结果

所有验证器都会返回一个通用的验证结果对象：

```csharp
public class AuthenticationResult
{
    public bool IsSuccess { get; set; }
    public string PlayerName { get; set; }
    public string UUID { get; set; }
    public string AccessToken { get; set; }
    public string ClientToken { get; set; }
    public string RefreshToken { get; set; }
    public int ExpiresIn { get; set; }
    public string ErrorMessage { get; set; }
}
```

### 错误处理

在使用验证器时，您需要处理可能的错误：

```csharp
using Qomicex.Core.Modules.Helpers.Account;

try
{
    var result = await authenticator.AuthenticateAsync();

    if (result.IsSuccess)
    {
        // 验证成功，处理结果
    }
    else
    {
        // 验证失败，显示错误信息
        Console.WriteLine($"验证失败: {result.ErrorMessage}");
    }
}
catch (AuthenticationException ex)
{
    // 处理认证相关异常
    Console.WriteLine($"认证异常: {ex.Message}");
}
catch (NetworkException ex)
{
    // 处理网络异常
    Console.WriteLine($"网络异常: {ex.Message}");
}
catch (Exception ex)
{
    // 处理其他异常
    Console.WriteLine($"其他异常: {ex.Message}");
}
```

## 最佳实践

### 安全存储凭证

在实际应用中，您应该妥善存储用户的凭证信息：

```csharp
using Qomicex.Core.Modules.Helpers.Account;
using System.Security.Cryptography;
using System.Text;

// 加密凭证信息
public static string Encrypt(string text, string key)
{
    // 使用 AES 加密算法
    using var aes = Aes.Create();
    aes.Key = Encoding.UTF8.GetBytes(key.PadRight(32).Substring(0, 32));
    aes.IV = Encoding.UTF8.GetBytes(key.PadRight(16).Substring(0, 16));

    using var encryptor = aes.CreateEncryptor();
    var bytes = Encoding.UTF8.GetBytes(text);
    var encrypted = encryptor.TransformFinalBlock(bytes, 0, bytes.Length);

    return Convert.ToBase64String(encrypted);
}

// 解密凭证信息
public static string Decrypt(string encryptedText, string key)
{
    using var aes = Aes.Create();
    aes.Key = Encoding.UTF8.GetBytes(key.PadRight(32).Substring(0, 32));
    aes.IV = Encoding.UTF8.GetBytes(key.PadRight(16).Substring(0, 16));

    using var decryptor = aes.CreateDecryptor();
    var bytes = Convert.FromBase64String(encryptedText);
    var decrypted = decryptor.TransformFinalBlock(bytes, 0, bytes.Length);

    return Encoding.UTF8.GetString(decrypted);
}

// 使用示例
var encryptedPassword = Encrypt("your-password", "your-secret-key");
// 存储 encryptedPassword

var decryptedPassword = Decrypt(encryptedPassword, "your-secret-key");
// 使用 decryptedPassword 进行验证
```

### 会话管理

您应该正确管理用户的会话：

```csharp
using Qomicex.Core.Modules.Helpers.Account;

// 保存会话信息
public static void SaveSession(AuthenticationResult result)
{
    var session = new
    {
        PlayerName = result.PlayerName,
        UUID = result.UUID,
        AccessToken = result.AccessToken,
        ClientToken = result.ClientToken,
        RefreshToken = result.RefreshToken,
        ExpiresAt = DateTime.Now.AddSeconds(result.ExpiresIn)
    };

    var json = JsonConvert.SerializeObject(session);
    File.WriteAllText("session.json", json);
}

// 加载会话信息
public static AuthenticationResult LoadSession()
{
    if (!File.Exists("session.json"))
        return null;

    var json = File.ReadAllText("session.json");
    var session = JsonConvert.DeserializeObject<dynamic>(json);

    // 检查会话是否过期
    var expiresAt = DateTime.Parse(session.ExpiresAt.ToString());
    if (expiresAt < DateTime.Now)
    {
        File.Delete("session.json");
        return null;
    }

    return new AuthenticationResult
    {
        IsSuccess = true,
        PlayerName = session.PlayerName,
        UUID = session.UUID,
        AccessToken = session.AccessToken,
        ClientToken = session.ClientToken,
        RefreshToken = session.RefreshToken,
        ExpiresIn = (int)(expiresAt - DateTime.Now).TotalSeconds
    };
}

// 使用示例
var existingSession = LoadSession();
if (existingSession != null)
{
    Console.WriteLine($"已登录用户: {existingSession.PlayerName}");
}
else
{
    // 显示登录界面
    var result = await authenticator.AuthenticateAsync();
    SaveSession(result);
}
```
