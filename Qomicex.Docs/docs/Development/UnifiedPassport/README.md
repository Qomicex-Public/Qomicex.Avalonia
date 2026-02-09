# 统一通行证登录

## 概述

Qomicex.Core 提供了统一通行证登录系统，允许用户使用多种账号系统登录 Minecraft，包括 Microsoft 账号、Yggdrasil 账号和离线模式。统一通行证系统简化了登录流程，提供了一致的 API 接口。

## 核心组件

### 1. IAuthenticator 接口

所有验证器都实现了 `IAuthenticator` 接口，提供了统一的认证方法。

```csharp
using Qomicex.Core.Modules.Helpers.Account;

public interface IAuthenticator
{
    Task<AuthenticationResult> AuthenticateAsync();
}
```

### 2. AuthenticationResult 类

`AuthenticationResult` 类包含认证结果信息。

```csharp
using Qomicex.Core.Modules.Helpers.Account;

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

## 使用统一通行证登录

### 1. 离线模式登录

```csharp
using Qomicex.Core.Modules.Helpers.Account;
using Qomicex.Core.Modules.Helpers.Account.Offline;

// 创建离线验证器
var authenticator = new OfflineAuthenticator
{
    Username = "Player" // 自定义玩家名称
};

// 执行验证
var result = await authenticator.AuthenticateAsync();

if (result.IsSuccess)
{
    Console.WriteLine($"登录成功！玩家名称: {result.PlayerName}");
    Console.WriteLine($"UUID: {result.UUID}");
}
else
{
    Console.WriteLine($"登录失败: {result.ErrorMessage}");
}
```

### 2. Yggdrasil 认证（Mojang 账号）

```csharp
using Qomicex.Core.Modules.Helpers.Account;
using Qomicex.Core.Modules.Helpers.Account.Yggdrasil;

// 创建 Yggdrasil 验证器
var authenticator = new YggdrasilAuthenticator
{
    Username = "your-email@example.com", // 您的邮箱或用户名
    Password = "your-password" // 您的密码
};

// 执行验证
var result = await authenticator.AuthenticateAsync();

if (result.IsSuccess)
{
    Console.WriteLine($"登录成功！玩家名称: {result.PlayerName}");
    Console.WriteLine($"UUID: {result.UUID}");
    Console.WriteLine($"访问令牌: {result.AccessToken}");
}
else
{
    Console.WriteLine($"登录失败: {result.ErrorMessage}");
}
```

### 3. Microsoft 账号认证

```csharp
using Qomicex.Core.Modules.Helpers.Account;
using Qomicex.Core.Modules.Helpers.Account.Microsoft;

// 创建 Microsoft 验证器
var authenticator = new MicrosoftAuthenticator();

// 执行验证
var result = await authenticator.AuthenticateAsync();

if (result.IsSuccess)
{
    Console.WriteLine($"登录成功！玩家名称: {result.PlayerName}");
    Console.WriteLine($"UUID: {result.UUID}");
    Console.WriteLine($"访问令牌: {result.AccessToken}");
}
else
{
    Console.WriteLine($"登录失败: {result.ErrorMessage}");
}
```

## 高级功能

### 1. 自动选择验证器

```csharp
using Qomicex.Core.Modules.Helpers.Account;

public async Task<AuthenticationResult> AutoAuthenticateAsync()
{
    // 尝试使用 Microsoft 账号登录
    try
    {
        var authenticator = new MicrosoftAuthenticator();
        var result = await authenticator.AuthenticateAsync();

        if (result.IsSuccess)
            return result;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Microsoft 账号登录失败: {ex.Message}");
    }

    // 尝试使用 Yggdrasil 认证
    try
    {
        var authenticator = new YggdrasilAuthenticator
        {
            Username = "your-email@example.com",
            Password = "your-password"
        };
        var result = await authenticator.AuthenticateAsync();

        if (result.IsSuccess)
            return result;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Yggdrasil 认证失败: {ex.Message}");
    }

    // 使用离线模式登录
    var offlineAuthenticator = new OfflineAuthenticator
    {
        Username = "Player"
    };
    return await offlineAuthenticator.AuthenticateAsync();
}
```

### 2. 令牌刷新

```csharp
using Qomicex.Core.Modules.Helpers.Account;
using Qomicex.Core.Modules.Helpers.Account.Microsoft;

// 刷新 Microsoft 访问令牌
var authenticator = new MicrosoftAuthenticator();
var refreshResult = await authenticator.RefreshTokenAsync(
    "old-access-token",
    "client-token",
    "refresh-token"
);

if (refreshResult.IsSuccess)
{
    Console.WriteLine($"令牌刷新成功！新访问令牌: {refreshResult.AccessToken}");
}
else
{
    Console.WriteLine($"令牌刷新失败: {refreshResult.ErrorMessage}");
}
```

### 3. 令牌验证

```csharp
using Qomicex.Core.Modules.Helpers.Account;
using Qomicex.Core.Modules.Helpers.Account.Microsoft;

// 验证 Microsoft 访问令牌
var authenticator = new MicrosoftAuthenticator();
var validateResult = await authenticator.ValidateTokenAsync("access-token");

if (validateResult.IsSuccess)
{
    Console.WriteLine("令牌有效！");
}
else
{
    Console.WriteLine($"令牌无效: {validateResult.ErrorMessage}");
}
```

### 4. 登出

```csharp
using Qomicex.Core.Modules.Helpers.Account;
using Qomicex.Core.Modules.Helpers.Account.Microsoft;

var authenticator = new MicrosoftAuthenticator();
var logoutResult = await authenticator.LogoutAsync("access-token", "client-token");

if (logoutResult.IsSuccess)
{
    Console.WriteLine("登出成功！");
}
else
{
    Console.WriteLine($"登出失败: {logoutResult.ErrorMessage}");
}
```

## 统一通行证管理

### 1. 存储和加载用户凭证

```csharp
using Qomicex.Core.Modules.Helpers.Account;
using Qomicex.Core.Modules.Helpers.Account.Microsoft;

// 存储用户凭证
public void SaveCredentials(AuthenticationResult result)
{
    var credentials = new
    {
        PlayerName = result.PlayerName,
        UUID = result.UUID,
        AccessToken = result.AccessToken,
        ClientToken = result.ClientToken,
        RefreshToken = result.RefreshToken,
        ExpiresAt = DateTime.Now.AddSeconds(result.ExpiresIn)
    };

    var json = JsonConvert.SerializeObject(credentials);
    File.WriteAllText("credentials.json", json);
}

// 加载用户凭证
public AuthenticationResult LoadCredentials()
{
    if (!File.Exists("credentials.json"))
        return null;

    var json = File.ReadAllText("credentials.json");
    dynamic credentials = JsonConvert.DeserializeObject(json);

    return new AuthenticationResult
    {
        IsSuccess = true,
        PlayerName = credentials.PlayerName,
        UUID = credentials.UUID,
        AccessToken = credentials.AccessToken,
        ClientToken = credentials.ClientToken,
        RefreshToken = credentials.RefreshToken,
        ExpiresIn = (int)(DateTime.Parse(credentials.ExpiresAt.ToString()) - DateTime.Now).TotalSeconds
    };
}
```

### 2. 凭证自动刷新

```csharp
using Qomicex.Core.Modules.Helpers.Account;
using Qomicex.Core.Modules.Helpers.Account.Microsoft;

public async Task<AuthenticationResult> AutoRefreshCredentialsAsync()
{
    var credentials = LoadCredentials();

    if (credentials == null)
    {
        return await new OfflineAuthenticator { Username = "Player" }.AuthenticateAsync();
    }

    // 检查凭证是否已过期或即将过期
    if (credentials.ExpiresIn < 300) // 少于 5 分钟
    {
        try
        {
            var authenticator = new MicrosoftAuthenticator();
            var refreshResult = await authenticator.RefreshTokenAsync(
                credentials.AccessToken,
                credentials.ClientToken,
                credentials.RefreshToken
            );

            if (refreshResult.IsSuccess)
            {
                SaveCredentials(refreshResult);
                return refreshResult;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"凭证刷新失败: {ex.Message}");
        }
    }

    return credentials;
}
```

## 常见问题

### 1. Microsoft 认证失败

**问题描述**：Microsoft 账号认证时失败。

**解决方案**：

1. 检查网络连接：
```csharp
using System.Net.NetworkInformation;

if (!NetworkInterface.GetIsNetworkAvailable())
{
    Console.WriteLine("网络不可用，请检查网络连接！");
}
```

2. 检查防火墙设置：
```csharp
using System.Diagnostics;

var firewallStatus = await CheckFirewallStatusAsync();
if (!firewallStatus)
{
    Console.WriteLine("防火墙可能阻止了连接，请检查防火墙设置！");
}
```

### 2. Yggdrasil 认证失败

**问题描述**：Yggdrasil (Mojang) 账号认证失败。

**解决方案**：

1. 验证账号密码：
```csharp
var authenticator = new YggdrasilAuthenticator
{
    Username = "your-email@example.com",
    Password = "your-password"
};

var result = await authenticator.AuthenticateAsync();

if (!result.IsSuccess)
{
    Console.WriteLine($"认证失败: {result.ErrorMessage}");
}
```

2. 重置密码：
```csharp
var authenticator = new YggdrasilAuthenticator();
var resetResult = await authenticator.ResetPasswordAsync("your-email@example.com");

if (resetResult.IsSuccess)
{
    Console.WriteLine("密码重置链接已发送到您的邮箱！");
}
```

### 3. 凭证存储安全

**问题描述**：凭证存储可能存在安全风险。

**解决方案**：

1. 使用加密存储：
```csharp
using System.Security.Cryptography;
using System.Text;

public string EncryptString(string text, string key)
{
    var aes = Aes.Create();
    aes.Key = Encoding.UTF8.GetBytes(key.PadRight(32).Substring(0, 32));
    aes.IV = Encoding.UTF8.GetBytes(key.PadRight(16).Substring(0, 16));

    var encryptor = aes.CreateEncryptor();
    var bytes = Encoding.UTF8.GetBytes(text);
    var encrypted = encryptor.TransformFinalBlock(bytes, 0, bytes.Length);

    return Convert.ToBase64String(encrypted);
}

public string DecryptString(string encryptedText, string key)
{
    var aes = Aes.Create();
    aes.Key = Encoding.UTF8.GetBytes(key.PadRight(32).Substring(0, 32));
    aes.IV = Encoding.UTF8.GetBytes(key.PadRight(16).Substring(0, 16));

    var decryptor = aes.CreateDecryptor();
    var bytes = Convert.FromBase64String(encryptedText);
    var decrypted = decryptor.TransformFinalBlock(bytes, 0, bytes.Length);

    return Encoding.UTF8.GetString(decrypted);
}

// 使用示例
var encryptedToken = EncryptString("your-token", "your-secret-key");
var decryptedToken = DecryptString(encryptedToken, "your-secret-key");
```

### 4. 多账号管理

**问题描述**：需要管理多个 Minecraft 账号。

**解决方案**：

1. 使用账号管理器：
```csharp
using Qomicex.Core.Modules.Helpers.Account;
using Qomicex.Core.Modules.Helpers.Account.Microsoft;

public class AccountManager
{
    private List<AccountProfile> _accounts;

    public AccountManager()
    {
        _accounts = LoadAccounts();
    }

    public async Task<AuthenticationResult> SwitchAccountAsync(int index)
    {
        if (index < 0 || index >= _accounts.Count)
            throw new ArgumentOutOfRangeException(nameof(index));

        var account = _accounts[index];

        switch (account.Type)
        {
            case AccountType.Microsoft:
                var microsoftAuth = new MicrosoftAuthenticator();
                // 使用账号数据初始化验证器
                return await microsoftAuth.AuthenticateAsync();

            case AccountType.Yggdrasil:
                var yggdrasilAuth = new YggdrasilAuthenticator
                {
                    Username = account.Username,
                    Password = account.Password // 应存储加密后的密码
                };
                return await yggdrasilAuth.AuthenticateAsync();

            case AccountType.Offline:
                var offlineAuth = new OfflineAuthenticator
                {
                    Username = account.Username
                };
                return await offlineAuth.AuthenticateAsync();

            default:
                throw new NotSupportedException($"不支持的账号类型: {account.Type}");
        }
    }

    public void AddAccount(AccountProfile account)
    {
        _accounts.Add(account);
        SaveAccounts(_accounts);
    }

    public void RemoveAccount(int index)
    {
        _accounts.RemoveAt(index);
        SaveAccounts(_accounts);
    }

    // 其他账号管理方法...
}

public class AccountProfile
{
    public string Username { get; set; }
    public string UUID { get; set; }
    public AccountType Type { get; set; }
    public string Email { get; set; }
    // 其他账号信息...
}

public enum AccountType
{
    Microsoft,
    Yggdrasil,
    Offline
}
```

## 最佳实践

### 1. 错误处理

```csharp
using Qomicex.Core.Modules.Helpers.Account;
using Qomicex.Core.Modules.Helpers.Account.Microsoft;

try
{
    var authenticator = new MicrosoftAuthenticator();
    var result = await authenticator.AuthenticateAsync();

    if (result.IsSuccess)
    {
        Console.WriteLine($"登录成功！玩家名称: {result.PlayerName}");
        SaveCredentials(result);
    }
    else
    {
        Console.WriteLine($"登录失败: {result.ErrorMessage}");
    }
}
catch (AuthenticationException ex)
{
    Console.WriteLine($"认证错误: {ex.Message}");
}
catch (NetworkException ex)
{
    Console.WriteLine($"网络错误: {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"未知错误: {ex.Message}");
}
```

### 2. 用户体验优化

```csharp
using Qomicex.Core.Modules.Helpers.Account;
using Qomicex.Core.Modules.Helpers.Account.Microsoft;

var authenticator = new MicrosoftAuthenticator();

// 显示加载状态
Console.WriteLine("正在进行 Microsoft 账号认证...");

// 启动认证任务
var authTask = authenticator.AuthenticateAsync();

// 显示进度指示器
while (!authTask.IsCompleted)
{
    Console.Write(".");
    await Task.Delay(500);
}

// 获取认证结果
var result = await authTask;

if (result.IsSuccess)
{
    Console.WriteLine("\\n登录成功！");
    Console.WriteLine($"玩家名称: {result.PlayerName}");
}
else
{
    Console.WriteLine($"\\n登录失败: {result.ErrorMessage}");
}
```

### 3. 日志记录

```csharp
using Qomicex.Core.Modules.Helpers.Account;
using Qomicex.Core.Modules.Helpers.Account.Microsoft;

var authenticator = new MicrosoftAuthenticator();

// 记录认证过程
authenticator.OnAuthenticationStateChanged += (state) =>
{
    Console.WriteLine($"认证状态: {state}");
};

authenticator.OnAuthenticationProgressChanged += (progress, message) =>
{
    Console.WriteLine($"认证进度: {progress}% - {message}");
};

var result = await authenticator.AuthenticateAsync();
```
