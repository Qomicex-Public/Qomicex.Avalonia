using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Newtonsoft.Json.Linq;
using Qomicex.Core;
using Qomicex.Core.Modules.Helpers.Account;
using Qomicex.Launcher.Interfaces;
using Qomicex.Launcher.Models;
using Qomicex.Launcher.Services;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Ursa.Controls;
using static System.Net.Mime.MediaTypeNames;

namespace Qomicex.Launcher.ViewModels.Dialogs
{
    public partial class MicrosoftLoginDialogViewModel : DialogBaseViewModel
    {
        private readonly AccountService _accountService;
        private readonly IToastService _toastService;
        private readonly string _clientId;
        private CancellationTokenSource? _cancellationTokenSource;


        [ObservableProperty]
        private string _userCode = string.Empty;

        [ObservableProperty]
        private string _verificationUrl = string.Empty;

        [ObservableProperty]
        private int _remainingSeconds;

        [ObservableProperty]
        private string _statusMessage = "正在获取设备码...";

        [ObservableProperty]
        private bool _isLoggingIn;

        [ObservableProperty]
        private bool _loginCompleted;

        [ObservableProperty]
        private bool _loginFailed;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        [ObservableProperty]
        private string _title = "Microsoft 登录";

        public MicrosoftLoginDialogViewModel(AccountService accountService, IToastService toastService, string clientId)
        {
            _accountService = accountService;
            _toastService = toastService;
            _clientId = clientId;
            Title = LanguageManager.Instance["Dialog_MicrosoftLogin"];
        }

        public async Task StartLoginAsync()
        {
            if (string.IsNullOrWhiteSpace(_clientId))
            {
                LoginFailed = true;
                ErrorMessage = "未配置 Microsoft ClientId";
                StatusMessage = ErrorMessage;
                return;
            }

            IsLoggingIn = true;
            LoginCompleted = false;
            LoginFailed = false;
            StatusMessage = LanguageManager.Instance["Dialog_GettingDeviceCode"];

            try
            {
                var oauthResponse = await GetDeviceCodeAsync();

                UserCode = oauthResponse.UserCode;
                VerificationUrl = oauthResponse.VerificationUrl;
                RemainingSeconds = oauthResponse.ExpiresIn;
                StatusMessage = LanguageManager.Instance["Dialog_EnterCodePrompt"];

                OpenUrlCommand.Execute(VerificationUrl);
                _ = CopyUserCodeAsync();

                _cancellationTokenSource = new CancellationTokenSource();
                _ = CountdownAsync(_cancellationTokenSource.Token);

                var result = await PollAuthorizationAsync(oauthResponse, _cancellationTokenSource.Token);

                if (result != null)
                {
                    var account = await GetUserInfoAsync(result.AccessToken, result.RefreshToken);
                    var accountModel = ConvertToAccountModel(account);
                    _accountService.AddAccount(accountModel);
                    _accountService.SelectAccount(accountModel);

                    LoginCompleted = true;
                    StatusMessage = string.Format(LanguageManager.Instance["Dialog_LoginSuccess"], account.Name);
                    _toastService.Success(StatusMessage);

                    await Task.Delay(1500);
                    DialogResult = Ursa.Controls.DialogResult.OK;
                    Close();
                }
            }
            catch (Exception ex)
            {
                LoginFailed = true;
                ErrorMessage = ex.Message;
                StatusMessage = $"{LanguageManager.Instance["Dialog_LoginFailed"]}: {ex.Message}";
                Debug.WriteLine($"Microsoft login error: {ex}");
            }
            finally
            {
                IsLoggingIn = false;
                _cancellationTokenSource?.Cancel();
            }
        }

        private async Task<DeviceCodeResponse> GetDeviceCodeAsync()
        {
            using var http = new HttpClient();

            var formData = new Dictionary<string, string>
            {
                { "client_id", _clientId },
                { "scope", "offline_access XboxLive.signin XboxLive.offline_access" }
            };
            var content = new FormUrlEncodedContent(formData);
            var response = await http.PostAsync("https://login.microsoftonline.com/consumers/oauth2/v2.0/devicecode", content);
            string result = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var deviceCode = JObject.Parse(result);
                if (deviceCode != null)
                {
                    return new DeviceCodeResponse
                    {
                        DeviceCode = deviceCode["device_code"]?.ToString() ?? string.Empty,
                        UserCode = deviceCode["user_code"]?.ToString() ?? string.Empty,
                        VerificationUrl = deviceCode["verification_uri"]?.ToString() ?? string.Empty,
                        ExpiresIn = deviceCode["expires_in"]?.ToObject<int>() ?? 0,
                        Interval = deviceCode["interval"]?.ToObject<int>() ?? 5
                    };
                }
            }

            throw new Exception($"获取 device code 失败: {result}");
        }

        private async Task CountdownAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested && RemainingSeconds > 0)
            {
                await Task.Delay(1000, token);
                if (!token.IsCancellationRequested)
                {
                    RemainingSeconds--;
                    if (RemainingSeconds <= 0)
                    {
                        LoginFailed = true;
                        ErrorMessage = LanguageManager.Instance["Dialog_LoginTimeout"];
                        StatusMessage = ErrorMessage;
                    }
                }
            }
        }

        private async Task<TokenResponse?> PollAuthorizationAsync(DeviceCodeResponse oauthResponse, CancellationToken token)
        {
            while (!token.IsCancellationRequested && RemainingSeconds > 0)
            {
                try
                {
                    using var http = new HttpClient();
                    var formData = new Dictionary<string, string>
                    {
                        { "client_id", _clientId },
                        { "grant_type", "urn:ietf:params:oauth:grant-type:device_code" },
                        { "device_code", oauthResponse.DeviceCode }
                    };
                    var content = new FormUrlEncodedContent(formData);

                    var response = await http.PostAsync("https://login.microsoftonline.com/consumers/oauth2/v2.0/token", content);
                    string result = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode && !string.IsNullOrEmpty(result))
                    {
                        var data = JObject.Parse(result);
                        if (data != null)
                        {
                            string err = data["error"]?.ToString() ?? string.Empty;
                            if (string.IsNullOrEmpty(err))
                            {
                                return new TokenResponse
                                {
                                    AccessToken = data["access_token"]?.ToString() ?? string.Empty,
                                    RefreshToken = data["refresh_token"]?.ToString() ?? string.Empty
                                };
                            }
                            else if (err == "authorization_pending")
                            {
                                StatusMessage = LanguageManager.Instance["Dialog_WaitingForAuth"];
                                await Task.Delay(oauthResponse.Interval * 1000, token);
                                continue;
                            }
                            else
                            {
                                LoginFailed = true;
                                ErrorMessage = err;
                                StatusMessage = $"{LanguageManager.Instance["Dialog_LoginFailed"]}: {err}";
                                return null;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Poll error: {ex.Message}");
                }

                await Task.Delay(oauthResponse.Interval * 1000, token);
            }

            return null;
        }

        private async Task<DataModules.DataDetails.Account> GetUserInfoAsync(string accessToken, string refreshToken)
        {
            using var http = new HttpClient();
            string minecraftAccessToken = string.Empty;
            string xboxToken = string.Empty;
            string xboxUhs = string.Empty;

            var payload = new JObject
            {
                ["Properties"] = new JObject
                {
                    ["AuthMethod"] = "RPS",
                    ["SiteName"] = "user.auth.xboxlive.com",
                    ["RpsTicket"] = $"d={accessToken}"
                },
                ["RelyingParty"] = "http://auth.xboxlive.com",
                ["TokenType"] = "JWT"
            };

            var content = new StringContent(payload.ToString(), System.Text.Encoding.UTF8, "application/json");
            http.DefaultRequestHeaders.Accept.Clear();
            http.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

            var response = await http.PostAsync("https://user.auth.xboxlive.com/user/authenticate", content);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Xbox Live 身份验证失败: {response.StatusCode}\n{error}");
            }

            var result = await response.Content.ReadAsStringAsync();
            var xboxObj = JObject.Parse(result);
            xboxToken = xboxObj["Token"]?.ToString() ?? string.Empty;
            xboxUhs = xboxObj["DisplayClaims"]?["xui"]?[0]?["uhs"]?.ToString() ?? string.Empty;

            var xstsPayload = new JObject
            {
                ["Properties"] = new JObject
                {
                    ["SandboxId"] = "RETAIL",
                    ["UserTokens"] = new JArray(xboxToken)
                },
                ["RelyingParty"] = "rp://api.minecraftservices.com/",
                ["TokenType"] = "JWT"
            };
            var xstsContent = new StringContent(xstsPayload.ToString(), System.Text.Encoding.UTF8, "application/json");

            var xstsResponse = await http.PostAsync("https://xsts.auth.xboxlive.com/xsts/authorize", xstsContent);
            if (!xstsResponse.IsSuccessStatusCode)
            {
                var error = await xstsResponse.Content.ReadAsStringAsync();
                throw new Exception($"XSTS 身份验证失败: {xstsResponse.StatusCode}");
            }

            var xstsResult = await xstsResponse.Content.ReadAsStringAsync();
            var xstsObj = JObject.Parse(xstsResult);
            string xstsToken = xstsObj["Token"]?.ToString() ?? string.Empty;
            string userHash = xstsObj["DisplayClaims"]?["xui"]?[0]?["uhs"]?.ToString() ?? string.Empty;

            var minecraftPayload = new JObject
            {
                ["identityToken"] = $"XBL3.0 x={userHash};{xstsToken}"
            };
            var minecraftContent = new StringContent(minecraftPayload.ToString(), System.Text.Encoding.UTF8, "application/json");

            var minecraftResponse = await http.PostAsync("https://api.minecraftservices.com/authentication/login_with_xbox", minecraftContent);
            if (!minecraftResponse.IsSuccessStatusCode)
            {
                var error = await minecraftResponse.Content.ReadAsStringAsync();
                throw new Exception($"Minecraft 身份验证失败: {minecraftResponse.StatusCode}");
            }

            var minecraftResult = await minecraftResponse.Content.ReadAsStringAsync();
            var minecraftObj = JObject.Parse(minecraftResult);
            minecraftAccessToken = minecraftObj["access_token"]?.ToString() ?? string.Empty;

            http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", minecraftAccessToken);
            response = await http.GetAsync("https://api.minecraftservices.com/entitlements/mcstore");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"游戏所有权验证失败: {response.StatusCode}\n{error}");
            }

            var itemsObj = JObject.Parse(await response.Content.ReadAsStringAsync());
            var items = itemsObj["items"] as JArray;
            if (items == null || items.Count == 0)
            {
                throw new Exception("未找到游戏所有权信息");
            }

            bool isActive = false;
            foreach (var item in items)
            {
                if (item["name"]?.ToString() == "game_minecraft")
                {
                    isActive = true;
                    break;
                }
            }

            if (!isActive)
            {
                throw new Exception("未找到游戏所有权信息");
            }

            http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", minecraftAccessToken);
            response = await http.GetAsync("https://api.minecraftservices.com/minecraft/profile");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"获取账户数据失败: {response.StatusCode}\n{error}");
            }

            var dataObj = JObject.Parse(await response.Content.ReadAsStringAsync());
            return new DataModules.DataDetails.Account
            {
                Name = dataObj["name"]?.ToString() ?? string.Empty,
                Uuid = dataObj["id"]?.ToString() ?? string.Empty,
                Token = minecraftAccessToken,
                RefreshToken = refreshToken,
                LoginMethod = "Microsoft"
            };
        }

        private AccountModel ConvertToAccountModel(DataModules.DataDetails.Account account)
        {
            return new AccountModel
            {
                Id = Guid.NewGuid(),
                Username = account.Name,
                Uuid = account.Uuid,
                AccountType = AccountType.Microsoft,
                Status = AccountStatus.Verified,
                AccessToken = account.AccessToken,
                RefreshToken = account.RefreshToken,
                Token = account.Token,
                LoginMethod = account.LoginMethod ?? "Microsoft",
                CreatedAt = DateTime.Now,
                LastUsedAt = DateTime.Now
            };
        }

        [RelayCommand]
        private void OpenUrl(string? url)
        {
            if (string.IsNullOrEmpty(url)) return;

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to open URL: {ex.Message}");
                _toastService.Warning(LanguageManager.Instance["Dialog_FailedOpenBrowser"]);
            }
        }

        [RelayCommand]
        private async Task CopyUserCodeAsync()
        {
            try
            {
                if (!string.IsNullOrEmpty(UserCode))
                {
                    if (Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop &&
                        desktop.MainWindow?.Clipboard != null)
                    {
                        await desktop.MainWindow.Clipboard.SetTextAsync(UserCode);
                        _toastService.Success(LanguageManager.Instance["Dialog_CodeCopied"]);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to copy: {ex.Message}");
            }
        }

        [RelayCommand]
        private void CancelLogin()
        {
            _cancellationTokenSource?.Cancel();
            DialogResult = LoginCompleted ? Ursa.Controls.DialogResult.OK : Ursa.Controls.DialogResult.Cancel;
            Close();
        }
    }

    public class DeviceCodeResponse
    {
        public string DeviceCode { get; set; } = string.Empty;
        public string UserCode { get; set; } = string.Empty;
        public string VerificationUrl { get; set; } = string.Empty;
        public int ExpiresIn { get; set; }
        public int Interval { get; set; }
    }

    public class TokenResponse
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
    }
}
