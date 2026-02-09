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

        public ObservableCollection<SettingCategory> Categories { get; } = [
            new SettingCategory("Settings_Appearance", Symbol.DarkTheme, "Appearance"),
        new SettingCategory("Settings_GameSettings", Symbol.Games, "Game"),
        new SettingCategory("Settings_About", Symbol.Info, "About")
        ];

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
            CurrentModule = tag switch
            {
                "Appearance" => new AppearanceSettingsViewModel(),
                "Game" => new GameSettingsViewModel(),
                "About" => new AboutSettingsViewModel(),
                _ => new AppearanceSettingsViewModel()
            };
        }
    }
}
