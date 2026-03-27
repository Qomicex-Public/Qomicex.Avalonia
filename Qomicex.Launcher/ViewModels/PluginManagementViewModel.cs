using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using Qomicex.Launcher.Services;
using Qomicex.PluginSDK.Interfaces;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Qomicex.Launcher.ViewModels
{
    public partial class PluginManagementViewModel : ViewModelBase
    {
        private readonly PluginService _pluginService;
        private readonly IServiceProvider _serviceProvider;
        private readonly Interfaces.IToastService? _toast;

        public ObservableCollection<IPlugin> Plugins { get; } = [];

        [ObservableProperty]
        private string _statusText = string.Empty;

        [ObservableProperty]
        private bool _hasPlugins;

        [ObservableProperty]
        private string _pluginsDir = string.Empty;

        public PluginManagementViewModel(
            PluginService pluginService,
            IServiceProvider serviceProvider,
            Interfaces.IToastService toast)
        {
            _pluginService = pluginService;
            _serviceProvider = serviceProvider;
            _toast = toast;

            PluginsDir = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "QML", "Plugins");

            LoadPlugins();
        }

        private void LoadPlugins()
        {
            Plugins.Clear();
            foreach (var plugin in _pluginService.GetAllPlugins())
            {
                Plugins.Add(plugin);
            }

            HasPlugins = Plugins.Count > 0;
            StatusText = string.Format(
                LanguageManager.Instance["PluginMgr_LoadedCount"], Plugins.Count);
        }

        [RelayCommand]
        private void Refresh()
        {
            LoadPlugins();
            _toast?.Info(StatusText);
        }

        [RelayCommand]
        private void OpenFolder()
        {
            try
            {
                if (!Directory.Exists(PluginsDir))
                    Directory.CreateDirectory(PluginsDir);

                Process.Start(new ProcessStartInfo
                {
                    FileName = PluginsDir,
                    UseShellExecute = true
                });
            }
            catch
            {
                _toast?.Error("无法打开插件目录");
            }
        }

        [RelayCommand]
        private async Task TogglePlugin(IPlugin plugin)
        {
            if (plugin == null) return;

            var result = await _pluginService.SetPluginEnabledAsync(
                plugin.Id, plugin.IsEnabled, _serviceProvider);

            if (result.IsSuccess)
            {
                _toast?.Success(plugin.IsEnabled
                    ? $"{plugin.Name} {LanguageManager.Instance["PluginMgr_Enabled"]}"
                    : $"{plugin.Name} {LanguageManager.Instance["PluginMgr_Disabled"]}");
            }
            else
            {
                // 恢复状态并刷新 UI
                plugin.IsEnabled = !plugin.IsEnabled;
                var index = Plugins.IndexOf(plugin);
                if (index >= 0)
                {
                    Plugins.RemoveAt(index);
                    Plugins.Insert(index, plugin);
                }
                _toast?.Error($"{plugin.Name}: {result.Error.Message}");
            }
        }
    }
}
