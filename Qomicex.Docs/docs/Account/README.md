# 账户模块 (Account)

> 提供多种 Minecraft 账户认证方式，支持微软正版、Yggdrasil 外置登录和统一通行证。

---

## 概述

账户模块为 Qomicex.Core 提供了完整的 Minecraft 账户认证解决方案，支持三种主流的认证方式：

```
Account
├── Microsoft      # 微软正版账户（Xbox Live）
├── Yggdrasil      # Yggdrasil 外置登录
└── Tongyi         # 统一通行证
```

---

## 命名空间

```csharp
using Qomicex.Core.Modules.Helpers.Account;
```

---

## Microsoft 类

微软正版账户认证，支持 OAuth 2.0 设备流认证流程。

### 说明

Microsoft 类实现了完整的微软 Xbox Live 认证流程，包括：
1. 获取设备代码
2. 用户授权
3. Xbox Live 身份验证
4. XSTS 令牌获取
5. Minecraft 服务认证
6. 游戏所有权验证

### 嵌套类

#### OAuthResponse

OAuth 设备流响应。

```csharp
public class OAuthResponse
{
    public string DeviceCode = string.Empty;      // 设备代码
    public string UserCode = string.Empty;        // 用户代码（用户需要输入）
    public string VerificationUri = string.Empty; // 验证 URI
    public int ExpiresIn { get; set; }            // 过期时间（秒）
    public int Interval { get; set; }             // 轮询间隔（秒）
}
```

### 方法

#### OAuthLogin

启动 OAuth 设备流登录，获取设备代码。

```csharp
public async Task<OAuthResponse> OAuthLogin()
```

**返回值：** `OAuthResponse` - 包含设备代码和用户代码的响应

**示例：**
```csharp
var microsoft = new Microsoft("your-client-id");

// 获取设备代码
var oauthResponse = await microsoft.OAuthLogin();

Console.WriteLine("请在浏览器中访问以下地址并输入代码：");
Console.WriteLine($"URI: {oauthResponse.VerificationUri}");
Console.WriteLine($"Code: {oauthResponse.UserCode}");

// 等待用户授权
var authState = await microsoft.GetUserAuthorizationState(oauthResponse);

if (authState.ContainsKey("access_token"))
{
    Console.WriteLine("授权成功！");
    var accessToken = authState["access_token"];
    var refreshToken = authState["refresh_token"];

    // 获取用户信息
    var account = await microsoft.GetUserInfo(accessToken, refreshToken);
    Console.WriteLine($"欢迎，{account.Name}!");
}
```

---

#### GetUserAuthorizationState

获取用户授权状态。

```csharp
public async Task<Dictionary<string, string>> GetUserAuthorizationState(OAuthResponse oAuthResponse)
```

**参数：**
| 参数名 | 类型 | 说明 |
|--------|------|------|
| `oAuthResponse` | `OAuthResponse` | OAuthLogin 返回的响应 |

**返回值：** `Dictionary<string, string>` - 包含 `access_token` 和 `refresh_token` 的字典

---

#### GetUserInfo

使用访问令牌获取用户信息。

```csharp
public async Task<DataModules.DataDetails.Account> GetUserInfo(string accessToken, string refreshToken)
```

**参数：**
| 参数名 | 类型 | 说明 |
|--------|------|------|
| `accessToken` | `string` | 访问令牌 |
| `refreshToken` | `string` | 刷新令牌 |

**返回值：** `DataModules.DataDetails.Account` - 账户信息

**完整的认证流程：**
```csharp
public async Task<DataModules.DataDetails.Account> AuthenticateMicrosoftAsync(string clientId)
{
    var microsoft = new Microsoft(clientId);

    // 1. 获取设备代码
    var oauth = await microsoft.OAuthLogin();

    // 2. 提示用户授权
    Console.WriteLine($"请访问 {oauth.VerificationUri} 并输入代码: {oauth.UserCode}");

    // 3. 等待授权完成
    var authState = await microsoft.GetUserAuthorizationState(oauth);

    if (!authState.ContainsKey("access_token"))
    {
        throw new Exception("授权失败");
    }

    // 4. 获取用户信息
    var account = await microsoft.GetUserInfo(
        authState["access_token"],
        authState["refresh_token"]
    );

    return account;
}
```

---

## Yggdrasil 类

Yggdrasil 外置登录认证，支持自定义验证服务器（如 LittleSkin 等）。

### 说明

Yggdrasil 是 Mojang 官方使用的账户认证协议，许多第三方验证服务器也实现了这个协议。通过外置登录，用户可以使用自定义的账户系统登录 Minecraft。

### 构造函数

```csharp
public Yggdrasil(string baseUrl, string email, string password)
```

**参数：**
| 参数名 | 类型 | 说明 |
|--------|------|------|
| `baseUrl` | `string` | Yggdrasil 服务器基础 URL |
| `email` | `string` | 用户邮箱 |
| `password` | `string` | 用户密码 |

**示例：**
```csharp
// 使用 LittleSkin 外置登录
var yggdrasil = new Yggdrasil(
    baseUrl: "https://littleskin.cn/api/yggdrasil",
    email: "user@example.com",
    password: "password123"
);

// 认证
var accounts = await yggdrasil.AuthenticateAsync();

foreach (var account in accounts)
{
    Console.WriteLine($"登录成功: {account.Name}");
    Console.WriteLine($"UUID: {account.Uuid}");
    Console.WriteLine($"AccessToken: {account.AccessToken}");
}
```

---

### 方法

#### AuthenticateAsync

使用提供的凭据在 Yggdrasil 服务器上验证用户身份。

```csharp
public async Task<List<YggdrasilAccount>> AuthenticateAsync(CancellationToken cancellationToken = default)
```

**返回值：** `List<YggdrasilAccount>` - 与已验证用户关联的账户列表

---

#### RefreshTokenAsync

为指定的 Yggdrasil 账户刷新访问令牌。

```csharp
public async Task<YggdrasilAccount> RefreshTokenAsync(YggdrasilAccount account, CancellationToken cancellationToken = default)
```

---

#### ValidateTokenAsync

验证 Yggdrasil 账户中的令牌是否仍然有效。

```csharp
public async Task<bool> ValidateTokenAsync(YggdrasilAccount account, CancellationToken cancellationToken = default)
```

---

#### InvalidateTokenAsync

使 Yggdrasil 账户中的令牌失效。

```csharp
public async Task InvalidateTokenAsync(YggdrasilAccount account, CancellationToken cancellationToken = default)
```

---

### YggdrasilAccount 类

Yggdrasil 账户信息。

```csharp
public class YggdrasilAccount
{
    public string? AccessToken { get; set; }      // 访问令牌
    public string? ClientToken { get; set; }      // 客户端令牌
    public string? Uuid { get; set; }           // 角色 UUID（不含连字符）
    public string? Name { get; set; }             // 角色名称
    public string? UserId { get; set; }         // 用户 ID
    public string? UserType { get; set; }         // 用户类型
    public bool IsExpired { get; set; }          // 令牌是否已过期
    public DateTimeOffset IssuedAt { get; set; }  // 令牌签发时间

    // 根据指定的有效期检查令牌是否过期
    public bool CheckExpiration(TimeSpan tokenLifetime)
}
```

---

## Tongyi 类

统一通行证认证，支持第三方统一验证平台。

### 说明

统一通行证是一种集中式的账户认证系统，允许用户使用一个账户登录多个支持该平台的服务。

### 构造函数

```csharp
public Tongyi(string serverId, string email, string password)
```

**参数：**
| 参数名 | 类型 | 说明 |
|--------|------|------|
| `serverId` | `string` | 统一通行证服务器 ID |
| `email` | `string` | 用户邮箱 |
| `password` | `string` | 用户密码 |

---

### 方法

#### LoginAsync

使用提供的凭据登录统一通行证。

```csharp
public async Task<TongyiAccount> LoginAsync(string username, string password)
```

**返回值：** `TongyiAccount` - 统一通行证账户信息

---

#### AuthenticateAsync

验证用户身份。

```csharp
public async Task<List<TongyiAccount>> AuthenticateAsync(CancellationToken cancellationToken = default)
```

---

#### RefreshTokenAsync

刷新访问令牌。

```csharp
public async Task<TongyiAccount> RefreshTokenAsync(TongyiAccount account, CancellationToken cancellationToken = default)
```

---

#### ValidateTokenAsync

验证令牌是否有效。

```csharp
public async Task<bool> ValidateTokenAsync(TongyiAccount account, CancellationToken cancellationToken = default)
```

---

#### InvalidateTokenAsync

使令牌失效。

```csharp
public async Task InvalidateTokenAsync(TongyiAccount account, CancellationToken cancellationToken = default)
```

---

### TongyiAccount 类

统一通行证账户信息。

```csharp
public class TongyiAccount
{
    public string? AccessToken { get; set; }      // 访问令牌
    public string? ClientToken { get; set; }      // 客户端令牌
    public string? Uuid { get; set; }               // 角色 UUID（不含连字符）
    public string? Name { get; set; }             // 角色名称
    public string? UserId { get; set; }           // 用户 ID
    public string? UserType { get; set; }          // 用户类型
    public bool IsExpired { get; set; }           // 令牌是否已过期
    public DateTimeOffset IssuedAt { get; set; }  // 令牌签发时间

    // 根据指定的有效期检查令牌是否过期
    public bool CheckExpiration(TimeSpan tokenLifetime)
}
```

---

## 完整使用示例

### 微软正版登录完整示例

```csharp
using Qomicex.Core.Modules.Helpers.Account;

public async Task MicrosoftLoginExample()
{
    // 1. 创建 Microsoft 实例（需要注册 Azure AD 应用获取 ClientId）
    var microsoft = new Microsoft("your-azure-ad-client-id");

    // 2. 获取设备代码
    var oauth = await microsoft.OAuthLogin();

    // 3. 提示用户授权
    Console.WriteLine("=== 微软正版登录 ===");
    Console.WriteLine($"请访问: {oauth.VerificationUri}");
    Console.WriteLine($"输入代码: {oauth.UserCode}");
    Console.WriteLine("等待授权中...");

    // 4. 等待授权完成
    var authState = await microsoft.GetUserAuthorizationState(oauth);

    if (!authState.ContainsKey("access_token"))
    {
        Console.WriteLine("授权失败或超时");
        return;
    }

    // 5. 获取用户信息
    var account = await microsoft.GetUserInfo(
        authState["access_token"],
        authState["refresh_token"]
    );

    // 6. 保存账户信息
    Console.WriteLine($"\n登录成功！");
    Console.WriteLine($"用户名: {account.Name}");
    Console.WriteLine($"UUID: {account.Uuid}");
    Console.WriteLine($"登录方式: {account.LoginMethod}");

    // 7. 刷新令牌（当 access_token 即将过期时）
    // var refreshedAccount = await microsoft.RefreshUserInfo(account.RefreshToken);
}
```

### 外置登录示例（LittleSkin）

```csharp
using Qomicex.Core.Modules.Helpers.Account;

public async Task LittleSkinLoginExample()
{
    // LittleSkin 的 Yggdrasil API 地址
    const string littleskinApi = "https://littleskin.cn/api/yggdrasil";

    // 创建 Yggdrasil 实例
    using var yggdrasil = new Yggdrasil(
        baseUrl: littleskinApi,
        email: "user@example.com",
        password: "password123"
    );

    try
    {
        // 认证
        var accounts = await yggdrasil.AuthenticateAsync();

        if (accounts.Count == 0)
        {
            Console.WriteLine("认证失败：没有可用的角色");
            return;
        }

        // 选择第一个角色（或让用户选择）
        var account = accounts.First();

        Console.WriteLine("外置登录成功！");
        Console.WriteLine($"角色名: {account.Name}");
        Console.WriteLine($"UUID: {account.Uuid}");
        Console.WriteLine($"AccessToken: {account.AccessToken.Substring(0, 16)}...");

        // 保存账户信息
        var accountData = new DataModules.DataDetails.Account
        {
            Name = account.Name,
            Uuid = account.Uuid,
            Token = account.AccessToken,
            AccessToken = account.AccessToken,
            RefreshToken = account.AccessToken, // Yggdrasil 通常使用相同的令牌刷新
            LoginMethod = "Yggdrasil"
        };

        // 验证令牌是否有效
        bool isValid = await yggdrasil.ValidateTokenAsync(account);
        Console.WriteLine($"令牌有效性: {isValid}");
    }
    catch (YggdrasilException ex)
    {
        Console.WriteLine($"外置登录失败: {ex.Message}");
        Console.WriteLine($"错误代码: {ex.ErrorCode}");
    }
}
```

### 统一通行证示例

```csharp
using Qomicex.Core.Modules.Helpers.Account;

public async Task TongyiLoginExample()
{
    // 创建统一通行证实例
    using var tongyi = new Tongyi(
        serverId: "your-server-id",
        email: "user@example.com",
        password: "password123"
    );

    try
    {
        // 认证
        var accounts = await tongyi.AuthenticateAsync();

        if (accounts.Count == 0)
        {
            Console.WriteLine("认证失败");
            return;
        }

        var account = accounts.First();

        Console.WriteLine("统一通行证登录成功！");
        Console.WriteLine($"角色名: {account.Name}");
        Console.WriteLine($"UUID: {account.Uuid}");

        // 转换为标准账户格式
        var accountData = new DataModules.DataDetails.Account
        {
            Name = account.Name,
            Uuid = account.Uuid,
            Token = account.AccessToken,
            AccessToken = account.AccessToken,
            RefreshToken = account.RefreshToken,
            LoginMethod = "Tongyi"
        };
    }
    catch (Exception ex)
    {
        Console.WriteLine($"统一通行证登录失败: {ex.Message}");
    }
}
```

---

## 账户数据结构

所有认证方式最终都转换为统一的 `DataModules.DataDetails.Account` 格式：

```csharp
public class Account
{
    public string Name = string.Empty;           // 玩家名称
    public string Uuid = string.Empty;           // 玩家 UUID
    public string Token = string.Empty;          // 访问令牌（兼容字段）
    public string AccessToken = "0";            // OAuth 访问令牌
    public string RefreshToken = string.Empty;   // OAuth 刷新令牌
    public string LoginMethod = "Legacy";       // 登录方式
}
```

---

## 总结

账户模块为 Qomicex.Core 提供了完整的账户认证解决方案：

1. **Microsoft** - 完整的微软正版登录流程，支持 Xbox Live 和 Minecraft 服务验证
2. **Yggdrasil** - 支持任意 Yggdrasil 兼容服务器的外置登录
3. **Tongyi** - 统一通行证集成

所有认证方式都返回统一的账户数据结构，方便上层应用处理。

---

## 下一步

- [启动器详解](../Launcher/README.md) - 学习如何使用账户启动游戏
- [数据模块详解](../DataModules/README.md) - 了解账户数据结构
