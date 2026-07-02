using CommunityToolkit.Mvvm.ComponentModel;
using Qomicex.Core;
using Qomicex.Core.Modules.Helpers.Account;
using Qomicex.Launcher.Models;
using Qomicex.Launcher.Models.Config;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Qomicex.Launcher.Services
{
    public partial class AccountService : ObservableObject
    {
        private const string AccountsConfigKey = "accounts";
        private const string LauncherConfigKey = "launcher";

        private readonly IConfigurationService _configService;
        private readonly ObservableCollection<AccountModel> _accounts;

        public ObservableCollection<AccountModel> Accounts => _accounts;

        [ObservableProperty]
        private AccountModel? _selectedAccount;

        [ObservableProperty]
        private string _microsoftClientId = string.Empty;

        public int AccountCount => _accounts.Count;

        public static AccountService Instance { get; private set; } = null!;

        public AccountService(IConfigurationService configService)
        {
            Instance = this;
            _configService = configService;
            _accounts = new ObservableCollection<AccountModel>();

            LoadConfig();
            LoadAccounts();
        }

        private void LoadConfig()
        {
            try
            {
                var config = _configService.Load<AccountStorageConfig>(LauncherConfigKey);
                if (config != null)
                {
                    MicrosoftClientId = config.MicrosoftClientId ?? string.Empty;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"加载配置失败: {ex.Message}");
            }
        }

        private void SaveConfig()
        {
            try
            {
                var config = new AccountStorageConfig
                {
                    MicrosoftClientId = MicrosoftClientId
                };
                _configService.Save(config, LauncherConfigKey, encrypt: true, compress: true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"保存配置失败: {ex.Message}");
            }
        }

        public void SaveLauncherConfig()
        {
            SaveConfig();
        }

        private void LoadAccounts()
        {
            try
            {
                var storage = _configService.Load<AccountStorageConfig>(AccountsConfigKey);
                if (storage?.Accounts != null)
                {
                    _accounts.Clear();
                    foreach (var data in storage.Accounts)
                    {
                        var account = data.ToModel();
                        _accounts.Add(account);

                        if (account.IsSelected)
                        {
                            SelectedAccount = account;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"加载账号失败: {ex.Message}");
            }

            OnPropertyChanged(nameof(AccountCount));
        }

        private void SaveAccounts()
        {
            try
            {
                var storage = new AccountStorageConfig
                {
                    Accounts = _accounts.Select(AccountData.FromModel).ToList(),
                    LastModified = DateTime.UtcNow
                };
                _configService.Save(storage, AccountsConfigKey, encrypt: true, compress: true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"保存账号失败: {ex.Message}");
            }
        }

        public bool AddAccount(AccountModel account)
        {
            if (string.IsNullOrWhiteSpace(account.Username))
            {
                return false;
            }

            if (_accounts.Any(a => a.Uuid.Equals(account.Uuid, StringComparison.OrdinalIgnoreCase)))
            {
                return false;
            }

            if (_accounts.Count == 0)
            {
                account.IsSelected = true;
                SelectedAccount = account;
            }

            _accounts.Add(account);
            SaveAccounts();
            OnPropertyChanged(nameof(AccountCount));

            return true;
        }

        public bool RemoveAccount(AccountModel account)
        {
            if (account == null)
            {
                return false;
            }

            var wasSelected = account.IsSelected;
            var removed = _accounts.Remove(account);

            if (removed)
            {
                if (wasSelected && _accounts.Count > 0)
                {
                    SelectAccount(_accounts[0]);
                }
                else if (_accounts.Count == 0)
                {
                    SelectedAccount = null;
                }

                SaveAccounts();
                OnPropertyChanged(nameof(AccountCount));
            }

            return removed;
        }

        public void SelectAccount(AccountModel? account)
        {
            foreach (var acc in _accounts)
            {
                acc.IsSelected = false;
            }

            if (account != null)
            {
                account.IsSelected = true;
                account.LastUsedAt = DateTime.Now;
            }

            SelectedAccount = account;
            SaveAccounts();
        }

        public void UpdateAccount(AccountModel account)
        {
            account.LastUsedAt = DateTime.Now;
            SaveAccounts();
        }

        public AccountModel? GetAccountById(Guid id)
        {
            return _accounts.FirstOrDefault(a => a.Id == id);
        }

        public AccountModel? GetAccountByUsername(string username)
        {
            return _accounts.FirstOrDefault(a => a.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }

        public async Task<bool> RefreshAccountAsync(AccountModel account)
        {
            try
            {
                switch (account.AccountType)
                {
                    case AccountType.Microsoft:
                        return await RefreshMicrosoftAccountAsync(account);

                    case AccountType.External:
                        return await RefreshExternalAccountAsync(account);

                    case AccountType.Offline:
                    default:
                        return true;
                }
            }
            catch
            {
                account.Status = AccountStatus.Failed;
                return false;
            }
        }

        private async Task<bool> RefreshMicrosoftAccountAsync(AccountModel account)
        {
            if (string.IsNullOrWhiteSpace(account.RefreshToken) || string.IsNullOrWhiteSpace(MicrosoftClientId))
            {
                account.Status = AccountStatus.Expired;
                return false;
            }

            try
            {
                using var http = new HttpClient();
                var formData = new Dictionary<string, string>
                {
                    { "client_id", MicrosoftClientId },
                    { "grant_type", "refresh_token" },
                    { "scope", "XboxLive.signin offline_access" },
                    { "refresh_token", account.RefreshToken }
                };
                var content = new FormUrlEncodedContent(formData);

                var response = await http.PostAsync("https://login.microsoftonline.com/consumers/oauth2/v2.0/token", content);
                string result = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    account.Status = AccountStatus.Expired;
                    return false;
                }

                var data = Newtonsoft.Json.Linq.JObject.Parse(result);
                var newAccessToken = data["access_token"]?.ToString();
                var newRefreshToken = data["refresh_token"]?.ToString();

                if (string.IsNullOrEmpty(newAccessToken))
                {
                    account.Status = AccountStatus.Expired;
                    return false;
                }

                var userInfo = await GetMinecraftProfileAsync(newAccessToken, newRefreshToken ?? account.RefreshToken);
                if (userInfo != null)
                {
                    account.AccessToken = userInfo.Token;
                    account.RefreshToken = userInfo.RefreshToken;
                    account.Status = AccountStatus.Verified;
                    account.LastUsedAt = DateTime.Now;
                    SaveAccounts();
                    return true;
                }

                account.Status = AccountStatus.Expired;
                return false;
            }
            catch
            {
                account.Status = AccountStatus.Failed;
                return false;
            }
        }

        private async Task<DataModules.DataDetails.Account?> GetMinecraftProfileAsync(string msAccessToken, string refreshToken)
        {
            using var http = new HttpClient();

            var payload = new Newtonsoft.Json.Linq.JObject
            {
                ["Properties"] = new Newtonsoft.Json.Linq.JObject
                {
                    ["AuthMethod"] = "RPS",
                    ["SiteName"] = "user.auth.xboxlive.com",
                    ["RpsTicket"] = $"d={msAccessToken}"
                },
                ["RelyingParty"] = "http://auth.xboxlive.com",
                ["TokenType"] = "JWT"
            };

            var content = new StringContent(payload.ToString(), Encoding.UTF8, "application/json");
            var response = await http.PostAsync("https://user.auth.xboxlive.com/user/authenticate", content);

            if (!response.IsSuccessStatusCode) return null;

            var result = await response.Content.ReadAsStringAsync();
            var xboxObj = Newtonsoft.Json.Linq.JObject.Parse(result);
            var xboxToken = xboxObj["Token"]?.ToString();
            var xboxUhs = xboxObj["DisplayClaims"]?["xui"]?[0]?["uhs"]?.ToString();

            if (string.IsNullOrEmpty(xboxToken) || string.IsNullOrEmpty(xboxUhs)) return null;

            var xstsPayload = new Newtonsoft.Json.Linq.JObject
            {
                ["Properties"] = new Newtonsoft.Json.Linq.JObject
                {
                    ["SandboxId"] = "RETAIL",
                    ["UserTokens"] = new Newtonsoft.Json.Linq.JArray(xboxToken)
                },
                ["RelyingParty"] = "rp://api.minecraftservices.com/",
                ["TokenType"] = "JWT"
            };

            var xstsContent = new StringContent(xstsPayload.ToString(), Encoding.UTF8, "application/json");
            var xstsResponse = await http.PostAsync("https://xsts.auth.xboxlive.com/xsts/authorize", xstsContent);

            if (!xstsResponse.IsSuccessStatusCode) return null;

            var xstsResult = await xstsResponse.Content.ReadAsStringAsync();
            var xstsObj = Newtonsoft.Json.Linq.JObject.Parse(xstsResult);
            var xstsToken = xstsObj["Token"]?.ToString();
            var userHash = xstsObj["DisplayClaims"]?["xui"]?[0]?["uhs"]?.ToString();

            var minecraftPayload = new Newtonsoft.Json.Linq.JObject
            {
                ["identityToken"] = $"XBL3.0 x={userHash};{xstsToken}"
            };
            var minecraftContent = new StringContent(minecraftPayload.ToString(), Encoding.UTF8, "application/json");
            var minecraftResponse = await http.PostAsync("https://api.minecraftservices.com/authentication/login_with_xbox", minecraftContent);

            if (!minecraftResponse.IsSuccessStatusCode) return null;

            var minecraftResult = await minecraftResponse.Content.ReadAsStringAsync();
            var minecraftObj = Newtonsoft.Json.Linq.JObject.Parse(minecraftResult);
            var minecraftAccessToken = minecraftObj["access_token"]?.ToString();

            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", minecraftAccessToken);
            var profileResponse = await http.GetAsync("https://api.minecraftservices.com/minecraft/profile");

            if (!profileResponse.IsSuccessStatusCode) return null;

            var profileData = await profileResponse.Content.ReadAsStringAsync();
            var profileObj = Newtonsoft.Json.Linq.JObject.Parse(profileData);

            return new DataModules.DataDetails.Account
            {
                Name = profileObj["name"]?.ToString() ?? string.Empty,
                Uuid = profileObj["id"]?.ToString() ?? string.Empty,
                Token = minecraftAccessToken ?? string.Empty,
                RefreshToken = refreshToken,
                LoginMethod = "Microsoft"
            };
        }

        private async Task<bool> RefreshExternalAccountAsync(AccountModel account)
        {
            if (string.IsNullOrWhiteSpace(account.AccessToken) || string.IsNullOrWhiteSpace(account.AuthServerUrl))
            {
                account.Status = AccountStatus.Expired;
                return false;
            }

            try
            {
                var yggdrasilAccount = new Yggdrasil.YggdrasilAccount
                {
                    AccessToken = account.AccessToken,
                    ClientToken = account.RefreshToken,
                    Uuid = account.Uuid,
                    Name = account.Username
                };

                using var yggdrasil = new Yggdrasil(account.AuthServerUrl, "", "");
                var refreshed = await yggdrasil.RefreshTokenAsync(yggdrasilAccount);

                account.AccessToken = refreshed.AccessToken ?? string.Empty;
                account.RefreshToken = refreshed.ClientToken ?? string.Empty;
                account.Status = AccountStatus.Verified;
                account.LastUsedAt = DateTime.Now;
                SaveAccounts();

                return true;
            }
            catch
            {
                account.Status = AccountStatus.Failed;
                return false;
            }
        }

        public void ExportAccounts(string filePath)
        {
            try
            {
                var storage = new AccountStorageConfig
                {
                    Accounts = _accounts.Select(AccountData.FromModel).ToList()
                };
                var json = System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(storage, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
                var encrypted = AccountCrypto.Encrypt(json);
                File.WriteAllBytes(filePath, encrypted);
            }
            catch (Exception ex)
            {
                throw new Exception($"导出账号失败: {ex.Message}");
            }
        }

        public int ImportAccounts(string filePath)
        {
            try
            {
                byte[] data;
                try
                {
                    var raw = File.ReadAllBytes(filePath);
                    data = AccountCrypto.Decrypt(raw);
                }
                catch
                {
                    data = Encoding.UTF8.GetBytes(File.ReadAllText(filePath));
                }
                var storage = System.Text.Json.JsonSerializer.Deserialize<AccountStorageConfig>(data);

                if (storage?.Accounts == null)
                {
                    return 0;
                }

                var importedCount = 0;
                foreach (var data in storage.Accounts)
                {
                    var account = data.ToModel();

                    if (_accounts.Any(a => a.Uuid.Equals(account.Uuid, StringComparison.OrdinalIgnoreCase)))
                    {
                        continue;
                    }

                    account.Id = Guid.NewGuid();
                    _accounts.Add(account);
                    importedCount++;
                }

                if (importedCount > 0)
                {
                    SaveAccounts();
                    OnPropertyChanged(nameof(AccountCount));
                }

                return importedCount;
            }
            catch (Exception ex)
            {
                throw new Exception($"导入账号失败: {ex.Message}");
            }
        }

        public void ClearAllAccounts()
        {
            _accounts.Clear();
            SelectedAccount = null;
            SaveAccounts();
            OnPropertyChanged(nameof(AccountCount));
        }
    }

    internal static class AccountCrypto
    {
        public static byte[] Encrypt(byte[] plaintext)
        {
            var key = DeriveKey();
            using var aes = Aes.Create();
            aes.Key = key;
            aes.GenerateIV();
            using var encryptor = aes.CreateEncryptor();
            var ciphertext = encryptor.TransformFinalBlock(plaintext, 0, plaintext.Length);
            var result = new byte[aes.IV.Length + ciphertext.Length];
            Buffer.BlockCopy(aes.IV, 0, result, 0, aes.IV.Length);
            Buffer.BlockCopy(ciphertext, 0, result, aes.IV.Length, ciphertext.Length);
            return result;
        }

        public static byte[] Decrypt(byte[] ciphertext)
        {
            var key = DeriveKey();
            using var aes = Aes.Create();
            aes.Key = key;
            var iv = new byte[aes.IV.Length];
            Buffer.BlockCopy(ciphertext, 0, iv, 0, iv.Length);
            aes.IV = iv;
            using var decryptor = aes.CreateDecryptor();
            return decryptor.TransformFinalBlock(ciphertext, iv.Length, ciphertext.Length - iv.Length);
        }

        private static byte[] DeriveKey()
        {
            using var sha256 = SHA256.Create();
            var machine = Environment.MachineName ?? "unknown";
            var user = Environment.UserName ?? "unknown";
            return sha256.ComputeHash(Encoding.UTF8.GetBytes($"{machine}::{user}::QomicexLauncher"));
        }
    }
}
