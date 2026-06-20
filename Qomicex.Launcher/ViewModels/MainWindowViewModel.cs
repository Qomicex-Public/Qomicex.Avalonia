using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FluentIcons.Common;
using Microsoft.Extensions.DependencyInjection;
using Qomicex.Launcher.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Qomicex.Launcher.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        [ObservableProperty]
        private bool _isPaneOpen = true; // 默认展开

        [RelayCommand]
        private void TogglePane() => IsPaneOpen = !IsPaneOpen;
        [ObservableProperty]
        private NavItem? _selectedNavItem;
        [ObservableProperty]
        private PageViewModelBase? _currentPage;
        private readonly Dictionary<string, PageViewModelBase> _pageCache = new();

        private readonly IServiceProvider _serviceProvider;

        public MainWindowViewModel(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;

            // 初始化选中首页
            SelectedNavItem = NavItems.FirstOrDefault(x => x.Tag == "Home");

            // 订阅导航服务
            NavigationService.Instance.NavigationRequested += OnNavigationRequested;
        }

        private void OnNavigationRequested(string tag)
        {
            Navigate(tag);
        }

        public class NavItem : ObservableObject
        {
            public string Key { get; }
            public Symbol Icon { get; set; }
            public string Tag { get; set; }

            // 这里的 Title 属性直接从 Manager 获取翻译
            public string Title => LanguageManager.Instance[Key];

            private bool _isSelected;
            public bool IsSelected
            {
                get => _isSelected;
                set => SetProperty(ref _isSelected, value);
            }

            public NavItem(string key, Symbol icon, string tag)
            {
                Key = key;
                Icon = icon;
                Tag = tag;

                LanguageManager.Instance.PropertyChanged += (s, e) =>
                {
                    if (e.PropertyName == "Item[]") // 当索引器变动时
                    {
                        // 通知界面 Title 属性变了，界面就会重新去取新的翻译
                        OnPropertyChanged(nameof(Title));
                    }
                };
            }
        }

        // 初始化列表时传入 Key
        public ObservableCollection<NavItem> NavItems { get; } =
        [
            new NavItem("Nav_Home", Symbol.Home, "Home"),
            new NavItem("Nav_Instances", Symbol.Games, "Instances"),
            new NavItem("Nav_Download", Symbol.ArrowDownload, "Download"),
            new NavItem("Nav_Accounts",Symbol.Person,"Accounts"),
            new NavItem("Nav_ResourceCenter", Symbol.Library, "ResourceCenter"),
            new NavItem("Nav_Settings", Symbol.Settings, "Settings")
        ];
        partial void OnSelectedNavItemChanged(NavItem? value)
        {
            if (value is not null && !string.IsNullOrWhiteSpace(value.Tag))
            {
                Navigate(value.Tag);
                foreach (var item in NavItems)
                {
                    item.IsSelected = item == value;
                }
            }
        }

        /// <summary>
        /// 页面导航方法
        /// </summary>
        /// <param name="tag">页面标识，不可为null/空白字符串</param>
        private void Navigate(string tag)
        {
            if (string.IsNullOrWhiteSpace(tag)) tag = "Home";

            if (!_pageCache.ContainsKey(tag))
            {
                _pageCache[tag] = tag switch
                {
                    "Home" => _serviceProvider.GetRequiredService<HomeViewModel>(),
                    "Instances" => _serviceProvider.GetRequiredService<InstancesViewModel>(),
                    "Download" => _serviceProvider.GetRequiredService<ViewModels.Pages.DownloadViewModel>(),
                    "ResourceCenter" => _serviceProvider.GetRequiredService<ViewModels.Pages.ResourceCenterViewModel>(),
                    "SearchResult" => _serviceProvider.GetRequiredService<ViewModels.Pages.SearchResultViewModel>(),
                    "Settings" => _serviceProvider.GetRequiredService<SettingsViewModel>(),
                    "Accounts" => _serviceProvider.GetRequiredService<AccountManagementViewModel>(),
                    _ => _serviceProvider.GetRequiredService<HomeViewModel>()
                };
            }

            CurrentPage = _pageCache[tag];

            // 搜索结果页：传递关键词
            if (tag == "SearchResult" && CurrentPage is ViewModels.Pages.SearchResultViewModel searchVm)
            {
                var keyword = Services.NavigationService.Instance.PendingSearchKeyword;
                if (!string.IsNullOrEmpty(keyword))
                {
                    Services.NavigationService.Instance.PendingSearchKeyword = null;
                    searchVm.SetSearchKeywordAsync(keyword).ContinueWith(t =>
                    {
                        if (t.IsFaulted)
                            System.Diagnostics.Debug.WriteLine($"[SearchResult] 搜索失败: {t.Exception?.InnerException?.Message}");
                    }, System.Threading.Tasks.TaskScheduler.Default);
                }
            }
        }
    }
}
