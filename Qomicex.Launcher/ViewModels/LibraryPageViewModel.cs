using CommunityToolkit.Mvvm.ComponentModel;
using Qomicex.Launcher.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace Qomicex.Launcher.ViewModels
{
    public partial class LibraryPageViewModel : ViewModelBase
    {
        // 全部版本集合
        private readonly ObservableCollection<VersionEntry> _allVersions = [];
        // 过滤后的版本集合
        [ObservableProperty]
        private ObservableCollection<VersionEntry> filteredVersions = [];

        [ObservableProperty]
        private string searchText = string.Empty;

        public LibraryPageViewModel()
        {
            // 定义版本数组
            var assemblyName = System.Reflection.Assembly.GetExecutingAssembly().GetName().Name;

            var uri = $"avares://{assemblyName}/Assets/Images/Test.jpg";

            var versionItems = new[]
            {
                new VersionEntry
                {
                    Name = "Minecraft 原版快照",
                    Version = "1.21.0",
                    DisplayVersion = "1.21.0",
                    Icon = uri,
                    PlayTimeSeconds = 12480,
                    IsPinned = true
                },
                new VersionEntry
                {
                    Name = "我的世界纯净Fabric",
                    Version = "1.20.1-fabric",
                    DisplayVersion = "1.20.1",
                    Icon = uri,
                    PlayTimeSeconds = 0
                },
                new VersionEntry
                {
                    Name = "RLCraft 苦难生存",
                    Version = "2.9.3",
                    DisplayVersion = "1.12.2",
                    Icon = uri,
                    PlayTimeSeconds = 567231
                },
                new VersionEntry
                {
                    Name = "All the Mods 9",
                    Version = "0.2.59",
                    DisplayVersion = "1.20.1",
                    Icon = uri,
                    PlayTimeSeconds = 84320
                }
            };

            // 批量添加到ObservableCollection
            versionItems.ToList().ForEach(_allVersions.Add);

            // 初始显示
            UpdateFilteredVersions();

        }
        partial void OnSearchTextChanged(string value)
        {
            UpdateFilteredVersions();
        }

        private void UpdateFilteredVersions()
        {
            var query = SearchText?.Trim().ToLowerInvariant() ?? string.Empty;

            var result = _allVersions
                .OrderByDescending(v => v.IsPinned)
                .ThenBy(v => v.Name)
                .Where(v =>
                    string.IsNullOrEmpty(query) ||
                    v.Name?.ToLowerInvariant().Contains(query) == true ||
                    v.Version?.ToLowerInvariant().Contains(query) == true ||
                    v.DisplayVersion?.ToLowerInvariant().Contains(query) == true)
                .ToList();

            FilteredVersions.Clear();
            foreach (var item in result)
                FilteredVersions.Add(item);
        }
    }
}
