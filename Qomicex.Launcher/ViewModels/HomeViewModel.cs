using Avalonia.Controls.Notifications;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Qomicex.Launcher.Views;
using System;
using Ursa.Controls;

namespace Qomicex.Launcher.ViewModels
{

    public partial class HomeViewModel : PageViewModelBase
    {

        [ObservableProperty] private bool _showIcon = true;
        [ObservableProperty] private bool _showClose = true;
        [RelayCommand]
        public void ShowNormal(object obj)
        {
            if (MainWindow.GlobalToastManager is { } tm)
            {
                tm.Show("Global toast", NotificationType.Success);
            }
        }
    }
}
