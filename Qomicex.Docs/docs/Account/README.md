# 账户管理

## 功能概述
Account 模块提供了 Minecraft 账户管理功能，包括 Microsoft 账户登录、Yggdrasil 认证和 Tongyi 账户支持。

## 使用示例

### Microsoft 账户登录

```csharp
using Qomicex.Core.Modules.Helpers.Account.Microsoft;

// 创建 Microsoft 账户实例
var microsoftAccount = new Microsoft();

// 获取授权 URL
string authUrl = microsoftAccount.GetAuthorizationUrl();
Console.WriteLine("请在浏览器中打开以下 URL 进行授权:");
Console.WriteLine(authUrl);
Console.WriteLine("授权完成后，请输入返回的代码:");
string code = Console.ReadLine();

// 完成授权
try
{
    var oauthResponse = await microsoftAccount.AuthorizeAsync(code);
    Console.WriteLine($"访问令牌: {oauthResponse.AccessToken}");
    Console.WriteLine($"刷新令牌: {oauthResponse.RefreshToken}");
    Console.WriteLine($"过期时间: {oauthResponse.ExpiresIn} 秒");

    // 获取用户信息
    var userInfo = await microsoftAccount.GetUserInfoAsync(oauthResponse.AccessToken);
    Console.WriteLine($"用户 ID: {userInfo.Id}");
    Console.WriteLine($"用户名: {userInfo.Gamertag}");
}
catch (Exception ex)
{
    Console.WriteLine($"授权失败: {ex.Message}");
}
```

### Yggdrasil 认证

```csharp
using Qomicex.Core.Modules.Helpers.Account.Yggdrasil;

// 创建 Yggdrasil 账户实例
var yggdrasilAccount = new Yggdrasil();

// 登录账户
string username = "your-username";
string password = "your-password";

try
{
    var loginResponse = await yggdrasilAccount.LoginAsync(username, password);
    Console.WriteLine($"访问令牌: {loginResponse.AccessToken}");
    Console.WriteLine($"客户端令牌: {loginResponse.ClientToken}");
    Console.WriteLine($"用户 ID: {loginResponse.User.Id}");

    // 验证访问令牌
    bool isValid = await yggdrasilAccount.ValidateAsync(loginResponse.AccessToken);
    Console.WriteLine($"访问令牌有效: {isValid}");
}
catch (Exception ex)
{
    Console.WriteLine($"登录失败: {ex.Message}");
}
```
