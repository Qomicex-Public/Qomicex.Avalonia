using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Qomicex.Launcher.Models;
using System;
using System.Xml.Linq;

namespace Qomicex.Launcher.ViewModels.Dialogs
{
    public partial class AddVersionDialogViewModel : DialogViewModelBase<VersionEntry>
    {
        [ObservableProperty] private string name = string.Empty;
        [ObservableProperty] private string description = string.Empty;
        [ObservableProperty] private string gameVersion = string.Empty;
        [ObservableProperty] private string selectedType = "原版";

        public string[] Types { get; } = ["原版", "Fabric", "Forge", "Quilt", "NeoForge", "其他", "未知"];

        public AddVersionDialogViewModel()
        {
            //Title = "添加新版本";
        }

        [RelayCommand]
        private void Confirm()
        {
            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(GameVersion))
                return;

            var entry = new VersionEntry
            {
                Name = Name.Trim(),
                Version = GameVersion.Trim(),
                DisplayVersion = Description.Trim(),
                PlayTimeSeconds = 0
            };

            SetResult(entry);
        }

        [RelayCommand]
        private void Cancel() => base.Cancel();
    }
}
