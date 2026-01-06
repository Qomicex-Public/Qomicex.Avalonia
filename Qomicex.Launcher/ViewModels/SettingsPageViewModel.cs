using CommunityToolkit.Mvvm.ComponentModel;
using Qomicex.Launcher.Themes;

namespace Qomicex.Launcher.ViewModels
{
    public partial class SettingsPageViewModel : ViewModelBase
    {
        [ObservableProperty]
        private bool _isLightTheme = true;
        partial void OnIsLightThemeChanged(bool value)
        {
            ThemeManager.SwitchBaseTheme(value);
        }
    }
}
