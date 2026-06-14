using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Qomicex.Launcher.Models;
using Qomicex.Launcher.Models.Config;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System;
using Qomicex.Launcher.Services;
using Qomicex.Core.Modules.Helpers;

namespace Qomicex.Launcher.ViewModels.Pages
{
    public partial class ModpackListViewModel : ViewModelBase, IResourceListViewModel
    {
        private readonly IConfigurationService? _configurationService;
        private readonly ResourceService? _resourceService;
        private const string LAUNCHER_CONFIG_KEY = "LauncherConfig";

        [ObservableProperty]
        private ObservableCollection<ResourceItem> _items = new();

        [ObservableProperty]
        private bool _isLoading;

        [ObservableProperty]
        private string _searchText = string.Empty;

        [ObservableProperty]
        private ResourceDisplayMode _displayMode = ResourceDisplayMode.CardGrid;

        [ObservableProperty]
        private bool _isParentSearchActive;

        [ObservableProperty]
        private int _currentPage = 1;

        [ObservableProperty]
        private bool _hasMore = true;

        public ModpackListViewModel() { }

        public ModpackListViewModel(IConfigurationService configurationService, ResourceService resourceService)
        {
            _configurationService = configurationService;
            _resourceService = resourceService;
            RefreshDisplayMode();
        }

        [RelayCommand]
        public async Task LoadMoreAsync()
        {
            if (_resourceService == null || IsLoading || !HasMore) return;
            IsLoading = true;
            try
            {
                CurrentPage++;
                var items = await _resourceService.GetResourcesAsync(ResourceType.Modpack, ResourceSourceType.CurseForge, page: CurrentPage);
                if (items.Count == 0) HasMore = false;
                else foreach (var item in items) Items.Add(item);
            }
            catch { HasMore = false; }
            finally { IsLoading = false; }
        }

        public void RefreshDisplayMode()
        {
            if (_configurationService == null) return;
            var config = _configurationService.Load<LauncherConfig>(LAUNCHER_CONFIG_KEY);
            DisplayMode = config?.ResourceCenter?.DisplayMode ?? ResourceDisplayMode.CardGrid;
        }

        [RelayCommand]
        public async Task LoadAsync()
        {
            IsLoading = true;
            // TODO: 调用 Core 或 Service 获取整合包列表
            var modpacks = new Core.Modules.Helpers.Resources.Expansion.CurseForge.Modpacks("$2a$10$53uB8X6rreCBbtdTHk1NFOsWwgH7Le.wZ/FX7PhPFsaGUDsMBcY7m");
            
            await Task.Delay(200);
            IsLoading = false;
        }

        [RelayCommand]
        public async Task DownloadAsync(ResourceItem? item)
        {
            if (item == null) return;
            // TODO: 调用下载服务
            await Task.CompletedTask;
        }
    }
}
