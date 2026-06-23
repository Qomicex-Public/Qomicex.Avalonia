using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Qomicex.Core.Modules.Helpers.Resources;
using Qomicex.Launcher.Helpers;
using Qomicex.Launcher.Models.Config;
using Qomicex.Launcher.Services;
using Qomicex.Launcher.ViewModels.Dialogs;
using Qomicex.Launcher.Views.Dialogs;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Ursa.Controls;
using static Qomicex.Launcher.Services.LanguageManager;

namespace Qomicex.Launcher.ViewModels.Pages
{
    public partial class DownloadViewModel : PageViewModelBase
    {
        private const string LauncherConfigKey = "LauncherConfig";

        public override string Title => "下载游戏";
        public override string Icon => "ArrowDownload";

        private readonly GameResourceHelper _gameResourceHelper = new();
        private readonly IConfigurationService _configurationService;
        private readonly InstancesViewModel _instancesViewModel;

        public DownloadViewModel(
            IConfigurationService configurationService,
            InstancesViewModel instancesViewModel)
        {
            _configurationService = configurationService;
            _instancesViewModel = instancesViewModel;

            Groups.CollectionChanged += (_, _) =>
            {
                OnPropertyChanged(nameof(IsEmpty));
                OnPropertyChanged(nameof(HasContent));
            };
        }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsEmpty))]
        [NotifyPropertyChangedFor(nameof(HasContent))]
        private bool _isLoading = true;

        [ObservableProperty]
        private string _searchText = string.Empty;

        partial void OnSearchTextChanged(string value)
        {
            ApplyFilter(value);
        }

        public ObservableCollection<VersionGroup> Groups { get; } = [];

        public bool IsEmpty => !IsLoading && Groups.Count == 0;
        public bool HasContent => !IsLoading && Groups.Count > 0;

        [RelayCommand]
        private async Task LoadVersionsAsync()
        {
            IsLoading = true;
            Groups.Clear();

            try
            {
                var versions = await _gameResourceHelper.GetMinecraftListAsync(1);
                if (versions is null || versions.Count == 0)
                    return;

                var releases = versions.Where(v => v.Type == "release").ToList();
                var snapshots = versions.Where(v => v.Type == "snapshot").ToList();
                var oldBeta = versions.Where(v => v.Type == "old_beta").ToList();
                var oldAlpha = versions.Where(v => v.Type == "old_alpha").ToList();

                var latestRelease = releases.FirstOrDefault();
                var latestSnapshot = snapshots.FirstOrDefault();

                // Pinned: latest release
                if (latestRelease is not null)
                {
                    var pinnedGroup = new VersionGroup(Instance["Download_LatestRelease"], true);
                    pinnedGroup.Items.Add(ToItem(latestRelease, true, false));
                    Groups.Add(pinnedGroup);
                }

                // Pinned: latest snapshot
                if (latestSnapshot is not null)
                {
                    var pinnedGroup = new VersionGroup(Instance["Download_LatestSnapshot"], true);
                    pinnedGroup.Items.Add(ToItem(latestSnapshot, false, true));
                    Groups.Add(pinnedGroup);
                }

                // Group releases by major version (excluding latest which is already pinned)
                var majorGroups = releases
                    .Where(v => v.Id != latestRelease?.Id)
                    .GroupBy(v =>
                    {
                        var parts = v.Id!.Split('.');
                        return parts.Length >= 2 ? $"{parts[0]}.{parts[1]}" : v.Id!;
                    })
                    .OrderByDescending(g => g.Key);

                foreach (var group in majorGroups)
                {
                    var vg = new VersionGroup($"Minecraft {group.Key}", true);
                    foreach (var v in group)
                        vg.Items.Add(ToItem(v, false, false));
                    Groups.Add(vg);
                }

                // Snapshots group
                if (snapshots.Count > 1 || (snapshots.Count == 1 && snapshots[0].Id != latestSnapshot?.Id))
                {
                    var snapshotGroup = new VersionGroup(Instance["Download_Snapshots"], false);
                    foreach (var v in snapshots.Where(v => v.Id != latestSnapshot?.Id))
                        snapshotGroup.Items.Add(ToItem(v, false, false));
                    if (snapshotGroup.Items.Count > 0)
                        Groups.Add(snapshotGroup);
                }

                // Old beta
                if (oldBeta.Count > 0)
                {
                    var betaGroup = new VersionGroup(Instance["Download_OldBeta"], false);
                    foreach (var v in oldBeta)
                        betaGroup.Items.Add(ToItem(v, false, false));
                    Groups.Add(betaGroup);
                }

                // Old alpha
                if (oldAlpha.Count > 0)
                {
                    var alphaGroup = new VersionGroup(Instance["Download_OldAlpha"], false);
                    foreach (var v in oldAlpha)
                        alphaGroup.Items.Add(ToItem(v, false, false));
                    Groups.Add(alphaGroup);
                }
            }
            finally
            {
                IsLoading = false;
            }
        }

        private static VersionItem ToItem(GameResourceHelper.VersionInfo v, bool isLatestRelease, bool isLatestSnapshot)
        {
            var typeLabel = v.Type switch
            {
                "release" => "正式版",
                "snapshot" => "快照",
                "old_beta" => "Beta",
                "old_alpha" => "Alpha",
                _ => v.Type ?? ""
            };

            return new VersionItem
            {
                Id = v.Id ?? "",
                Type = v.Type ?? "",
                TypeLabel = typeLabel,
                ReleaseTime = v.ReleaseTime,
                IsLatestRelease = isLatestRelease,
                IsLatestSnapshot = isLatestSnapshot,
            };
        }

        private void ApplyFilter(string search)
        {
            if (string.IsNullOrWhiteSpace(search))
            {
                foreach (var group in Groups)
                {
                    group.IsVisible = true;
                    foreach (var item in group.Items)
                        item.IsVisible = true;
                }
                return;
            }

            var lower = search.ToLower();
            foreach (var group in Groups)
            {
                var anyMatch = false;
                foreach (var item in group.Items)
                {
                    var match = item.Id.Contains(lower, StringComparison.OrdinalIgnoreCase);
                    item.IsVisible = match;
                    if (match) anyMatch = true;
                }

                // For pinned groups, keep visible if their item matches
                // For other groups, hide if no items match
                group.IsVisible = group.IsPinned ? anyMatch : anyMatch;
            }
        }

        [RelayCommand]
        private void ToggleGroup(VersionGroup group)
        {
            if (group is not null)
                group.IsExpanded = !group.IsExpanded;
        }

        [RelayCommand]
        private async Task InstallVersionAsync(VersionItem version)
        {
            if (version is null) return;

            var dialogVm = new CreateInstanceDialogViewModel
            {
                GameDirectory = GetDefaultGameDirectory(),
                MinecraftVersion = version.Id,
            };
            _ = dialogVm.InitializeAsync();

            await DialogEx.ShowCustomModal<CreateInstanceDialog, CreateInstanceDialogViewModel, object>(
                vm: dialogVm,
                options: new OverlayDialogOptions
                {
                    Title = "创建新实例",
                    Buttons = DialogButton.None,
                    HorizontalAnchor = HorizontalPosition.Center,
                    VerticalAnchor = VerticalPosition.Center,
                    CanLightDismiss = false,
                    CanDragMove = true,
                });
        }

        private string GetDefaultGameDirectory()
        {
            var currentDirectory = _instancesViewModel.SelectedDirectory?.Path;
            if (!string.IsNullOrWhiteSpace(currentDirectory))
            {
                return currentDirectory;
            }

            var config = _configurationService.Load<LauncherConfig>(LauncherConfigKey);
            var enabledDirectories = config?.GameDirectories?.Where(d => d.IsEnabled).ToList();
            var configuredDirectory = enabledDirectories != null
                && config != null
                && config.SelectedDirectoryIndex >= 0
                && config.SelectedDirectoryIndex < enabledDirectories.Count
                ? enabledDirectories[config.SelectedDirectoryIndex].Path
                : enabledDirectories?.FirstOrDefault(d => d.IsDefault)?.Path
                  ?? enabledDirectories?.FirstOrDefault()?.Path;

            return string.IsNullOrWhiteSpace(configuredDirectory)
                ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), ".minecraft")
                : configuredDirectory;
        }
    }

    public partial class VersionGroup : ObservableObject
    {
        [ObservableProperty]
        private string _name = string.Empty;

        [ObservableProperty]
        private bool _isExpanded;

        [ObservableProperty]
        private bool _isVisible = true;

        public bool IsPinned { get; }

        public ObservableCollection<VersionItem> Items { get; } = [];

        public VersionGroup(string name, bool isExpanded, bool isPinned = false)
        {
            Name = name;
            IsExpanded = isExpanded;
            IsPinned = isPinned;
        }
    }

    public partial class VersionItem : ObservableObject
    {
        [ObservableProperty]
        private string _id = string.Empty;

        [ObservableProperty]
        private string _type = string.Empty;

        [ObservableProperty]
        private string _typeLabel = string.Empty;

        [ObservableProperty]
        private DateTime _releaseTime;

        [ObservableProperty]
        private bool _isLatestRelease;

        [ObservableProperty]
        private bool _isLatestSnapshot;

        [ObservableProperty]
        private bool _isVisible = true;
    }
}
