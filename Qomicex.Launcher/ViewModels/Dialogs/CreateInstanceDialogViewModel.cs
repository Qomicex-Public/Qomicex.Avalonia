using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FluentIcons.Common;
using Qomicex.Core.Modules.Helpers.Resources;
using Qomicex.Launcher.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Ursa.Controls;

using ModLoaderInfo = Qomicex.Core.Modules.Helpers.Resources.ModLoaderResourceHelper.ModLoaderInfo;
using ModLoaderType = Qomicex.Core.Modules.Helpers.Resources.ModLoaderResourceHelper.ModLoaderType;

namespace Qomicex.Launcher.ViewModels.Dialogs
{
    public partial class CreateInstanceDialogViewModel : DialogBaseViewModel
    {
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsVersionReadOnly))]
        [NotifyPropertyChangedFor(nameof(VersionSummary))]
        [NotifyPropertyChangedFor(nameof(SelectedVersionTypeLabel))]
        private string _minecraftVersion = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CreationSummary))]
        private string _gameDirectory = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CreationSummary))]
        private string _instanceName = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CreationSummary))]
        private string _selectedLoaderType = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CreationSummary))]
        private ModLoaderInfo? _selectedLoaderVersion;

        [ObservableProperty]
        private string _searchText = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(VersionSummary))]
        [NotifyPropertyChangedFor(nameof(SelectedVersionTypeLabel))]
        private VersionItem? _selectedVersion;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanBrowseVersionList))]
        private bool _isLoading;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanConfigureLoader))]
        private bool _isLoaderVersionsLoading;

        [ObservableProperty]
        private bool _canConfirm;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanBrowseVersionList))]
        private bool _isVersionPickerExpanded;

        [ObservableProperty]
        private bool _hasCustomInstanceName;

        public bool IsVersionReadOnly => !string.IsNullOrWhiteSpace(MinecraftVersion);
        public bool CanBrowseVersionList => !IsVersionReadOnly && !IsLoading;
        public bool HasSelectedVersion => !string.IsNullOrWhiteSpace(MinecraftVersion);
        public bool HasGameDirectory => !string.IsNullOrWhiteSpace(GameDirectory);
        public bool CanConfigureLoader => HasSelectedVersion && !IsLoaderVersionsLoading && LoaderEntries.Any(entry => entry.HasAvailableVersions);
        public bool ShowVersionPicker => !IsVersionReadOnly && IsVersionPickerExpanded;
        public string VersionPickerToggleText => IsVersionPickerExpanded ? "收起版本列表" : "更改版本";
        public string SelectedVersionTypeLabel => SelectedVersion?.DisplayType ?? GetVersionTypeLabel(MinecraftVersion);
        public string VersionSummary => HasSelectedVersion ? MinecraftVersion : "请选择 Minecraft 版本";
        public string LoaderSummary => string.IsNullOrWhiteSpace(SelectedLoaderType)
            ? "原版"
            : $"{SelectedLoaderType} {SelectedLoaderVersion?.Version ?? "未选择版本"}";
        public string CreationSummary => $"{InstanceNameOrPlaceholder} · {VersionSummary} · {LoaderSummary}";
        public string InstanceNameOrPlaceholder => string.IsNullOrWhiteSpace(InstanceName) ? "未命名实例" : InstanceName;
        public string CurrentDirectoryName => string.IsNullOrWhiteSpace(GameDirectory) ? "未选择目录" : Path.GetFileName(GameDirectory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
        public string PrimaryButtonText => "开始下载";
        public bool IsVanillaSelected => string.IsNullOrWhiteSpace(SelectedLoaderType);
        public LoaderEntry ForgeEntry => GetLoaderEntry("Forge", "Forge", Symbol.Box);
        public LoaderEntry NeoForgeEntry => GetLoaderEntry("NeoForge", "NeoForge", Symbol.BranchFork);
        public LoaderEntry FabricEntry => GetLoaderEntry("Fabric", "Fabric", Symbol.Flash);
        public LoaderEntry QuiltEntry => GetLoaderEntry("Quilt", "Quilt", Symbol.AppsListDetail);
        public LoaderEntry OptifineEntry => GetLoaderEntry("Optifine", "OptiFine", Symbol.ImageSparkle);
        public LoaderEntry LiteLoaderEntry => GetLoaderEntry("LiteLoader", "LiteLoader", Symbol.BoxMultiple);

        public ObservableCollection<VersionItem> VersionItems { get; } = [];

        public ObservableCollection<ModLoaderInfo> LoaderVersions { get; } = [];
        public ObservableCollection<LoaderEntry> LoaderEntries { get; } = [];

        private List<GameResourceHelper.VersionInfo>? _versionCache;
        private readonly Dictionary<string, List<ModLoaderInfo>> _loaderMap = new(StringComparer.Ordinal);

        private readonly GameResourceHelper _gameResourceHelper = new();
        private readonly ModLoaderResourceHelper _modLoaderHelper = new();

        public async Task InitializeAsync()
        {
            IsLoading = true;
            try
            {
                if (IsVersionReadOnly)
                {
                    SetSuggestedInstanceName(MinecraftVersion);
                    IsVersionPickerExpanded = false;
                    _ = LoadLoadersForVersionAsync(MinecraftVersion);
                }
                else
                {
                    _versionCache = await _gameResourceHelper.GetMinecraftListAsync(1);
                    ApplyFilter();
                    IsVersionPickerExpanded = true;
                }
            }
            catch
            {
                _versionCache ??= [];
            }
            finally
            {
                IsLoading = false;
                Validate();
            }
        }

        private async Task LoadLoadersForVersionAsync(string version)
        {
            IsLoaderVersionsLoading = true;
            try
            {
                _loaderMap.Clear();

                await LoadLoaderGroupAsync(version, "Forge", ModLoaderType.Forge);
                await LoadLoaderGroupAsync(version, "Fabric", ModLoaderType.Fabric);
                await LoadLoaderGroupAsync(version, "NeoForge", ModLoaderType.NeoForge);
                await LoadLoaderGroupAsync(version, "Quilt", ModLoaderType.Quilt);
                await LoadLoaderGroupAsync(version, "LiteLoader", ModLoaderType.LiteLoader);
                await LoadLoaderGroupAsync(version, "Optifine", ModLoaderType.Optifine);

                UpdateLoaderEntries();
                SyncSelectedVersionIntoEntry();
            }
            catch
            {
                _loaderMap.Clear();
                UpdateLoaderEntries();
            }
            finally
            {
                IsLoaderVersionsLoading = false;
                OnPropertyChanged(nameof(CanConfigureLoader));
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
            SetSuggestedInstanceName(value.Id);
            IsVersionPickerExpanded = false;
            _ = LoadLoadersForVersionAsync(value.Id);
            OnPropertyChanged(nameof(HasSelectedVersion));
            Validate();
        }

        partial void OnSelectedLoaderTypeChanged(string value)
        {
            OnPropertyChanged(nameof(CanConfigureLoader));
            OnPropertyChanged(nameof(LoaderSummary));
            OnPropertyChanged(nameof(CreationSummary));
            OnPropertyChanged(nameof(PrimaryButtonText));
            Validate();
        }

        partial void OnSelectedLoaderVersionChanged(ModLoaderInfo? value)
        {
            SyncSelectedVersionIntoEntry();
            OnPropertyChanged(nameof(LoaderSummary));
            OnPropertyChanged(nameof(CreationSummary));
            OnPropertyChanged(nameof(PrimaryButtonText));
            Validate();
        }

        partial void OnInstanceNameChanged(string value)
        {
            if (!string.Equals(value, MinecraftVersion, StringComparison.Ordinal))
            {
                HasCustomInstanceName = !string.IsNullOrWhiteSpace(value);
            }

            OnPropertyChanged(nameof(InstanceNameOrPlaceholder));
            OnPropertyChanged(nameof(CreationSummary));
            Validate();
        }

        partial void OnMinecraftVersionChanged(string value)
        {
            OnPropertyChanged(nameof(HasSelectedVersion));
            OnPropertyChanged(nameof(VersionSummary));
            OnPropertyChanged(nameof(SelectedVersionTypeLabel));
            OnPropertyChanged(nameof(CreationSummary));
            Validate();
        }

        partial void OnGameDirectoryChanged(string value)
        {
            OnPropertyChanged(nameof(HasGameDirectory));
            OnPropertyChanged(nameof(CurrentDirectoryName));
            Validate();
        }

        partial void OnIsVersionPickerExpandedChanged(bool value)
        {
            OnPropertyChanged(nameof(VersionPickerToggleText));
            OnPropertyChanged(nameof(ShowVersionPicker));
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

            if (string.IsNullOrWhiteSpace(GameDirectory))
            {
                ErrorMessage = "请选择实例目录";
                CanConfirm = false;
                return;
            }

            if (!Directory.Exists(GameDirectory))
            {
                ErrorMessage = "实例目录不存在";
                CanConfirm = false;
                return;
            }

            if (!string.IsNullOrWhiteSpace(SelectedLoaderType) && SelectedLoaderVersion is null)
            {
                ErrorMessage = "请选择加载器版本";
                CanConfirm = false;
                return;
            }

            ErrorMessage = string.Empty;
            CanConfirm = true;
        }

        [RelayCommand]
        private void ToggleVersionPicker()
        {
            if (CanBrowseVersionList)
            {
                IsVersionPickerExpanded = !IsVersionPickerExpanded;
            }
        }

        [RelayCommand]
        private void SelectLoader(string loaderType)
        {
            var entry = LoaderEntries.FirstOrDefault(item => string.Equals(item.Type, loaderType, StringComparison.Ordinal));
            if (entry == null)
            {
                return;
            }

            foreach (var item in LoaderEntries)
            {
                item.IsExpanded = false;
            }

            if (!entry.HasAvailableVersions)
            {
                SelectedLoaderType = string.Empty;
                SelectedLoaderVersion = null;
                entry.IsExpanded = true;
                OnPropertyChanged(nameof(LoaderSummary));
                OnPropertyChanged(nameof(CreationSummary));
                OnPropertyChanged(nameof(PrimaryButtonText));
                Validate();
                return;
            }

            if (string.Equals(SelectedLoaderType, loaderType, StringComparison.Ordinal))
            {
                SelectedLoaderType = string.Empty;
                SelectedLoaderVersion = null;
                entry.IsExpanded = true;
                OnPropertyChanged(nameof(LoaderSummary));
                OnPropertyChanged(nameof(CreationSummary));
                OnPropertyChanged(nameof(PrimaryButtonText));
                Validate();
                return;
            }

            SelectedLoaderType = loaderType;
            entry.IsExpanded = true;
            SelectedLoaderVersion = entry.SelectedVersion;
            SyncSelectedVersionIntoEntry();
            OnPropertyChanged(nameof(IsVanillaSelected));
        }

        [RelayCommand]
        private void SelectVanilla()
        {
            SelectedLoaderType = string.Empty;
            SelectedLoaderVersion = null;

            foreach (var entry in LoaderEntries)
            {
                entry.IsExpanded = false;
                entry.SelectedVersion = entry.Versions.FirstOrDefault(loader => loader.IsRecommended) ?? entry.Versions.FirstOrDefault();
            }

            OnPropertyChanged(nameof(IsVanillaSelected));
            OnPropertyChanged(nameof(LoaderSummary));
            OnPropertyChanged(nameof(CreationSummary));
            OnPropertyChanged(nameof(PrimaryButtonText));
            Validate();
        }

        [RelayCommand]
        private void SelectLoaderVersion(object? parameter)
        {
            if (parameter is not LoaderVersionSelection selection)
            {
                return;
            }

            var entry = LoaderEntries.FirstOrDefault(item => item.Type == selection.LoaderType);
            if (entry == null)
            {
                return;
            }

            SelectedLoaderType = selection.LoaderType;
            SelectedLoaderVersion = selection.Version;
            entry.SelectedVersion = selection.Version;
            SyncSelectedVersionIntoEntry();
            Validate();
        }

        [RelayCommand]
        private void Confirm()
        {
            if (!CanConfirm)
            {
                Validate();
                return;
            }

            DialogResult = Ursa.Controls.DialogResult.OK;
            Close();
        }

        [RelayCommand]
        private void Cancel()
        {
            DialogResult = Ursa.Controls.DialogResult.Cancel;
            Close();
        }

        private void SetSuggestedInstanceName(string version)
        {
            if (HasCustomInstanceName)
            {
                return;
            }

            InstanceName = version;
            HasCustomInstanceName = false;
        }

        private static string GetVersionTypeLabel(string version)
        {
            if (string.IsNullOrWhiteSpace(version))
            {
                return "未选择版本";
            }

            if (version.Contains("snapshot", StringComparison.OrdinalIgnoreCase) || version.Contains('w'))
            {
                return "快照";
            }

            return "正式版";
        }

        private void UpdateLoaderEntries()
        {
            LoaderEntries.Clear();

            AddLoaderEntry("Forge", "Forge", Symbol.Box);
            AddLoaderEntry("NeoForge", "NeoForge", Symbol.BranchFork);
            AddLoaderEntry("Fabric", "Fabric", Symbol.Flash);
            AddLoaderEntry("Quilt", "Quilt", Symbol.AppsListDetail);
            AddLoaderEntry("Optifine", "OptiFine", Symbol.ImageSparkle);

            if (!string.IsNullOrWhiteSpace(SelectedLoaderType) && !LoaderEntries.Any(entry => entry.Type == SelectedLoaderType && entry.HasAvailableVersions))
            {
                SelectedLoaderType = string.Empty;
                SelectedLoaderVersion = null;
            }

            foreach (var entry in LoaderEntries)
            {
                entry.IsExpanded = entry.Type == SelectedLoaderType;
            }

            RaiseLoaderAvailabilityChanged();
        }

        private async Task LoadLoaderGroupAsync(string version, string key, ModLoaderType type)
        {
            var loaders = await _modLoaderHelper.GetAvailableModLoaders(version, type);
            if (loaders.Count > 0)
            {
                _loaderMap[key] = loaders;
            }
        }

        private void AddLoaderEntry(string key, string displayName, Symbol iconSymbol)
        {
            var hasAvailableVersions = _loaderMap.TryGetValue(key, out var loaders) && loaders.Count > 0;
            LoaderEntries.Add(new LoaderEntry
            {
                Type = key,
                DisplayName = displayName,
                Description = GetLoaderDescription(key),
                LatestVersion = hasAvailableVersions
                    ? loaders!.FirstOrDefault(loader => loader.IsRecommended)?.Version ?? loaders.First().Version
                    : string.Empty,
                PublishedAtText = hasAvailableVersions
                    ? FormatPublishedAt(loaders!.FirstOrDefault(loader => loader.IsRecommended)?.PublishedAt ?? loaders.First().PublishedAt)
                    : string.Empty,
                IconSymbol = iconSymbol,
                HasAvailableVersions = hasAvailableVersions,
                Versions = hasAvailableVersions ? loaders! : [],
                SelectedVersion = hasAvailableVersions ? loaders!.FirstOrDefault(loader => loader.IsRecommended) ?? loaders.First() : null,
                IsExpanded = false
            });
        }

        private void RaiseLoaderAvailabilityChanged()
        {
            OnPropertyChanged(nameof(CanConfigureLoader));
            OnPropertyChanged(nameof(LoaderSummary));
            OnPropertyChanged(nameof(CreationSummary));
            OnPropertyChanged(nameof(PrimaryButtonText));
            OnPropertyChanged(nameof(IsVanillaSelected));
            OnPropertyChanged(nameof(ForgeEntry));
            OnPropertyChanged(nameof(NeoForgeEntry));
            OnPropertyChanged(nameof(FabricEntry));
            OnPropertyChanged(nameof(QuiltEntry));
            OnPropertyChanged(nameof(OptifineEntry));
            OnPropertyChanged(nameof(LiteLoaderEntry));
        }

        private static string GetLoaderDescription(string type)
        {
            return type switch
            {
                "Forge" => "兼容传统大型 Mod 生态",
                "Fabric" => "轻量快速，适合新版本",
                "NeoForge" => "新一代 Forge 分支",
                "Quilt" => "基于 Fabric 扩展生态",
                "Optifine" => "偏画面优化与着色器",
                _ => string.Empty
            };
        }

        private static string FormatPublishedAt(DateTime? publishedAt)
        {
            return publishedAt.HasValue
                ? $"发布于 {publishedAt.Value:yyyy/MM/dd HH:mm}"
                : "发布时间未知";
        }

        private LoaderEntry GetLoaderEntry(string key, string displayName, Symbol iconSymbol)
        {
            return LoaderEntries.FirstOrDefault(entry => entry.Type == key)
                ?? new LoaderEntry
                {
                    Type = key,
                    DisplayName = displayName,
                    Description = GetLoaderDescription(key),
                    IconSymbol = iconSymbol,
                    HasAvailableVersions = false,
                    Versions = [],
                    IsExpanded = false
                };
        }

        private void SyncSelectedVersionIntoEntry()
        {
            foreach (var entry in LoaderEntries)
            {
                if (entry.Type == SelectedLoaderType)
                {
                    entry.SelectedVersion = SelectedLoaderVersion;
                }
                else if (string.IsNullOrWhiteSpace(SelectedLoaderType))
                {
                    entry.SelectedVersion = entry.Versions.FirstOrDefault(loader => loader.IsRecommended) ?? entry.Versions.FirstOrDefault();
                }
            }
        }
    }

    public sealed class LoaderEntry : ObservableObject
    {
        public string Type { get; init; } = string.Empty;
        public string DisplayName { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public string LatestVersion { get; init; } = string.Empty;
        public string PublishedAtText { get; init; } = string.Empty;
        public Symbol IconSymbol { get; init; }
        public bool HasAvailableVersions { get; init; }
        public string StatusText => HasAvailableVersions ? "可以添加" : "无可用版本";
        public List<ModLoaderInfo> Versions { get; init; } = [];

        private ModLoaderInfo? _selectedVersion;
        public ModLoaderInfo? SelectedVersion
        {
            get => _selectedVersion;
            set => SetProperty(ref _selectedVersion, value);
        }

        private bool _isExpanded;
        public bool IsExpanded
        {
            get => _isExpanded;
            set => SetProperty(ref _isExpanded, value);
        }
    }

    public sealed class LoaderVersionSelection
    {
        public string LoaderType { get; init; } = string.Empty;
        public ModLoaderInfo Version { get; init; } = null!;
    }
}
