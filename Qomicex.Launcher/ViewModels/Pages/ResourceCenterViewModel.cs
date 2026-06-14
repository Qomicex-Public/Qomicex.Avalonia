using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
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
    public partial class ResourceCenterViewModel : PageViewModelBase
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IConfigurationService _configurationService;
        private readonly ResourceService _resourceService;
        private const string LAUNCHER_CONFIG_KEY = "LauncherConfig";

        // ===================== 顶部菜单（顺序：模组→整合包→光影→材质→地图，默认模组） =====================
        public ObservableCollection<ResourceCategory> Categories { get; } = new()
        {
            new ResourceCategory("Resource_Mods",          "Mod",      ResourceType.Mod),
            new ResourceCategory("Resource_Modpacks",      "Modpack",  ResourceType.Modpack),
            new ResourceCategory("Resource_Shaders",       "Shader",   ResourceType.Shader),
            new ResourceCategory("Resource_ResourcePacks", "Material", ResourceType.Material),
            new ResourceCategory("Resource_Maps",          "Map",      ResourceType.Map),
        };

        [ObservableProperty]
        private ResourceCategory? _selectedCategory;

        // ===================== 来源 =====================
        private static readonly List<SourceOption> AllSourceOptions = new()
        {
            new SourceOption("Resource_Source_CurseForge", ResourceSourceType.CurseForge),
            new SourceOption("Resource_Source_Modrinth",   ResourceSourceType.Modrinth),
            new SourceOption("Resource_Source_FTB",        ResourceSourceType.FTB),
        };

        /// <summary>不含 FTB 的来源列表</summary>
        private static readonly List<SourceOption> SourceOptionsNoFtb = new()
        {
            new SourceOption("Resource_Source_CurseForge", ResourceSourceType.CurseForge),
            new SourceOption("Resource_Source_Modrinth",   ResourceSourceType.Modrinth),
        };

        /// <summary>当前可用的来源列表（非整合包时隐藏 FTB）</summary>
        [ObservableProperty]
        private ObservableCollection<SourceOption> _availableSourceOptions = new(SourceOptionsNoFtb);

        [ObservableProperty]
        private SourceOption _selectedSource;

        /// <summary>FTB 仅整合包可用</summary>
        [ObservableProperty]
        private bool _isFtbAvailable;

        // ===================== 筛选 & 排序 =====================
        [ObservableProperty]
        private ObservableCollection<CategoryFilterOption> _categoryFilters = new();

        [ObservableProperty]
        private CategoryFilterOption? _selectedCategoryFilter;

        public ObservableCollection<SortOption> SortOptions { get; } = new()
        {
            new SortOption("Resource_Sort_Downloads",   ResourceSortType.Downloads),
            new SortOption("Resource_Sort_LastUpdated", ResourceSortType.LastUpdated),
            new SortOption("Resource_Sort_Name",        ResourceSortType.Name),
            new SortOption("Resource_Sort_Newest",      ResourceSortType.Newest),
        };

        [ObservableProperty]
        private SortOption _selectedSort;

        // ===================== 搜索 =====================
        [ObservableProperty]
        private bool _isSearchActive;

        [ObservableProperty]
        private string _searchText = string.Empty;

        // ===================== 内容区 =====================
        [ObservableProperty]
        private ViewModelBase? _currentModule;

        [ObservableProperty]
        private string _breadcrumb = string.Empty;

        /// <summary>筛选排序栏可见性：非搜索态</summary>
        public bool IsFilterBarVisible => !IsSearchActive;

        private readonly Dictionary<string, ViewModelBase> _moduleCache = new();

        public ResourceCenterViewModel(
            IServiceProvider serviceProvider,
            IConfigurationService configurationService,
            ResourceService resourceService)
        {
            _serviceProvider = serviceProvider;
            _configurationService = configurationService;
            _resourceService = resourceService;

            // 先初始化来源/排序（避免 SelectedCategory 触发 OnChanged 时空引用）
            SelectedSource = AvailableSourceOptions[0]; // CurseForge
            SelectedSort = SortOptions[0];    // Downloads

            // 默认选中模组（触发 OnSelectedCategoryChanged → SwitchModule → ReloadCurrentModule）
            SelectedCategory = Categories.FirstOrDefault();

            // 订阅展示模式变更
            AppearanceSettingsViewModel.ResourceCenterDisplayModeChanged += OnDisplayModeChanged;
        }

        // ===================== 分类切换 =====================
        partial void OnSelectedCategoryChanged(ResourceCategory? value)
        {
            if (value == null) return;

            bool wasFtbAvailable = IsFtbAvailable;

            // FTB 仅整合包
            IsFtbAvailable = value.ResourceType == ResourceType.Modpack;

            // 仅在 FTB 可用性变化时替换来源列表实例（避免 Clear 触发 ComboBox 清空 SelectedSource）
            if (IsFtbAvailable != wasFtbAvailable)
            {
                var options = IsFtbAvailable ? AllSourceOptions : SourceOptionsNoFtb;
                AvailableSourceOptions = new ObservableCollection<SourceOption>(options);

                // 从新集合匹配旧选中项
                SelectedSource = AvailableSourceOptions
                    .FirstOrDefault(o => o.Type == ResourceSourceType.CurseForge)
                    ?? AvailableSourceOptions[0];
            }

            // 如果当前来源是 FTB 但切到非整合包，回退到 CurseForge
            if (!IsFtbAvailable && SelectedSource?.Type == ResourceSourceType.FTB)
                SelectedSource = AvailableSourceOptions
                    .FirstOrDefault(o => o.Type == ResourceSourceType.CurseForge)
                    ?? AvailableSourceOptions[0];

            // 更新分类筛选项
            CategoryFilters = new ObservableCollection<CategoryFilterOption>(
                ResourceCategoryHelper.GetCategoryFilters(value.ResourceType));
            SelectedCategoryFilter = CategoryFilters.FirstOrDefault();

            // 同步选中态
            foreach (var cat in Categories)
                cat.IsSelected = cat == value;

            SwitchModule(value.Tag);
        }

        /// <summary>顶部菜单按钮点击</summary>
        [RelayCommand]
        private void SelectCategory(ResourceCategory? category)
        {
            if (category != null)
                SelectedCategory = category;
        }

        partial void OnSelectedSourceChanged(SourceOption value)
        {
            if (value != null)
                ReloadCurrentModule();
        }

        partial void OnSelectedCategoryFilterChanged(CategoryFilterOption? value)
        {
            ReloadCurrentModule();
        }

        partial void OnSelectedSortChanged(SortOption value)
        {
            ReloadCurrentModule();
        }

        // ===================== 子模块切换 =====================
        private void SwitchModule(string tag)
        {
            if (_moduleCache.TryGetValue(tag, out var vm))
            {
                CurrentModule = vm;
                ReloadCurrentModule();
                return;
            }

            ViewModelBase? newVm = tag switch
            {
                "Mod" => _serviceProvider.GetRequiredService<ModListViewModel>(),
                "Modpack" => _serviceProvider.GetRequiredService<ModpackListViewModel>(),
                "Shader" => _serviceProvider.GetRequiredService<ShaderListViewModel>(),
                "Material" => _serviceProvider.GetRequiredService<ResourcePackListViewModel>(),
                "Map" => _serviceProvider.GetRequiredService<ShaderListViewModel>(), // TODO: MapListViewModel
                _ => _serviceProvider.GetRequiredService<ModListViewModel>()
            };

            _moduleCache[tag] = newVm;
            CurrentModule = newVm;

            // 同步搜索状态到新模块
            if (newVm is IResourceListViewModel listVm)
                listVm.IsParentSearchActive = IsSearchActive;

            Breadcrumb = SelectedCategory?.DisplayName ?? string.Empty;
            ReloadCurrentModule();
        }

        /// <summary>触发子模块重新加载数据</summary>
        private async void ReloadCurrentModule()
        {
            if (CurrentModule is ModListViewModel modVm)
                await ReloadListAsync(modVm, ResourceType.Mod);

            else if (CurrentModule is ModpackListViewModel modpackVm)
                await ReloadListAsync(modpackVm, ResourceType.Modpack);

            else if (CurrentModule is ResourcePackListViewModel packVm)
                await ReloadListAsync(packVm, ResourceType.Material);

            else if (CurrentModule is ShaderListViewModel shaderVm)
            {
                var type = SelectedCategory?.ResourceType ?? ResourceType.Shader;
                await ReloadListAsync(shaderVm, type);
            }
        }

        private async Task ReloadListAsync(IResourceListViewModel listVm, ResourceType type)
        {
            if (listVm is not ViewModelBase vmBase) return;

            // 设置 Loading
            if (vmBase is ModListViewModel m) m.IsLoading = true;
            else if (vmBase is ModpackListViewModel mp) mp.IsLoading = true;
            else if (vmBase is ResourcePackListViewModel rp) rp.IsLoading = true;
            else if (vmBase is ShaderListViewModel s) s.IsLoading = true;

            try
            {
                if (SelectedSource == null) return;
                var catId = SelectedCategoryFilter?.Id ?? 0;
                var items = await _resourceService.GetResourcesAsync(
                    type, SelectedSource.Type, catId, SelectedSort.Type);

                if (vmBase is ModListViewModel m2)
                {
                    m2.Items = new ObservableCollection<ResourceItem>(items);
                    m2.CurrentPage = 1;
                    m2.HasMore = items.Count == 20;
                    m2.IsLoading = false;
                }
                else if (vmBase is ModpackListViewModel mp2)
                {
                    mp2.Items = new ObservableCollection<ResourceItem>(items);
                    mp2.CurrentPage = 1;
                    mp2.HasMore = items.Count == 20;
                    mp2.IsLoading = false;
                }
                else if (vmBase is ResourcePackListViewModel rp2)
                {
                    rp2.Items = new ObservableCollection<ResourceItem>(items);
                    rp2.CurrentPage = 1;
                    rp2.HasMore = items.Count == 20;
                    rp2.IsLoading = false;
                }
                else if (vmBase is ShaderListViewModel s2)
                {
                    s2.Items = new ObservableCollection<ResourceItem>(items);
                    s2.CurrentPage = 1;
                    s2.HasMore = items.Count == 20;
                    s2.IsLoading = false;
                }
            }
            catch
            {
                if (vmBase is ModListViewModel m3) m3.IsLoading = false;
                else if (vmBase is ModpackListViewModel mp3) mp3.IsLoading = false;
                else if (vmBase is ResourcePackListViewModel rp3) rp3.IsLoading = false;
                else if (vmBase is ShaderListViewModel s3) s3.IsLoading = false;
            }
        }

        // ===================== 搜索 =====================
        partial void OnIsSearchActiveChanged(bool value)
        {
            OnPropertyChanged(nameof(IsFilterBarVisible));

            // 传播到子 VM：搜索激活时隐藏子页面的搜索框
            if (CurrentModule is IResourceListViewModel listVm)
                listVm.IsParentSearchActive = value;
        }

        [RelayCommand]
        private void ActivateSearch()
        {
            IsSearchActive = true;
            SearchText = string.Empty;
        }

        [RelayCommand]
        private void DeactivateSearch()
        {
            IsSearchActive = false;
            SearchText = string.Empty;
        }

        [RelayCommand]
        private void ExecuteSearch()
        {
            if (string.IsNullOrWhiteSpace(SearchText)) return;

            // 导航到独立的搜索结果页面（侧边栏级）
            NavigationService.Instance.NavigateToSearchResult(SearchText.Trim());
            IsSearchActive = false;
            SearchText = string.Empty;
        }

        // ===================== 展示模式 =====================
        public void RefreshAllDisplayModes()
        {
            foreach (var vm in _moduleCache.Values)
            {
                if (vm is IResourceListViewModel listVm)
                    listVm.RefreshDisplayMode();
            }
        }

        private void OnDisplayModeChanged(ResourceDisplayMode newMode)
        {
            RefreshAllDisplayModes();
        }

        public void OnActivated()
        {
            RefreshAllDisplayModes();
            ReloadCurrentModule();
        }
    }
}
