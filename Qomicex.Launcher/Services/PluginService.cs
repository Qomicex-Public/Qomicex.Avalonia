using Avalonia;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using Qomicex.Core.Common;
using Qomicex.Launcher.ViewModels;
using Qomicex.PluginSDK.Core;
using Qomicex.PluginSDK.Interfaces;
using Qomicex.PluginSDK.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Qomicex.Launcher.Services;

public sealed partial class PluginService
{
    private readonly string _pluginsDir;
    private readonly List<PluginLoadContext> _contexts = [];
    private readonly Dictionary<string, IPlugin> _plugins = new();

    public PluginService()
    {
        _pluginsDir = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "QML", "Plugins");
        if (!Directory.Exists(_pluginsDir))
        {
            Directory.CreateDirectory(_pluginsDir);
        }
    }

    public async Task<Result<int, PluginError>> LoadAllPluginsAsync(IServiceProvider services)
    {
        try
        {
            int count = 0;
            foreach (var dll in Directory.GetFiles(_pluginsDir, "*.dll", SearchOption.AllDirectories))
            {
                var result = await LoadSinglePluginAsync(dll, services);
                if (result.IsSuccess) count++;
            }
            return Result<int, PluginError>.Success(count);
        }
        catch (Exception ex)
        {
            return Result<int, PluginError>.Failure(new PluginError
            {
                Code = "LOAD_ALL_FAILED",
                Message = ex.Message
            });
        }
    }

    private async Task<Result<bool, PluginError>> LoadSinglePluginAsync(string dllPath, IServiceProvider services)
    {
        try
        {
            var context = new PluginLoadContext(dllPath);
            _contexts.Add(context);

            var assembly = context.LoadFromAssemblyPath(dllPath);
            var pluginTypes = assembly.GetTypes()
                .Where(t => typeof(IPlugin).IsAssignableFrom(t) && !t.IsAbstract && !t.IsInterface);

            foreach (var type in pluginTypes)
            {
                if (Activator.CreateInstance(type) is IPlugin plugin)
                {
                    var initResult = await plugin.InitializeAsync(services);
                    if (initResult.IsFailure)
                        return initResult;

                    plugin.IsEnabled = true;
                    _plugins[plugin.Id] = plugin;

                    // 主题插件
                    if (plugin is IThemeProvider themeProvider)
                    {
                        var dict = themeProvider.GetResourceDictionary();
                        // 修复：用 MergedDictionaries 而不是 Styles（避免 IStyle 转换错误）
                        Application.Current?.Resources.MergedDictionaries.Add(dict);
                    }

                    // 设置页面插件
                    if (plugin is ISettingsPageProvider settingsProvider)
                    {
                        var vmObj = settingsProvider.GetViewModel();
                        var viewObj = settingsProvider.GetView();

                        if (vmObj is ObservableObject vm && viewObj is UserControl view)
                        {
                            var settingsVM = services.GetRequiredService<SettingsViewModel>();
                            settingsVM.AddPluginSettingsPage(settingsProvider.PageTitle, vm, view);
                        }
                    }
                }
            }

            return Result<bool, PluginError>.Success(true);
        }
        catch (Exception ex)
        {
            return Result<bool, PluginError>.Failure(new PluginError
            {
                Code = "SINGLE_LOAD_FAILED",
                Message = ex.Message
            });
        }
    }

    public IPlugin? GetPlugin(string id) => _plugins.GetValueOrDefault(id);

    public IEnumerable<IPlugin> GetAllPlugins() => _plugins.Values;

    public async Task<Result<bool, PluginError>> SetPluginEnabledAsync(string id, bool enabled, IServiceProvider services)
    {
        if (!_plugins.TryGetValue(id, out var plugin))
        {
            return Result<bool, PluginError>.Failure(new PluginError
            {
                Code = "PLUGIN_NOT_FOUND",
                Message = $"Plugin '{id}' not found"
            });
        }

        try
        {
            if (!enabled && plugin.IsEnabled)
            {
                var shutdownResult = await plugin.ShutdownAsync();
                if (shutdownResult.IsFailure)
                    return shutdownResult;

                plugin.IsEnabled = false;
            }
            else if (enabled && !plugin.IsEnabled)
            {
                var initResult = await plugin.InitializeAsync(services);
                if (initResult.IsFailure)
                    return initResult;

                plugin.IsEnabled = true;
            }

            return Result<bool, PluginError>.Success(true);
        }
        catch (Exception ex)
        {
            return Result<bool, PluginError>.Failure(new PluginError
            {
                Code = "TOGGLE_FAILED",
                Message = ex.Message
            });
        }
    }

    public IEnumerable<T> GetExtensions<T>() where T : class
        => _plugins.Values.OfType<T>();

    public async Task UnloadAllPluginsAsync()
    {
        foreach (var context in _contexts)
        {
            context.Unload();
        }
        _contexts.Clear();
        _plugins.Clear();
    }
}