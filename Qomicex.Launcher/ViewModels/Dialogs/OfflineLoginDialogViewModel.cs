using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Qomicex.Launcher.Interfaces;
using Qomicex.Launcher.Models;
using Qomicex.Launcher.Services;

namespace Qomicex.Launcher.ViewModels.Dialogs
{
    public partial class OfflineLoginDialogViewModel : DialogBaseViewModel
    {
        private readonly AccountService _accountService;
        private readonly IToastService _toastService;

        [ObservableProperty]
        private string _title = "离线账户";

        [ObservableProperty]
        private string _username = string.Empty;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        [ObservableProperty]
        private bool _canCreate;

        public OfflineLoginDialogViewModel(AccountService accountService, IToastService toastService)
        {
            _accountService = accountService;
            _toastService = toastService;
            Title = LanguageManager.Instance["Dialog_OfflineAccount"];
        }

        partial void OnUsernameChanged(string value)
        {
            Validate();
        }

        private void Validate()
        {
            if (string.IsNullOrWhiteSpace(Username))
            {
                CanCreate = false;
                ErrorMessage = string.Empty;
                return;
            }

            if (Username.Length < 3 || Username.Length > 16)
            {
                CanCreate = false;
                ErrorMessage = LanguageManager.Instance["Dialog_UsernameLength"];
                return;
            }

            foreach (char c in Username)
            {
                if (!char.IsLetterOrDigit(c) && c != '_')
                {
                    CanCreate = false;
                    ErrorMessage = LanguageManager.Instance["Dialog_UsernameInvalid"];
                    return;
                }
            }

            if (_accountService.GetAccountByUsername(Username) != null)
            {
                CanCreate = false;
                ErrorMessage = LanguageManager.Instance["Dialog_UsernameExists"];
                return;
            }

            CanCreate = true;
            ErrorMessage = string.Empty;
        }

        [RelayCommand]
        private void ConfirmAndCreate()
        {
            if (!CanCreate) return;

            var account = AccountModel.CreateOfflineAccount(Username);
            _accountService.AddAccount(account);
            _accountService.SelectAccount(account);

            _toastService.Success(string.Format(LanguageManager.Instance["Dialog_AccountCreated"], Username));
            DialogResult = Ursa.Controls.DialogResult.OK;
            Close();
        }

        [RelayCommand]
        private void CancelAndClose()
        {
            DialogResult = Ursa.Controls.DialogResult.Cancel;
            Close();
        }
    }
}
