using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Qomicex.Launcher.Models;
using System;
using System.Xml.Linq;

namespace Qomicex.Launcher.ViewModels.Dialogs
{
    public partial class AddVersionDialogViewModel : DialogViewModelBase<VersionEntry>
    {
        [ObservableProperty] private string name = "";
        [ObservableProperty] private string gameVersion = "";
        [ObservableProperty] private string selectedType = "Fabric";

        public string[] Types { get; } = ["原版", "Fabric", "Forge", "Quilt", "NeoForge", "其他"];

        [RelayCommand]
        private void Confirm()
        {
            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(GameVersion))
                return;

            var entry = new VersionEntry
            {
                Name = Name.Trim(),
                Version = GameVersion.Trim(),
                DisplayVersion = Name.Trim(),
                PlayTimeSeconds = 0
            };

            SetResult(entry);
        }

        [RelayCommand]
        private void Cancel() => Cancel();
    }
}
