# Microsoft 账户认证流程详解

> 详细说明微软正版登录的 OAuth 2.0 设备流认证流程。

---

## 概述

Microsoft 类实现了完整的微软 Xbox Live 认证流程，采用 OAuth 2.0 设备流（Device Flow）方式。由于 Minecraft 正版账户需要通过微软 Xbox Live 进行身份验证，整个流程包含多个步骤。

---

## 认证流程图

```
┌─────────────┐     1. OAuthLogin()     ┌─────────────────┐
│   应用程序   │ ───────────────────────→ │   微软登录服务    │
│  (启动器)   │                          │  (设备流端点)    │
└─────────────┘                          └─────────────────┘
       ↑                                         │
       │                                         │ 2. 返回 device_code
       │                                         │    user_code
       │                                         │    verification_uri
       │                                         ↓
       │                                ┌─────────────────┐
       │                                │   用户浏览器     │
       │                                │  (访问验证URI   │
       │                                │   输入用户代码)  │
       │                                └─────────────────┘
       │                                         │
       │                                         │ 3. 用户授权完成
       │                                         │
       │     4. 轮询 GetUserAuthorizationState() │
       │ ←────────────────────────────────────────
       │           (带间隔轮询直到授权完成)
       │
       │ 5. 返回 access_token, refresh_token
       │
       ↓
┌─────────────┐
│  获取令牌   │ ──→ 6. GetUserInfo() ──→ 返回账户信息
│  (后续API)  │       (Xbox Live + XSTS
└─────────────┘        + Minecraft API)
```

---

## 核心方法说明

### 1. OAuthLogin - 获取设备代码

**作用：** 向微软 OAuth 服务注册设备，获取设备代码和用户代码。

**返回值：** `OAuthResponse`
- `DeviceCode`：设备代码（用于后续轮询）
- `UserCode`：用户代码（用户需要在浏览器中输入）
- `VerificationUri`：验证地址（用户需要访问的 URL）
- `ExpiresIn`：过期时间（秒）
- `Interval`：轮询间隔（秒）

**示例：**
```csharp
var microsoft = new Microsoft("your-client-id");
var oauth = await microsoft.OAuthLogin();

Console.WriteLine($"请访问: {oauth.VerificationUri}");
Console.WriteLine($"输入代码: {oauth.UserCode}");
Console.WriteLine($"代码将在 {oauth.ExpiresIn} 秒后过期");
```

---

### 2. GetUserAuthorizationState - 轮询授权状态 ⭐重要

**作用：** 轮询检查用户是否已完成授权。**这是一个阻塞方法，需要在外部套循环进行轮询。**

**重要说明：**
- 这个方法**单次调用**只会发起一次 HTTP 请求
- 如果用户尚未完成授权，会返回包含 `error` 的响应（通常是 `authorization_pending`）
- **必须在外部使用循环**，按照 `OAuthResponse.Interval` 指定的时间间隔进行轮询
- 直到用户完成授权或超时

**正确用法示例：**
```csharp
var oauth = await microsoft.OAuthLogin();

Console.WriteLine("请在浏览器中完成授权...");
Console.WriteLine($"访问: {oauth.VerificationUri}");
Console.WriteLine($"输入代码: {oauth.UserCode}");

// ⭐ 关键：使用循环进行轮询，直到授权完成
Dictionary<string, string>? authState = null;
int maxAttempts = oauth.ExpiresIn / oauth.Interval; // 根据过期时间计算最大尝试次数

for (int attempt = 0; attempt < maxAttempts; attempt++)
{
    // 等待指定的间隔时间
    await Task.Delay(TimeSpan.FromSeconds(oauth.Interval));

    // 检查授权状态
    authState = await microsoft.GetUserAuthorizationState(oauth);

    // 检查是否授权成功
    if (authState.ContainsKey("access_token"))
    {
        Console.WriteLine("✓ 授权成功！");
        break;
    }

    // 检查错误类型
    if (authState.ContainsKey("error"))
    {
        string error = authState["error"];

        if (error == "authorization_pending")
        {
            // 用户还未完成授权，继续轮询
            Console.WriteLine($"等待授权... ({attempt + 1}/{maxAttempts})");
            continue;
        }
        else if (error == "slow_down")
        {
            // 请求过快，增加等待时间
            Console.WriteLine("请求过快，减慢速度...");
            await Task.Delay(TimeSpan.FromSeconds(5));
        }
        else if (error == "expired_token")
        {
            // 设备代码已过期
            Console.WriteLine("✗ 设备代码已过期，请重新开始登录流程");
            throw new Exception("Device code expired");
        }
        else
        {
            // 其他错误
            Console.WriteLine($"✗ 授权错误: {error}");
            throw new Exception($"Authorization failed: {error}");
        }
    }
}

if (authState == null || !authState.ContainsKey("access_token"))
{
    throw new Exception("授权超时或失败");
}

// 使用 access_token 获取用户信息
var account = await microsoft.GetUserInfo(
    authState["access_token"],
    authState["refresh_token"]
);

Console.WriteLine($"欢迎, {account.Name}!");
```

---

### 3. GetUserInfo - 获取用户信息

**作用：** 使用访问令牌获取用户的 Minecraft 账户信息。

**流程：**
1. Xbox Live 身份验证
2. XSTS 令牌获取
3. Minecraft 服务认证
4. 游戏所有权验证
5. 用户信息获取

**返回值：** `DataModules.DataDetails.Account`

---

## 完整示例代码

```csharp
using Qomicex.Core.Modules.Helpers.Account;

public class MicrosoftAuthExample
{
    public async Task<DataModules.DataDetails.Account> LoginAsync(string clientId)
    {
        var microsoft = new Microsoft(clientId);

        // 步骤 1: 获取设备代码
        var oauth = await microsoft.OAuthLogin();

        Console.WriteLine("=== Microsoft 正版登录 ===");
        Console.WriteLine($"请访问: {oauth.VerificationUri}");
        Console.WriteLine($"输入代码: {oauth.UserCode}");
        Console.WriteLine("等待授权中...");

        // 步骤 2: 轮询授权状态
        Dictionary<string, string> authState = null;
        int maxAttempts = oauth.ExpiresIn / oauth.Interval;

        for (int i = 0; i < maxAttempts; i++)
        {
            await Task.Delay(TimeSpan.FromSeconds(oauth.Interval));

            authState = await microsoft.GetUserAuthorizationState(oauth);

            if (authState.ContainsKey("access_token"))
            {
                Console.WriteLine("✓ 授权成功！");
                break;
            }

            if (authState.TryGetValue("error", out var error))
            {
                if (error == "authorization_pending")
                {
                    Console.WriteLine($"等待授权... ({i + 1}/{maxAttempts})");
                    continue;
                }

                throw new Exception($"授权失败: {error}");
            }
        }

        if (authState?.ContainsKey("access_token") != true)
        {
            throw new Exception("授权超时");
        }

        // 步骤 3: 获取用户信息
        var account = await microsoft.GetUserInfo(
            authState["access_token"],
            authState["refresh_token"]
        );

        Console.WriteLine($"\n登录成功！");
        Console.WriteLine($"用户名: {account.Name}");
        Console.WriteLine($"UUID: {account.Uuid}");

        return account;
    }
}
```

---

## 常见错误及解决方案

| 错误代码 | 说明 | 解决方案 |
|---------|------|---------|
| `authorization_pending` | 用户尚未完成授权 | 继续轮询，等待用户完成授权 |
| `slow_down` | 请求过快 | 增加轮询间隔时间 |
| `expired_token` | 设备代码已过期 | 重新开始登录流程 |
| `access_denied` | 用户拒绝授权 | 提示用户需要同意授权才能继续 |
| `invalid_grant` | 授权无效 | 检查客户端 ID 是否正确 |

---

## 下一步

- [账户模块概述](./README.md) - 了解所有账户认证方式
- [Yggdrasil 外置登录](./Yggdrasil-Auth.md) - 了解外置登录认证
