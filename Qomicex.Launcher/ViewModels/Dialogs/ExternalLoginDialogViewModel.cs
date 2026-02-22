using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Qomicex.Core.Modules.Helpers.Account;
using Qomicex.Launcher.Interfaces;
using Qomicex.Launcher.Models;
using Qomicex.Launcher.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Ursa.Controls;

namespace Qomicex.Launcher.ViewModels.Dialogs
{
    public partial class ExternalLoginDialogViewModel : DialogBaseViewModel
    {
        private readonly AccountService _accountService;
        private readonly IToastService _toastService;
        private readonly AppConfig _appConfig;
        private readonly IAvatarService _avatarService;

        [ObservableProperty]
        private string _title = "外置验证登录";

        [ObservableProperty]
        private string _email = string.Empty;

        [ObservableProperty]
        private string _password = string.Empty;

        [ObservableProperty]
        private string? _selectedServer;

        [ObservableProperty]
        private string _customServerUrl = string.Empty;

        [ObservableProperty]
        private bool _useCustomServer;

        [ObservableProperty]
        private string _serverId = string.Empty;

        [ObservableProperty]
        private bool _isTongyi;

        [ObservableProperty]
        private bool _isLoggingIn;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        [ObservableProperty]
        private bool _canLogin;

        [ObservableProperty]
        private bool _showCharacterSelection;

        [ObservableProperty]
        private CharacterProfile? _selectedCharacter;

        public ObservableCollection<string> ServerList { get; } = new();

        public ObservableCollection<CharacterProfile> AvailableCharacters { get; } = [];

        public ExternalLoginDialogViewModel(AccountService accountService, IToastService toastService, AppConfig appConfig, IAvatarService avatarService)
        {
            _accountService = accountService;
            _toastService = toastService;
            _appConfig = appConfig;
            _avatarService = avatarService;
            Title = LanguageManager.Instance["Dialog_ExternalLogin"];

            foreach (var server in appConfig.ExternalAuthServers)
            {
                ServerList.Add(server.Name);
            }

            if (ServerList.Count > 0)
            {
                SelectedServer = ServerList[0];
            }
        }

        partial void OnEmailChanged(string value) => Validate();
        partial void OnPasswordChanged(string value) => Validate();
        partial void OnUseCustomServerChanged(bool value) => Validate();
        partial void OnCustomServerUrlChanged(string value) => Validate();
        partial void OnSelectedServerChanged(string? value) => UpdateServerInfo();

        private void UpdateServerInfo()
        {
            if (string.IsNullOrEmpty(SelectedServer)) return;

            var server = _appConfig.ExternalAuthServers.FirstOrDefault(s => s.Name == SelectedServer);
            if (server != null)
            {
                IsTongyi = server.ServerType == ExternalServerType.Tongyi;
                ServerId = server.ServerId ?? string.Empty;
            }
        }

        private void Validate()
        {
            if (string.IsNullOrWhiteSpace(Email))
            {
                CanLogin = false;
                return;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                CanLogin = false;
                return;
            }

            if (UseCustomServer && string.IsNullOrWhiteSpace(CustomServerUrl))
            {
                CanLogin = false;
                return;
            }

            CanLogin = true;
            ErrorMessage = string.Empty;
        }

        [RelayCommand]
        private async Task LoginAsync()
        {
            if (!CanLogin || IsLoggingIn) return;

            IsLoggingIn = true;
            ErrorMessage = string.Empty;
            ShowCharacterSelection = false;

            try
            {
                string serverUrl;
                string serverName;
                bool isTongyi;

                if (UseCustomServer)
                {
                    serverUrl = CustomServerUrl.Trim();
                    serverName = "自定义服务器";
                    isTongyi = false;
                }
                else
                {
                    var server = _appConfig.ExternalAuthServers.FirstOrDefault(s => s.Name == SelectedServer);
                    if (server == null)
                    {
                        ErrorMessage = LanguageManager.Instance["Dialog_SelectServer"];
                        return;
                    }

                    serverUrl = server.Url;
                    serverName = server.Name;
                    isTongyi = server.ServerType == ExternalServerType.Tongyi;

                    if (isTongyi && string.IsNullOrEmpty(server.ServerId))
                    {
                        if (string.IsNullOrWhiteSpace(ServerId))
                        {
                            ErrorMessage = LanguageManager.Instance["Dialog_EnterServerId"];
                            return;
                        }
                        serverUrl = $"https://auth.mc-user.com:233/{ServerId}";
                    }
                }

                List<CharacterProfile> characters;

                if (isTongyi)
                {
                    characters = await GetTongyiCharactersAsync(Email, Password, ServerId, serverName);
                }
                else
                {
                    characters = await GetYggdrasilCharactersAsync(Email, Password, serverUrl, serverName);
                }

                if (characters.Count == 0)
                {
                    throw new Exception(LanguageManager.Instance["Dialog_NoProfiles"]);
                }

                if (characters.Count == 1)
                {
                    var accountModel = CreateAccountModel(characters[0], serverUrl, serverName);
                    _accountService.AddAccount(accountModel);
                    _accountService.SelectAccount(accountModel);

                    _toastService.Success(string.Format(LanguageManager.Instance["Dialog_LoginSuccess"], accountModel.Username));
                    DialogResult = Ursa.Controls.DialogResult.OK;
                    Close();
                }
                else
                {
                    AvailableCharacters.Clear();
                    foreach (var c in characters)
                    {
                        AvailableCharacters.Add(c);
                    }
                    SelectedCharacter = AvailableCharacters[0];
                    ShowCharacterSelection = true;
                }
            }
            catch (YggdrasilException ex)
            {
                ErrorMessage = ex.Message;
                Debug.WriteLine($"Yggdrasil login error: {ex.Message}");
            }
            catch (TongyiException ex)
            {
                ErrorMessage = ex.Message;
                Debug.WriteLine($"Tongyi login error: {ex.Message}");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"{LanguageManager.Instance["Dialog_LoginFailed"]}: {ex.Message}";
                Debug.WriteLine($"External login error: {ex}");
            }
            finally
            {
                IsLoggingIn = false;
            }
        }

        [RelayCommand]
        private void ConfirmCharacterSelection()
        {
            if (SelectedCharacter == null) return;

            var serverUrl = UseCustomServer ? CustomServerUrl.Trim() :
                _appConfig.ExternalAuthServers.FirstOrDefault(s => s.Name == SelectedServer)?.Url ?? string.Empty;
            var serverName = UseCustomServer ? "自定义服务器" : SelectedServer ?? "";

            var accountModel = CreateAccountModel(SelectedCharacter, serverUrl, serverName);
            _accountService.AddAccount(accountModel);
            _accountService.SelectAccount(accountModel);

            _toastService.Success(string.Format(LanguageManager.Instance["Dialog_LoginSuccess"], accountModel.Username));
            DialogResult = Ursa.Controls.DialogResult.OK;
            Close();
        }

        private async Task<List<CharacterProfile>> GetYggdrasilCharactersAsync(string email, string password, string serverUrl, string serverName)
        {
            using var yggdrasil = new Yggdrasil(serverUrl, email, password);
            var accounts = await yggdrasil.AuthenticateAsync();

            var characters = new List<CharacterProfile>();
            foreach (var a in accounts)
            {
                var uuid = a.Uuid ?? "";
                var skinTexture = await yggdrasil.GetSkinTextureAsync(uuid);
                var skinUrl = ParseSkinUrlFromTexture(skinTexture);
                var avatar = await LoadAvatarFromSkinUrlAsync(skinUrl);

                characters.Add(new CharacterProfile
                {
                    Name = a.Name ?? email,
                    Uuid = uuid,
                    SkinUrl = skinUrl,
                    Avatar = avatar
                });
            }
            return characters;
        }

        private async Task<List<CharacterProfile>> GetTongyiCharactersAsync(string email, string password, string serverId, string serverName)
        {
            using var tongyi = new Tongyi(serverId, email, password);
            var accounts = await tongyi.AuthenticateAsync();

            var characters = new List<CharacterProfile>();
            foreach (var a in accounts)
            {
                var uuid = a.Uuid ?? "";
                var skinTexture = await tongyi.GetSkinTextureAsync(uuid);
                var skinUrl = ParseSkinUrlFromTexture(skinTexture);
                var avatar = await LoadAvatarFromSkinUrlAsync(skinUrl);

                characters.Add(new CharacterProfile
                {
                    Name = a.Name ?? email,
                    Uuid = uuid,
                    SkinUrl = skinUrl,
                    Avatar = avatar
                });
            }
            return characters;
        }

        private string? ParseSkinUrlFromTexture(string? textureValue)
        {
            if (string.IsNullOrEmpty(textureValue)) return null;

            try
            {
                byte[] textureBytes = Convert.FromBase64String(textureValue);
                string textureJson = Encoding.UTF8.GetString(textureBytes);
                var json = Newtonsoft.Json.Linq.JObject.Parse(textureJson);

                if (json["textures"]?["SKIN"]?["url"]?.ToString() is string skinUrl)
                {
                    return skinUrl;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"解析皮肤URL失败: {ex.Message}");
            }
            return null;
        }

        private async Task<Avalonia.Media.Imaging.Bitmap?> LoadAvatarFromSkinUrlAsync(string? skinUrl)
        {
            if (string.IsNullOrEmpty(skinUrl)) return null;

            try
            {
                using var http = new HttpClient();
                var response = await http.GetAsync(skinUrl);
                if (response.IsSuccessStatusCode)
                {
                    using var stream = await response.Content.ReadAsStreamAsync();
                    return new Avalonia.Media.Imaging.Bitmap(stream);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"加载头像失败: {ex.Message}");
            }
            return null;
        }

        private AccountModel CreateAccountModel(CharacterProfile character, string serverUrl, string serverName)
        {
            return new AccountModel
            {
                Id = Guid.NewGuid(),
                Username = character.Name,
                Uuid = character.Uuid,
                AccountType = AccountType.External,
                Status = AccountStatus.Verified,
                AccessToken = "",
                RefreshToken = "",
                AuthServerUrl = serverUrl,
                AuthServerName = serverName,
                SkinUrl = character.SkinUrl,
                CreatedAt = DateTime.Now,
                LastUsedAt = DateTime.Now,
                Characters = { character }
            };
        }

        //protected override async void Confirm()
        //{
        //    await LoginAsync();
        //}

        private async Task<AccountModel> LoginYggdrasilAsync(string email, string password, string serverUrl, string serverName)
        {
            using var yggdrasil = new Yggdrasil(serverUrl, email, password);
            var accounts = await yggdrasil.AuthenticateAsync();

            if (accounts == null || accounts.Count == 0)
            {
                throw new Exception(LanguageManager.Instance["Dialog_NoProfiles"]);
            }

            var account = accounts[0];
            return new AccountModel
            {
                Id = Guid.NewGuid(),
                Username = account.Name ?? email,
                Uuid = account.Uuid ?? string.Empty,
                AccountType = AccountType.External,
                Status = AccountStatus.Verified,
                AccessToken = account.AccessToken ?? string.Empty,
                RefreshToken = account.ClientToken ?? string.Empty,
                Token = account.AccessToken ?? string.Empty,
                LoginMethod = "Yggdrasil",
                AuthServerUrl = serverUrl,
                AuthServerName = serverName,
                CreatedAt = DateTime.Now,
                LastUsedAt = DateTime.Now
            };
        }

        private async Task<AccountModel> LoginTongyiAsync(string email, string password, string serverId, string serverName)
        {
            using var tongyi = new Tongyi(serverId, email, password);
            var accounts = await tongyi.AuthenticateAsync();

            if (accounts == null || accounts.Count == 0)
            {
                throw new Exception(LanguageManager.Instance["Dialog_NoProfiles"]);
            }

            var account = accounts[0];
            return new AccountModel
            {
                Id = Guid.NewGuid(),
                Username = account.Name ?? email,
                Uuid = account.Uuid ?? string.Empty,
                AccountType = AccountType.External,
                Status = AccountStatus.Verified,
                AccessToken = account.AccessToken ?? string.Empty,
                RefreshToken = account.ClientToken ?? string.Empty,
                Token = account.AccessToken ?? string.Empty,
                LoginMethod = "Yggdrasil",
                AuthServerUrl = $"https://auth.mc-user.com:233/{serverId}",
                AuthServerName = serverName,
                CreatedAt = DateTime.Now,
                LastUsedAt = DateTime.Now
            };
        }

        [RelayCommand]
        private void OpenRegisterPage()
        {
            if (UseCustomServer)
            {
                _toastService.Info(LanguageManager.Instance["Dialog_CustomNoRegister"]);
                return;
            }

            var server = _appConfig.ExternalAuthServers.FirstOrDefault(s => s.Name == SelectedServer);
            if (server == null) return;

            try
            {
                string url;
                if (server.ServerType == ExternalServerType.Tongyi && !string.IsNullOrEmpty(server.ServerId))
                {
                    url = $"https://login.mc-user.com:233/{server.ServerId}/loginreg";
                }
                else if (!string.IsNullOrEmpty(server.Url))
                {
                    var baseUri = new Uri(server.Url);
                    var host = baseUri.Host;
                    if (host.Contains("littleskin"))
                    {
                        url = "https://littleskin.cn/auth/register";
                    }
                    else
                    {
                        url = $"https://{host}/auth/register";
                    }
                }
                else
                {
                    _toastService.Info(LanguageManager.Instance["Dialog_NoRegisterPage"]);
                    return;
                }

                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to open register page: {ex.Message}");
                _toastService.Warning(LanguageManager.Instance["Dialog_FailedOpenBrowser"]);
            }
        }

        [RelayCommand]
        private void CancelAndClose()
        {
            DialogResult = Ursa.Controls.DialogResult.Cancel;
            Close();
        }
    }
}
