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
        private SavedAccount? _selectedSavedAccount;

        public bool IsEmptyState => SavedAccounts.Count == 0;
        public bool IsListMode => SavedAccounts.Count > 0;
        public int AccountCount => SavedAccounts.Count;

        public ObservableCollection<SavedAccount> SavedAccounts { get; } = [];

        public AccountManagementViewModel(IToastService toast, AccountService accountService, IAvatarService avatarService)
        {
            _toastService = toast;
            _accountService = accountService;
            _avatarService = avatarService;
            _appConfig = AppConfig.GetDefault();

            SyncSavedAccounts();

            _accountService.Accounts.CollectionChanged += OnAccountsCollectionChanged;
            _accountService.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(AccountService.SelectedAccount))
                    Avalonia.Threading.Dispatcher.UIThread.Post(SyncSelectionFromService);
            };
        }

        partial void OnSelectedSavedAccountChanged(SavedAccount? value)
        {
            if (value is not null)
            {
                var target = _accountService.Accounts.FirstOrDefault(a => a.Id == value.Id);
                if (target is not null && target != _accountService.SelectedAccount)
                    _accountService.SelectAccount(target);
            }
        }

        private void SyncSelectionFromService()
        {
            var selected = _accountService.SelectedAccount;
            var match = selected is not null
                ? SavedAccounts.FirstOrDefault(a => a.Id == selected.Id)
                : null;
            SelectedSavedAccount = match;
        }

        private void OnAccountsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            Avalonia.Threading.Dispatcher.UIThread.Post(SyncSavedAccounts);
        }

        private async void SyncSavedAccounts()
        {
            SavedAccounts.Clear();
            foreach (var account in _accountService.Accounts)
            {
                var saved = new SavedAccount
                {
                    Id = account.Id,
                    Name = account.Username,
                    AccountType = account.AccountTypeText,
                    IsDefault = account.IsSelected,
                    IsOnline = account.Status == AccountStatus.Verified || account.AccountType == AccountType.Offline,
                    Avatar = account.Avatar,
                    Uuid = account.Uuid,
                    CreatedAt = account.CreatedAt,
                    LastUsedAt = account.LastUsedAt,
                    AccountTypeEnum = account.AccountType,
                    Status = account.Status,
                };
                SavedAccounts.Add(saved);

                if (account.Avatar == null && !string.IsNullOrEmpty(account.Uuid))
                    _ = LoadAvatarAsync(account, saved);
            }

            OnPropertyChanged(nameof(AccountCount));
            OnPropertyChanged(nameof(IsEmptyState));
            OnPropertyChanged(nameof(IsListMode));
            SyncSelectionFromService();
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

        // ── Sidebar: dialogs ──

        [RelayCommand]
        private async Task ShowAddMicrosoftAsync()
        {
            var vm = new Dialogs.MicrosoftLoginDialogViewModel(_accountService, _toastService, MicrosoftClientId);
            _ = vm.StartLoginAsync();

            await DialogEx.ShowModal<Views.Dialogs.MicrosoftLoginDialog, Dialogs.MicrosoftLoginDialogViewModel>(
                vm: vm,
                options: new OverlayDialogOptions
                {
                    Title = vm.Title,
                    Buttons = DialogButton.None,
                    CanResize = false,
                    CanLightDismiss = false,
                });

            SyncSavedAccounts();
        }

        [RelayCommand]
        private async Task ShowAddOfflineAsync()
        {
            var vm = new Dialogs.OfflineLoginDialogViewModel(_accountService, _toastService);
            await DialogEx.ShowModal<Views.Dialogs.OfflineLoginDialog, Dialogs.OfflineLoginDialogViewModel>(
                vm: vm,
                options: new OverlayDialogOptions
                {
                    Title = vm.Title,
                    Buttons = DialogButton.None,
                    CanResize = false,
                });

            SyncSavedAccounts();
        }

        [RelayCommand]
        private async Task ShowAddExternalAsync()
        {
            var vm = new Dialogs.ExternalLoginDialogViewModel(_accountService, _toastService, _appConfig, _avatarService);
            await DialogEx.ShowModal<Views.Dialogs.ExternalLoginDialog, Dialogs.ExternalLoginDialogViewModel>(
                vm: vm,
                options: new OverlayDialogOptions
                {
                    Title = vm.Title,
                    Buttons = DialogButton.None,
                    CanResize = false,
                });

            SyncSavedAccounts();
        }

        // ── Card actions ──

        [RelayCommand]
        private void SelectAccount(SavedAccount saved)
        {
            if (saved is null) return;
            SelectedSavedAccount = saved;
        }

        [RelayCommand]
        private void SetAsDefault(SavedAccount saved)
        {
            if (saved is null) return;

            var target = _accountService.Accounts.FirstOrDefault(a => a.Id == saved.Id);
            if (target is not null)
            {
                _accountService.SelectAccount(target);
                foreach (var a in SavedAccounts)
                    a.IsDefault = a.Id == saved.Id;
                _toastService.Success($"已将 {saved.Name} 设为默认账户");
            }
        }

        [RelayCommand]
        private void RefreshAccount(SavedAccount saved)
        {
            //TODO:完善
        }

        [RelayCommand]
        private void DeleteAccount(SavedAccount saved)
        {
            if (saved is null) return;

            var target = _accountService.Accounts.FirstOrDefault(a => a.Id == saved.Id);
            if (target is not null)
            {
                _accountService.RemoveAccount(target);
                SavedAccounts.Remove(saved);
                _toastService.Success($"已删除账户: {saved.Name}");
            }
        }
    }

    public partial class SavedAccount : ObservableObject
    {
        [ObservableProperty]
        private Guid _id;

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

        [ObservableProperty]
        private string _uuid = string.Empty;

        [ObservableProperty]
        private DateTime _createdAt;

        [ObservableProperty]
        private DateTime? _lastUsedAt;

        [ObservableProperty]
        private AccountType _accountTypeEnum;

        [ObservableProperty]
        private AccountStatus _status;
    }
}
