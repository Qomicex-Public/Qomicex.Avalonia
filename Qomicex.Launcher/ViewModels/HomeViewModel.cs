using Avalonia.Controls.Notifications;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Qomicex.Launcher.Interfaces;
using Qomicex.Launcher.Views;
using System;
using System.Diagnostics;
using Ursa.Controls;

namespace Qomicex.Launcher.ViewModels
{

    public partial class HomeViewModel : PageViewModelBase
    {

        private readonly IToastService? _toast;

        public HomeViewModel(IToastService toast)
        {
            _toast = toast;
        }
        [RelayCommand]
        public void ShowNormal(object obj)
        {
            _toast?.Success("依赖注入实现的Toast");
        }
    }
}
