using Microsoft.Extensions.DependencyInjection;
using System;

namespace Qomicex.Launcher.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        public LibraryPageViewModel LibraryVM { get; }
        public HomePageViewModel HomeVM { get; }
        public SettingsPageViewModel SettingsVM { get; }
        public MainWindowViewModel(IServiceProvider services)
        {
            LibraryVM = services.GetRequiredService<LibraryPageViewModel>();
            HomeVM = services.GetRequiredService<HomePageViewModel>();
            SettingsVM = services.GetRequiredService<SettingsPageViewModel>();
        }
    }
}