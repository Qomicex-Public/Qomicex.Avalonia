using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Qomicex.Core.Modules.Helpers.Resources;
using Qomicex.Launcher.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Qomicex.Launcher.ViewModels.Dialogs
{
    public partial class CreateInstanceDialogViewModel : DialogBaseViewModel
    {
        private readonly GameResourceHelper _gameResourceHelper = new();
        private List<GameResourceHelper.VersionInfo>? _versionCache = null;
        private CancellationTokenSource? _filterCts;
        private CancellationTokenSource? _debounceCts;

        [ObservableProperty]
        private int _currentStep = 0;

        [ObservableProperty]
        private string _instanceName = string.Empty;

        [ObservableProperty]
        private string _minecraftVersion = string.Empty;

        [ObservableProperty]
        private string _loaderType = "Vanilla";

        [ObservableProperty]
        private string _loaderVersion = string.Empty;

        [ObservableProperty]
        private string _gameDirectory = string.Empty;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        [ObservableProperty]
        private bool _canConfirm = false;

        [ObservableProperty]
        private ObservableCollection<string> _availableVersions = new();

        [ObservableProperty]
        private ObservableCollection<string> _loaderTypes = new() { "Vanilla", "Forge", "Fabric", "NeoForge", "Quilt" };

        [ObservableProperty]
        private ObservableCollection<string> _availableLoaderVersions = new();

        [ObservableProperty]
        private ObservableCollection<VersionItem> _versionItems = new();

        [ObservableProperty]
        private string _searchText = string.Empty;

        [ObservableProperty]
        private string _selectedFilter = "正式版";

        [ObservableProperty]
        private VersionItem? _selectedVersion;

        [ObservableProperty]
        private bool _isLoading = false;

        [ObservableProperty]
        private bool _isFilterLoading = false;

        public string[] FilterOptions { get; } = { "正式版", "快照", "全部" };

        partial void OnSelectedVersionChanged(VersionItem? value)
        {
            MinecraftVersion = value?.Id ?? string.Empty;
            OnPropertyChanged(nameof(CanGoNext));
        }

        partial void OnSearchTextChanged(string value)
        {
            _ = ApplyFilterAsync();
        }

        partial void OnSelectedFilterChanged(string value)
        {
            _ = DebouncedFilterAsync();
        }

        private async Task DebouncedFilterAsync()
        {
            _debounceCts?.Cancel();
            _debounceCts = new CancellationTokenSource();
            
            try
            {
                IsFilterLoading = true;
                await Task.Delay(100, _debounceCts.Token);
                await ApplyFilterInternalAsync();
            }
            catch (OperationCanceledException)
            {
            }
            finally
            {
                IsFilterLoading = false;
            }
        }

        public async Task LoadVersionsAsync()
        {
            if (_versionCache != null)
            {
                await ApplyFilterAsync();
                return;
            }

            IsLoading = true;
            try
            {
                var timeoutTask = Task.Delay(10000); //10秒超时
                var loadTask = _gameResourceHelper.GetMinecraftListAsync();
                
                var completedTask = await Task.WhenAny(loadTask, timeoutTask);
                
                if (completedTask == timeoutTask)
                {
                    System.Diagnostics.Debug.WriteLine("获取版本列表超时");
                    _versionCache = new List<GameResourceHelper.VersionInfo>();
                }
                else
                {
                    _versionCache = await loadTask;
                }

                await ApplyFilterAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"加载版本列表失败: {ex.Message}");
                _versionCache = new List<GameResourceHelper.VersionInfo>();
                await ApplyFilterAsync();
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task ApplyFilterAsync()
        {
            _filterCts?.Cancel();
            _filterCts = new CancellationTokenSource();
            var token = _filterCts.Token;

            IsFilterLoading = true;
            try
            {
                var items = await Task.Run(() => DoFilter(token), token);

                if (!token.IsCancellationRequested)
                {
                    VersionItems.Clear();
                    foreach (var item in items)
                    {
                        VersionItems.Add(item);
                    }
                }
            }
            catch (OperationCanceledException)
            {
            }
            finally
            {
                IsFilterLoading = false;
            }
        }

        private async Task ApplyFilterInternalAsync()
        {
            _filterCts?.Cancel();
            _filterCts = new CancellationTokenSource();
            var token = _filterCts.Token;

            try
            {
                var items = await Task.Run(() => DoFilter(token), token);

                if (!token.IsCancellationRequested)
                {
                    VersionItems.Clear();
                    foreach (var item in items)
                    {
                        VersionItems.Add(item);
                    }
                }
            }
            catch (OperationCanceledException)
            {
            }
        }

        private List<VersionItem> DoFilter(CancellationToken token)
        {
            var cache = _versionCache;
            if (cache == null) return new List<VersionItem>();

            var filtered = cache.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                filtered = filtered.Where(v => v.Id.Contains(SearchText, StringComparison.OrdinalIgnoreCase));
            }

            filtered = SelectedFilter switch
            {
                "正式版" => filtered.Where(v => v.Type == "release"),
                "快照" => filtered.Where(v => v.Type == "snapshot"),
                _ => filtered
            };

            return filtered.OrderByDescending(v => v.ReleaseTime)
                .Select(v => new VersionItem
                {
                    Id = v.Id ?? "",
                    Type = v.Type,
                    DisplayType = v.Type == "release" ? "正式版" : "快照",
                    Date = v.ReleaseTime.ToString("yyyy-MM-dd"),
                    IsAprilFools = v.Type == "snapshot" && v.ReleaseTime.Month == 4 && v.ReleaseTime.Day == 1
                })
                .ToList();
        }

        [RelayCommand]
        private async Task NextStepAsync()
        {
            if (CurrentStep < 3)
            {
                CurrentStep++;
                
                if (CurrentStep == 1 && _versionCache == null)
                {
                    _ = LoadVersionsAsync();
                }
            }
            else
            {
                Close();
            }
            await Task.CompletedTask;
        }

        [RelayCommand]
        private async Task PreviousStepAsync()
        {
            if (CurrentStep > 0)
            {
                CurrentStep--;
            }
            await Task.CompletedTask;
        }

        [RelayCommand]
        private async Task BrowseDirectoryAsync()
        {
            await Task.CompletedTask;
        }

        partial void OnCurrentStepChanged(int value)
        {
            OnPropertyChanged(nameof(CanGoNext));
            OnPropertyChanged(nameof(CanGoPrevious));
            OnPropertyChanged(nameof(IsLastStep));
            OnPropertyChanged(nameof(NextButtonText));
        }

        partial void OnInstanceNameChanged(string value) => Validate();
        partial void OnMinecraftVersionChanged(string value) => Validate();
        partial void OnGameDirectoryChanged(string value) => Validate();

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
                ErrorMessage = "请选择游戏目录";
                CanConfirm = false;
                return;
            }

            if (!Directory.Exists(GameDirectory))
            {
                ErrorMessage = "游戏目录不存在";
                CanConfirm = false;
                return;
            }

            string versionDir = Path.Combine(GameDirectory, "versions", InstanceName);
            if (Directory.Exists(versionDir))
            {
                ErrorMessage = "该实例名称已存在";
                CanConfirm = false;
                return;
            }

            ErrorMessage = string.Empty;
            CanConfirm = true;
        }

        public bool CanGoNext
        {
            get
            {
                if (CurrentStep >= 3) return false;
                
                if (CurrentStep == 1)
                {
                    return SelectedVersion != null && !string.IsNullOrEmpty(MinecraftVersion);
                }
                
                return true;
            }
        }
        public bool CanGoPrevious => CurrentStep > 0;
        public bool IsLastStep => CurrentStep == 3;
        public string NextButtonText => IsLastStep ? "完成" : "下一步";
    }

}
