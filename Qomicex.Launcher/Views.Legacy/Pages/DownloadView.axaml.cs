using Avalonia.Controls;
using Qomicex.Launcher.ViewModels.Pages;
using System;

namespace Qomicex.Launcher.Views.Pages
{
    public partial class DownloadView : UserControl
    {
        public DownloadView()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        private async void OnLoaded(object? sender, EventArgs e)
        {
            if (DataContext is DownloadViewModel vm && vm.LoadVersionsCommand.CanExecute(null))
            {
                await vm.LoadVersionsCommand.ExecuteAsync(null);
            }
        }
    }
}
