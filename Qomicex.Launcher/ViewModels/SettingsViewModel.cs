using CommunityToolkit.Mvvm.ComponentModel;
using FluentIcons.Common;
using Microsoft.Extensions.DependencyInjection;
using Qomicex.Launcher.Models;
using Avalonia.Controls;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace Qomicex.Launcher.ViewModels
{
    public partial class SettingsViewModel : PageViewModelBase
    {
        [ObservableProperty] private ViewModelBase? _currentModule;
        [ObservableProperty] private SettingCategory? _selectedCategory;

        public ObservableCollection<SettingCategory> Categories { get; } = new ObservableCollection<SettingCategory>
        {
            new SettingCategory("Settings_Appearance", Symbol.DarkTheme, "Appearance"),
            new SettingCategory("Settings_GameSettings", Symbol.Games, "Game"),
            new SettingCategory("Settings_LauncherSettings", Symbol.LauncherSettings, "Launcher"),
            new SettingCategory("Settings_JavaManager", Symbol.DrinkCoffee, "JavaManager"),
            new SettingCategory("Settings_PluginManagement", Symbol.PuzzlePiece, "PluginManagement"),
            new SettingCategory("Settings_About", Symbol.Info, "About")
        };

        private readonly System.Collections.Generic.Dictionary<string, ViewModelBase> _moduleCache = new();
        private readonly IServiceProvider _serviceProvider;

        public SettingsViewModel(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            SelectedCategory = Categories.FirstOrDefault();
        }

        partial void OnSelectedCategoryChanged(SettingCategory? value)
        {
            if (value != null)
            {
                SwitchModule(value.Tag);
            }
        }

        private void SwitchModule(string tag)
        {
            if (string.IsNullOrEmpty(tag))
                return;

            if (_moduleCache.TryGetValue(tag, out var vm))
            {
                CurrentModule = vm;
                if (vm is GameSettingsViewModel gameSettingsViewModel)
                {
                    _ = gameSettingsViewModel.RefreshJavaListAsync();
                }
                return;
            }

            vm = tag switch
            {
                "Appearance" => _serviceProvider.GetRequiredService<AppearanceSettingsViewModel>(),
                "Game" => CreateGameSettingsViewModelWithDI(),
                "Launcher" => _serviceProvider.GetRequiredService<LauncherSettingsViewModel>(),
                "JavaManager" => _serviceProvider.GetRequiredService<JavaManagerViewModel>(),
                "PluginManagement" => _serviceProvider.GetRequiredService<PluginManagementViewModel>(),
                "About" => _serviceProvider.GetRequiredService<AboutSettingsViewModel>(),
                _ => _serviceProvider.GetRequiredService<AppearanceSettingsViewModel>()
            };
            _moduleCache[tag] = vm;
            CurrentModule = vm;
        }

        private GameSettingsViewModel CreateGameSettingsViewModelWithDI()
        {
            var vm = _serviceProvider.GetRequiredService<GameSettingsViewModel>();
            vm.OnNavigateToJavaManager = () =>
            {
                SelectedCategory = Categories.FirstOrDefault(c => c.Tag == "JavaManager");
            };
            return vm;
        }

        // ====================== 插件支持 ======================
        public void AddPluginSettingsPage(string title, ObservableObject vm, UserControl view)
        {
            var tag = $"Plugin:{Guid.NewGuid():N}";

            var category = new SettingCategory(title, Symbol.Info, tag);   // TODO: 插件统一用 Info 图标，后续可以改成插件提供
            Categories.Add(category);

            var host = new PluginHostViewModel(title, view, vm);
            _moduleCache[tag] = host;   // 预缓存
        }
    }
}