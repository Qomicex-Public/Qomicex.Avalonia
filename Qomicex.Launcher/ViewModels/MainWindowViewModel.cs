using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Qomicex.Launcher.Views.Pages;

namespace Qomicex.Launcher.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        [ObservableProperty]
        private object _currentView;
        public MainWindowViewModel()
        {
            // 默认显示首页
            CurrentView = new HomePage();
        }
        [RelayCommand]
        private void SwitchView(string PageName)
        {
            switch (PageName.ToLower())
            {
                case "home":
                    CurrentView = new HomePage();
                    break;
                case "library":
                    CurrentView = new LibraryPage();
                    break;
                case "settings":
                    CurrentView = new SettingsPage();
                    break;
                default:
                    CurrentView = new HomePage();
                    break;
            }
        }
    }
}
