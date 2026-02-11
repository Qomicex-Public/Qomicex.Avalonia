using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace Qomicex.Launcher.ViewModels
{
    public partial class LauncherSettingsViewModel : ViewModelBase
    {
        // 下载设置
        [ObservableProperty] private string _selectedDownloadSource = "Mojang";
        [ObservableProperty] private int _maxThreads = 64;

        public ObservableCollection<string> DownloadSources { get; } = new();

        public LauncherSettingsViewModel()
        {
            InitializeDownloadSources();
        }

        private void InitializeDownloadSources()
        {
            DownloadSources.Add("Mojang");
            DownloadSources.Add("BMCLAPI");
        }

        [RelayCommand]
        private void ResetToDefault()
        {
            // 重置启动器设置为默认值
            SelectedDownloadSource = "Mojang";
            MaxThreads = 64;
        }
    }
}
