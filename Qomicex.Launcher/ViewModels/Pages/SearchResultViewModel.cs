using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Qomicex.Launcher.Helpers;
using Qomicex.Launcher.Models;
using Qomicex.Launcher.Models.Config;
using Qomicex.Launcher.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace Qomicex.Launcher.ViewModels.Pages
{
    public partial class SearchResultViewModel : PageViewModelBase
    {
        private readonly ResourceService? _resourceService;
        private readonly IConfigurationService? _configurationService;

        // ===================== 搜索关键词 =====================
        [ObservableProperty]
        private string _searchKeyword = string.Empty;

        /// <summary>搜索结果标题</summary>
        public string ResultTitle => $"\"{SearchKeyword}\" 的搜索结果";

        // ===================== 来源 =====================
        public ObservableCollection<SourceOption> SourceOptions { get; } = new()
        {
            new SourceOption("Resource_Source_CurseForge", ResourceSourceType.CurseForge),
            new SourceOption("Resource_Source_Modrinth",   ResourceSourceType.Modrinth),
        };

        [ObservableProperty]
        private SourceOption _selectedSource;

        // ===================== 分类标签（顶部横排） =====================
        public ObservableCollection<ResourceCategory> CategoryTabs { get; } = new()
        {
            new ResourceCategory("Resource_All",             "All",      ResourceType.Mod),
            new ResourceCategory("Resource_Mods",            "Mod",      ResourceType.Mod),
            new ResourceCategory("Resource_Modpacks",        "Modpack",  ResourceType.Modpack),
            new ResourceCategory("Resource_Shaders",         "Shader",   ResourceType.Shader),
            new ResourceCategory("Resource_ResourcePacks",   "Material", ResourceType.Material),
            new ResourceCategory("Resource_Maps",            "Map",      ResourceType.Map),
        };

        [ObservableProperty]
        private ResourceCategory? _selectedCategoryTab;

        // ===================== 分类筛选 =====================
        [ObservableProperty]
        private ObservableCollection<CategoryFilterOption> _categoryFilters = new();

        [ObservableProperty]
        private CategoryFilterOption? _selectedCategoryFilter;

        // ===================== 排序 =====================
        public ObservableCollection<SortOption> SortOptions { get; } = new()
        {
            new SortOption("Resource_Sort_Downloads",   ResourceSortType.Downloads),
            new SortOption("Resource_Sort_LastUpdated", ResourceSortType.LastUpdated),
            new SortOption("Resource_Sort_Name",        ResourceSortType.Name),
            new SortOption("Resource_Sort_Newest",      ResourceSortType.Newest),
        };

        [ObservableProperty]
        private SortOption _selectedSort;

        // ===================== 展示模式 =====================
        [ObservableProperty]
        private ResourceDisplayMode _displayMode = ResourceDisplayMode.CardGrid;

        // ===================== 结果 =====================
        [ObservableProperty]
        private ObservableCollection<ResourceItem> _results = new();

        [ObservableProperty]
        private bool _isLoading;

        [ObservableProperty]
        private int _resultCount;

        public SearchResultViewModel() { }

        public SearchResultViewModel(
            ResourceService resourceService,
            IConfigurationService configurationService)
        {
            _resourceService = resourceService;
            _configurationService = configurationService;

            SelectedSource = SourceOptions[0];
            SelectedSort = SortOptions[0];
            SelectedCategoryTab = CategoryTabs[0];
            CategoryFilters = new ObservableCollection<CategoryFilterOption>(
                ResourceCategoryHelper.GetCategoryFilters(ResourceType.Mod));
            SelectedCategoryFilter = CategoryFilters.FirstOrDefault();

            RefreshDisplayMode();
        }

        /// <summary>由 ResourceCenter 在导航前调用，设置关键词并触发搜索</summary>
        public async Task SetSearchKeywordAsync(string keyword)
        {
            SearchKeyword = keyword;
            OnPropertyChanged(nameof(ResultTitle));
            await ExecuteSearchAsync();
        }

        [RelayCommand]
        private void SelectCategoryTab(ResourceCategory? category)
        {
            if (category != null)
                SelectedCategoryTab = category;
        }

        partial void OnSelectedCategoryTabChanged(ResourceCategory? value)
        {
            if (value == null) return;
            CategoryFilters = new ObservableCollection<CategoryFilterOption>(
                ResourceCategoryHelper.GetCategoryFilters(value.ResourceType));
            SelectedCategoryFilter = CategoryFilters.FirstOrDefault();
            _ = ExecuteSearchAsync();
        }

        partial void OnSelectedSourceChanged(SourceOption value)
        {
            _ = ExecuteSearchAsync();
        }

        partial void OnSelectedCategoryFilterChanged(CategoryFilterOption? value)
        {
            _ = ExecuteSearchAsync();
        }

        partial void OnSelectedSortChanged(SortOption value)
        {
            _ = ExecuteSearchAsync();
        }

        public void RefreshDisplayMode()
        {
            if (_configurationService == null) return;
            var config = _configurationService.Load<LauncherConfig>("LauncherConfig");
            DisplayMode = config?.ResourceCenter?.DisplayMode ?? ResourceDisplayMode.CardGrid;
        }

        [RelayCommand]
        private async Task ExecuteSearchAsync()
        {
            if (string.IsNullOrWhiteSpace(SearchKeyword)) return;
            IsLoading = true;

            try
            {
                var results = await _resourceService.SearchResourcesAsync(
                    SearchKeyword,
                    SelectedCategoryTab?.ResourceType == ResourceType.Mod && SelectedCategoryTab.Tag == "All"
                        ? null : SelectedCategoryTab?.ResourceType,
                    SelectedSource.Type);

                Results = new ObservableCollection<ResourceItem>(results);
                ResultCount = results.Count;
            }
            catch { }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        private void GoBack()
        {
            NavigationService.Instance.NavigateTo("ResourceCenter");
        }
    }
}
