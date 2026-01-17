using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Qomicex.Launcher.Helpers;
using Qomicex.Launcher.Models;
using Qomicex.Launcher.Services;
using Qomicex.Launcher.ViewModels.Dialogs;
using Qomicex.Launcher.Views.Dialogs;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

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

        private readonly IDialogService? _dialogService;

        public LibraryPageViewModel(IDialogService dialogService)
        {
            _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
            Initialize();
        }

        public LibraryPageViewModel()
        {
            Initialize();
        }

        private void Initialize()
        {
            // 共同的初始化代码
            LoadVersions();
        }

        private void LoadVersions()
        {

            // 定义版本数组
            var assemblyName = System.Reflection.Assembly.GetExecutingAssembly().GetName().Name;

            var uri = $"/Assets/Images/Blocks/Grass.png";

            var imageBitmap = ImageHelper.LoadEmbeddedImageToBitmap(assemblyName!, uri);

            var versionItems = new[]
            {
                new VersionEntry
                {
                    Name = "Minecraft 原版快照",
                    Version = "1.21.0",
                    DisplayVersion = "1.21.0",
                    Icon = imageBitmap,
                    PlayTimeSeconds = 12480,
                    IsPinned = true
                },
                new VersionEntry
                {
                    Name = "我的世界纯净Fabric",
                    Version = "1.20.1-fabric",
                    DisplayVersion = "1.20.1",
                    Icon = imageBitmap,
                    PlayTimeSeconds = 0
                },
                new VersionEntry
                {
                    Name = "RLCraft 苦难生存",
                    Version = "2.9.3",
                    DisplayVersion = "1.12.2",
                    Icon = imageBitmap,
                    PlayTimeSeconds = 567231
                },
                new VersionEntry
                {
                    Name = "All the Mods 9",
                    Version = "0.2.59",
                    DisplayVersion = "1.20.1",
                    Icon = imageBitmap,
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

        [RelayCommand]
        private async Task AddVersion()
        {
                if (_dialogService == null)
                {
                    //TODO 日志
                    Debug.WriteLine("错误：DialogService 未注入！");
                    return;
                }

                VersionEntry? newVersion = null;

                try
                {
                    newVersion = await _dialogService.ShowDialogAsync<AddVersionDialogViewModel, VersionEntry>(
                        () => new AddVersionDialogViewModel());
                }
                catch (NullReferenceException ex)
                {
                //TODO 日志
                    Debug.WriteLine("DialogService 调用失败: " + ex.Message);
                    return;
                }

                if (newVersion != null)
                {
                    _allVersions.Add(newVersion);
                    UpdateFilteredVersions();
                }
            }
        }
    }

