using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Qomicex.Launcher.Interfaces;
using Qomicex.Launcher.Services;
using System.Collections.ObjectModel;

namespace Qomicex.Launcher.ViewModels
{
    public partial class LauncherSettingsViewModel : ViewModelBase
    {
        private readonly IToastService _toastService;
        private readonly AccountService _accountService;

        [ObservableProperty] private string _selectedDownloadSource = "Mojang";
        [ObservableProperty] private int _maxThreads = 64;
        [ObservableProperty] private string _microsoftClientId = "91d14170-6eaa-4fec-8d9a-8c7fb36fabf0";
        [ObservableProperty] private bool _hasClientId = true;

        public ObservableCollection<string> DownloadSources { get; } = new();

        public LauncherSettingsViewModel(IToastService toastService, AccountService accountService)
        {
            _toastService = toastService;
            _accountService = accountService;

            InitializeDownloadSources();
            //LoadSettings();
        }

        private void InitializeDownloadSources()
        {
            DownloadSources.Add("Mojang");
            DownloadSources.Add("BMCLAPI");
        }

        //private void LoadSettings()
        //{
        //    MicrosoftClientId = _accountService.MicrosoftClientId;
        //    HasClientId = !string.IsNullOrWhiteSpace(MicrosoftClientId);
        //}

        [RelayCommand]
        private void ResetToDefault()
        {
            SelectedDownloadSource = "Mojang";
            MaxThreads = 64;
        }

        //partial void OnMicrosoftClientIdChanged(string value)
        //{
        //    HasClientId = !string.IsNullOrWhiteSpace(value);
        //}

        //[RelayCommand]
        //private void SaveClientId()
        //{
        //    _accountService.MicrosoftClientId = MicrosoftClientId.Trim();
        //    _accountService.SaveLauncherConfig();
        //    _toastService.Success("Microsoft ClientId 已保存");
        //}
    }
}
