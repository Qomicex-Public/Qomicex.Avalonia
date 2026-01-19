using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Qomicex.Core.Modules.Helpers.Resources;
using Qomicex.Launcher.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;


namespace Qomicex.Launcher.ViewModels.Dialogs
{
    public partial class AddVersionDialogViewModel : DialogViewModelBase<VersionEntry>
    {
        [ObservableProperty] private string name = string.Empty;
        [ObservableProperty] private string description = string.Empty;
        [ObservableProperty] private string gameVersion = string.Empty;
        [ObservableProperty] private string selectedType = "原版";
        [ObservableProperty] private ObservableCollection<GameResourceHelper.VersionInfo> minecraftVersions = [];
        [ObservableProperty] private GameResourceHelper.VersionInfo? selectedMinecraftVersion;

        public string[] Types { get; } = ["原版", "Fabric", "Forge", "Quilt", "NeoForge", "其他", "未知"];

        public AddVersionDialogViewModel()
        {
            Title = string.Empty;
            Initialize();
        }

        private void Initialize()
        {
            GetMinecraftVersions();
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

        private async void GetMinecraftVersions()
        {
            try
            {
                GameResourceHelper gameResHelper = new();
                var versions = await gameResHelper.GetMinecraftListAsync();
                if (versions == null) return;
                var sortedVersions = versions.OrderByDescending(v => v.ReleaseTime).ToList();
                foreach (var version in sortedVersions)
                {
                    MinecraftVersions.Add(version);
                }
            }
            catch (Exception)
            {
                // TODO: 完善好通知再加提示
                throw;
            }
        }
    }
}