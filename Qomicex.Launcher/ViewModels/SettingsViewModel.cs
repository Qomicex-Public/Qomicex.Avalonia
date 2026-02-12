using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FluentIcons.Common;
using Qomicex.Launcher.Models;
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

        public SettingsViewModel()
        {
            // 默认选中第一项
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
                return;
            }

            vm = tag switch
            {
                "Appearance" => new AppearanceSettingsViewModel(),
                "Game" => new GameSettingsViewModel(),
                "Launcher" => new LauncherSettingsViewModel(),
                "JavaManager" => new JavaManagerViewModel(),
                "About" => new AboutSettingsViewModel(),
                _ => new AppearanceSettingsViewModel()
            };

            _moduleCache[tag] = vm;
            CurrentModule = vm;
        }
    }
}
