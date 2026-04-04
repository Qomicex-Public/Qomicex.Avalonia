using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Qomicex.Launcher.Interfaces;
using Qomicex.Launcher.Models;
using Qomicex.Launcher.Services;
using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Threading.Tasks;
using Ursa.Controls;
using Qomicex.Launcher.Helpers;

namespace Qomicex.Launcher.ViewModels
{
    public partial class AccountManagementViewModel : PageViewModelBase
    {
        private readonly IToastService _toastService;
        private readonly AccountService _accountService;
        private readonly IAvatarService _avatarService;
        private readonly AppConfig _appConfig;

        [ObservableProperty]
        private string _currentAccountName = LanguageManager.Instance["User_DefaultName"];

        [ObservableProperty]
        private string _currentAccountType = "Microsoft";

        [ObservableProperty]
        private bool _isOnline = true;

        [ObservableProperty]
        private Bitmap? _currentAvatar;

        [ObservableProperty]
        private bool _hasCurrentAccount;

        public ObservableCollection<SavedAccount> SavedAccounts { get; } = [];

        public AccountManagementViewModel(IToastService toast, AccountService accountService, IAvatarService avatarService)
        {
            _toastService = toast;
            _accountService = accountService;
            _avatarService = avatarService;
            _appConfig = AppConfig.GetDefault();

            UpdateCurrentAccount();
            SyncSavedAccounts();

            _accountService.Accounts.CollectionChanged += OnAccountsCollectionChanged;
            _accountService.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(AccountService.SelectedAccount))
                {
                    Avalonia.Threading.Dispatcher.UIThread.Post(UpdateCurrentAccount);
                }
            };
        }

        private void OnAccountsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            Avalonia.Threading.Dispatcher.UIThread.Post(() =>
            {
                SyncSavedAccounts();
                UpdateCurrentAccount();
            });
        }

        private void UpdateCurrentAccount()
        {
            var selected = _accountService.SelectedAccount;
            HasCurrentAccount = selected != null;

            if (selected != null)
            {
                CurrentAccountName = selected.Username;
                CurrentAccountType = selected.AccountTypeText;
                IsOnline = selected.Status == AccountStatus.Verified || selected.AccountType == AccountType.Offline;
                CurrentAvatar = selected.Avatar;

                if (CurrentAvatar == null && !string.IsNullOrEmpty(selected.Uuid))
                {
                    _ = LoadCurrentAvatarAsync(selected);
                }
            }
            else
            {
                CurrentAccountName = LanguageManager.Instance["User_DefaultName"];
                CurrentAccountType = "Microsoft";
                IsOnline = true;
                CurrentAvatar = null;
            }
        }

        private async Task LoadCurrentAvatarAsync(AccountModel account)
        {
            var avatar = await _avatarService.GetAvatarAsync(account.Uuid, account.AccountType, account.AuthServerUrl);
            if (avatar != null)
            {
                account.Avatar = avatar;
                CurrentAvatar = avatar;
            }
        }

        private async void SyncSavedAccounts()
        {
            SavedAccounts.Clear();
            foreach (var account in _accountService.Accounts)
            {
                var saved = new SavedAccount
                {
                    Name = account.Username,
                    AccountType = account.AccountTypeText,
                    IsDefault = account.IsSelected,
                    IsOnline = account.Status == AccountStatus.Verified || account.AccountType == AccountType.Offline,
                    Avatar = account.Avatar
                };
                SavedAccounts.Add(saved);

                if (account.Avatar == null && !string.IsNullOrEmpty(account.Uuid))
                {
                    _ = LoadAvatarAsync(account, saved);
                }
            }
        }

        private async Task LoadAvatarAsync(AccountModel account, SavedAccount saved)
        {
            var avatar = await _avatarService.GetAvatarAsync(account.Uuid, account.AccountType, account.AuthServerUrl);
            if (avatar != null)
            {
                account.Avatar = avatar;
                saved.Avatar = avatar;
            }
        }

        private const string MicrosoftClientId = "91d14170-6eaa-4fec-8d9a-8c7fb36fabf0";

        [RelayCommand]
        private async Task MicrosoftLoginAsync()
        {
            var viewModel = new Dialogs.MicrosoftLoginDialogViewModel(_accountService, _toastService, MicrosoftClientId);

            _ = viewModel.StartLoginAsync();

            await DialogEx.ShowModal<Views.Dialogs.MicrosoftLoginDialog, Dialogs.MicrosoftLoginDialogViewModel>(
                vm: viewModel,
                options: new OverlayDialogOptions
                {
                    Title = viewModel.Title,
                    Buttons = DialogButton.None,
                    CanResize = false,
                    CanLightDismiss = false
                });

            if (viewModel.LoginCompleted)
            {
                UpdateCurrentAccount();
                SyncSavedAccounts();
            }
        }

        [RelayCommand]
        private async Task OfflineLoginAsync()
        {
            var viewModel = new Dialogs.OfflineLoginDialogViewModel(_accountService, _toastService);
            var result = await DialogEx.ShowModal<Views.Dialogs.OfflineLoginDialog, Dialogs.OfflineLoginDialogViewModel>(
                vm: viewModel,
                options: new OverlayDialogOptions
                {
                    Title = viewModel.Title,
                    Buttons = DialogButton.None,
                    CanResize = false
                });

            if (result == DialogResult.OK)
            {
                UpdateCurrentAccount();
                SyncSavedAccounts();
            }
        }

        [RelayCommand]
        private async Task ThirdPartyLoginAsync()
        {
            var viewModel = new Dialogs.ExternalLoginDialogViewModel(_accountService, _toastService, _appConfig, _avatarService);
            var result = await DialogEx.ShowModal<Views.Dialogs.ExternalLoginDialog, Dialogs.ExternalLoginDialogViewModel>(
                vm: viewModel,
                options: new OverlayDialogOptions
                {
                    Title = viewModel.Title,
                    Buttons = DialogButton.None,
                    CanResize = false
                });

            if (result == DialogResult.OK)
            {
                UpdateCurrentAccount();
                SyncSavedAccounts();
            }
        }

        [RelayCommand]
        private void SetDefaultAccount(SavedAccount? account)
        {
            if (account != null)
            {
                var target = _accountService.Accounts.FirstOrDefault(a => a.Username == account.Name);
                if (target != null)
                {
                    _accountService.SelectAccount(target);
                    foreach (var a in SavedAccounts)
                    {
                        a.IsDefault = a == account;
                    }
                    _toastService.Success($"已将 {account.Name} 设为默认账户");
                }
            }
        }

        [RelayCommand]
        private void Refresh()
        {
            //TODO:完善
        }
        [RelayCommand]
        private void RefreshAccount()
        {
            //TODO:完善
        }

        [RelayCommand]
        private void DeleteAccount(SavedAccount? account)
        {
            if (account != null)
            {
                var target = _accountService.Accounts.FirstOrDefault(a => a.Username == account.Name);
                if (target != null)
                {
                    _accountService.RemoveAccount(target);
                    SavedAccounts.Remove(account);
                    _toastService.Success($"已删除账户: {account.Name}");
                    UpdateCurrentAccount();
                }
            }
        }

        [RelayCommand]
        private void Logout()
        {
            if (_accountService.SelectedAccount != null)
            {
                _accountService.SelectAccount(null);
            }
            HasCurrentAccount = false;
            CurrentAccountName = LanguageManager.Instance["User_DefaultName"];
            CurrentAvatar = null;
            _toastService.Success("已登出当前账户");
        }
    }

    public partial class SavedAccount : ObservableObject
    {
        [ObservableProperty]
        private string _name = string.Empty;

        [ObservableProperty]
        private string _accountType = string.Empty;

        [ObservableProperty]
        private Bitmap? _avatar;

        [ObservableProperty]
        private bool _isDefault;

        [ObservableProperty]
        private bool _isOnline;
    }
}
