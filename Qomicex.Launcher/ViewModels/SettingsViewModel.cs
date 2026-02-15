using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FluentIcons.Common;
using Microsoft.Extensions.DependencyInjection;
using Qomicex.Launcher.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace Qomicex.Launcher.ViewModels
{
    public partial class SettingsViewModel : PageViewModelBase
    {
        [ObservableProperty] private ViewModelBase? _currentModule;

        // 当前选中的左侧分类
        [ObservableProperty] private SettingCategory? _selectedCategory;

        public ObservableCollection<SettingCategory> Categories { get; } = new ObservableCollection<SettingCategory>
        {
            new SettingCategory("Settings_Appearance", Symbol.DarkTheme, "Appearance"),
            new SettingCategory("Settings_GameSettings", Symbol.Games, "Game"),
            new SettingCategory("Settings_LauncherSettings", Symbol.LauncherSettings, "Launcher"),
            new SettingCategory("Settings_JavaManager", Symbol.DrinkCoffee, "JavaManager"),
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

                // 如果是游戏设置页面，刷新 Java 列表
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
    }
}
