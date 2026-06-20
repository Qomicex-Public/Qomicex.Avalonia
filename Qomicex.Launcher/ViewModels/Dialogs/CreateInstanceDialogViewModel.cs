using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Qomicex.Core.Modules.Helpers.Resources;
using Qomicex.Launcher.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

using ModLoaderInfo = Qomicex.Core.Modules.Helpers.Resources.ModLoaderResourceHelper.ModLoaderInfo;
using ModLoaderType = Qomicex.Core.Modules.Helpers.Resources.ModLoaderResourceHelper.ModLoaderType;

namespace Qomicex.Launcher.ViewModels.Dialogs
{
    public partial class CreateInstanceDialogViewModel : DialogBaseViewModel
    {
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsVersionReadOnly))]
        private string _minecraftVersion = string.Empty;

        [ObservableProperty]
        private string _gameDirectory = string.Empty;

        [ObservableProperty]
        private string _instanceName = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsLoaderVersionVisible))]
        private string _selectedLoaderType = "Vanilla";

        public bool IsLoaderVersionVisible => SelectedLoaderType != "Vanilla";

        [ObservableProperty]
        private ModLoaderInfo? _selectedLoaderVersion;

        [ObservableProperty]
        private string _searchText = string.Empty;

        [ObservableProperty]
        private VersionItem? _selectedVersion;

        [ObservableProperty]
        private bool _isLoading;

        [ObservableProperty]
        private bool _isLoaderVersionsLoading;

        [ObservableProperty]
        private bool _canConfirm;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        public bool IsVersionReadOnly => !string.IsNullOrWhiteSpace(MinecraftVersion);

        public ObservableCollection<VersionItem> VersionItems { get; } = [];

        public ObservableCollection<string> LoaderTypeItems { get; } = ["Vanilla", "Forge", "Fabric", "NeoForge", "Quilt", "LiteLoader", "Optifine"];

        public ObservableCollection<ModLoaderInfo> LoaderVersions { get; } = [];

        private List<GameResourceHelper.VersionInfo>? _versionCache;
        private List<ModLoaderInfo>? _allModLoaders;

        private readonly GameResourceHelper _gameResourceHelper = new();
        private readonly ModLoaderResourceHelper _modLoaderHelper = new();

        public async Task InitializeAsync()
        {
            IsLoading = true;
            try
            {
                if (IsVersionReadOnly)
                {
                    InstanceName = MinecraftVersion;
                    _ = LoadLoadersForVersionAsync(MinecraftVersion);
                }
                else
                {
                    _versionCache = await _gameResourceHelper.GetMinecraftListAsync(1);
                    ApplyFilter();
                }
            }
            catch
            {
                _versionCache ??= [];
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task LoadLoadersForVersionAsync(string version)
        {
            IsLoaderVersionsLoading = true;
            try
            {
                _allModLoaders = await _modLoaderHelper.GetAvailableModLoaders(version, ModLoaderType.All);
                UpdateLoaderVersions();
            }
            catch
            {
                _allModLoaders = [];
            }
            finally
            {
                IsLoaderVersionsLoading = false;
            }
        }

        private void ApplyFilter()
        {
            if (_versionCache is null) return;

            var query = string.IsNullOrWhiteSpace(SearchText)
                ? _versionCache
                : _versionCache.Where(v => v.Id?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) == true).ToList();

            VersionItems.Clear();
            foreach (var v in query.OrderByDescending(v => v.ReleaseTime))
            {
                VersionItems.Add(new VersionItem
                {
                    Id = v.Id ?? "",
                    Type = v.Type ?? "",
                    DisplayType = v.Type switch
                    {
                        "release" => "正式版",
                        "snapshot" => "快照",
                        "old_beta" => "Beta",
                        "old_alpha" => "Alpha",
                        _ => v.Type ?? ""
                    },
                    Date = v.ReleaseTime.ToString("yyyy-MM-dd")
                });
            }
        }

        partial void OnSearchTextChanged(string value) => ApplyFilter();

        partial void OnSelectedVersionChanged(VersionItem? value)
        {
            if (value is null) return;
            MinecraftVersion = value.Id;
            InstanceName = value.Id;
            _ = LoadLoadersForVersionAsync(value.Id);
        }

        partial void OnSelectedLoaderTypeChanged(string value)
        {
            UpdateLoaderVersions();
            Validate();
        }

        partial void OnSelectedLoaderVersionChanged(ModLoaderInfo? value) => Validate();

        partial void OnInstanceNameChanged(string value) => Validate();

        private void UpdateLoaderVersions()
        {
            LoaderVersions.Clear();
            SelectedLoaderVersion = null;

            if (_allModLoaders is null || SelectedLoaderType == "Vanilla")
            {
                Validate();
                return;
            }

            var type = SelectedLoaderType switch
            {
                "Forge" => ModLoaderType.Forge,
                "Fabric" => ModLoaderType.Fabric,
                "NeoForge" => ModLoaderType.NeoForge,
                "Quilt" => ModLoaderType.Quilt,
                "LiteLoader" => ModLoaderType.LiteLoader,
                "Optifine" => ModLoaderType.Optifine,
                _ => ModLoaderType.All,
            };

            foreach (var loader in _allModLoaders.Where(l => l.Type == type))
                LoaderVersions.Add(loader);

            SelectedLoaderVersion = LoaderVersions.FirstOrDefault(l => l.IsRecommended) ?? LoaderVersions.FirstOrDefault();
        }

        private void Validate()
        {
            if (string.IsNullOrWhiteSpace(InstanceName))
            {
                ErrorMessage = "请输入实例名称";
                CanConfirm = false;
                return;
            }

            if (string.IsNullOrWhiteSpace(MinecraftVersion))
            {
                ErrorMessage = "请选择 Minecraft 版本";
                CanConfirm = false;
                return;
            }

            if (SelectedLoaderType != "Vanilla" && SelectedLoaderVersion is null)
            {
                ErrorMessage = "请选择加载器版本";
                CanConfirm = false;
                return;
            }

            ErrorMessage = string.Empty;
            CanConfirm = true;
        }

        [RelayCommand]
        private void Confirm() => Close();

        [RelayCommand]
        private void Cancel() => Close();
    }
}
