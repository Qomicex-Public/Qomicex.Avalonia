using Avalonia.Media;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using Qomicex.Launcher.ViewModels;

namespace Qomicex.Launcher.Models
{
    public partial class VersionEntry : ViewModelBase
    {
        [ObservableProperty]
        private string? name;

        [ObservableProperty]
        private string? version;

        [ObservableProperty]
        private string? displayVersion;

        [ObservableProperty]
        private Bitmap? icon;

        [ObservableProperty]
        private double playTimeSeconds;

        [ObservableProperty]
        private bool isPinned;
    }
}
