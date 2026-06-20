using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using Microsoft.Extensions.DependencyInjection;
using Qomicex.Launcher.Interfaces;
using Qomicex.Launcher.Services;
using Qomicex.Launcher.ViewModels;
using Qomicex.Launcher.ViewModels.Dialogs;
using Qomicex.Launcher.ViewModels.Pages;
using Qomicex.Launcher.Views;
using System;
using System.Diagnostics;
using System.IO.Pipelines;
using System.Linq;

namespace Qomicex.Launcher
{
    public partial class App : Application
    {
        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }
        public IServiceProvider Services { get; private set; } = null!;
        public async override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                // Avoid duplicate validations from both Avalonia and the CommunityToolkit. 
                // More info: https://docs.avaloniaui.net/docs/guides/development-guides/data-validation#manage-validationplugins

                var services = new ServiceCollection();

                services.AddSingleton<IToastService, UrsaToastService>();

                // 注册资源获取服务
                services.AddSingleton<Services.ResourceService>();

                // 注册配置文件服务（使用 Protobuf 格式，支持加密）
                services.AddSingleton<IConfigurationService, ConfigurationService>();

                // 注册头像服务
                services.AddSingleton<IAvatarService, AvatarService>();

                // 注册账号管理服务（依赖 ConfigurationService）
                services.AddSingleton<AccountService>();

                // 注册文件选择服务（动态获取 TopLevel）
                services.AddSingleton<IFileSelectionService, FileSelectionService>();

                // 注册多实例运行状态管理器
                services.AddSingleton<RunningInstanceManager>();

                // 注册插件服务
                services.AddSingleton<PluginService>();

                //一定不要忘记AddSingleton啊啊啊啊啊啊，否则会导致每次请求都会创建一个新的实例，无法共享状态并且还特么内存泄露，窗口无法显示
                services.AddSingleton<MainWindowViewModel>();
                services.AddSingleton<HomeViewModel>(sp => new HomeViewModel(
                    sp.GetRequiredService<IToastService>(),
                    sp.GetRequiredService<IConfigurationService>(),
                    sp.GetRequiredService<RunningInstanceManager>(),
                    sp.GetRequiredService<AccountService>()));
                services.AddSingleton<InstancesViewModel>();
                services.AddSingleton<SettingsViewModel>();
                services.AddSingleton<LauncherSettingsViewModel>();
                services.AddSingleton<AboutSettingsViewModel>();
                services.AddSingleton<GameSettingsViewModel>();
                services.AddSingleton<AccountManagementViewModel>();
                services.AddSingleton<AppearanceSettingsViewModel>();
                services.AddSingleton<JavaManagerViewModel>();
                services.AddSingleton<PluginManagementViewModel>();
                services.AddSingleton<RunningInstancesDialogViewModel>();

                // Download page
                services.AddSingleton<ViewModels.Pages.DownloadViewModel>();

                // 资源中心 ViewModels
                services.AddSingleton<ViewModels.Pages.ResourceCenterViewModel>();
                services.AddSingleton<ViewModels.Pages.ModpackListViewModel>();
                services.AddSingleton<ViewModels.Pages.ModListViewModel>();
                services.AddSingleton<ViewModels.Pages.ResourcePackListViewModel>();
                services.AddSingleton<ViewModels.Pages.ShaderListViewModel>();
                services.AddSingleton<ViewModels.Pages.SearchResultViewModel>();
                services.AddSingleton<Qomicex.PluginSDK.Interfaces.IToastService>(
                        sp => (PluginSDK.Interfaces.IToastService)sp.GetRequiredService<Qomicex.Launcher.Interfaces.IToastService>());
                services.AddSingleton(sp => sp);

                Services = services.BuildServiceProvider();


                if (Services == null)
                {
                    throw new InvalidOperationException("Services 未初始化");
                }
                DisableAvaloniaDataAnnotationValidation();
                var mainWindow = new MainWindow
                {
                    DataContext = Services.GetRequiredService<MainWindowViewModel>()
                };

                var manager = MainWindow.GlobalToastManager;
                if (manager != null)
                {
                    var toastService = Services.GetRequiredService<IToastService>() as UrsaToastService;
                    toastService?.SetManager(manager);
                }
                else
                {
                    Debug.WriteLine("Failed to get GlobalToastManager from MainWindow.");
                }
                desktop.MainWindow = mainWindow;
                mainWindow.Show();

                // UI 渲染最后一帧的时候异步加载
                Dispatcher.UIThread.Post(async () =>
                {
                    //加载插件
                    var pluginService = Services.GetRequiredService<PluginService>();
                    var loadResult = await pluginService.LoadAllPluginsAsync(Services);
                    if (loadResult.IsFailure)
                    {
                        Debug.WriteLine($"插件加载失败: {loadResult.Error.Message}");
                    }

                }, DispatcherPriority.Background);

            }

            base.OnFrameworkInitializationCompleted();
        }

        private void DisableAvaloniaDataAnnotationValidation()
        {
            // Get an array of plugins to remove
            var dataValidationPluginsToRemove =
                BindingPlugins.DataValidators.OfType<DataAnnotationsValidationPlugin>().ToArray();

            // remove each entry found
            foreach (var plugin in dataValidationPluginsToRemove)
            {
                BindingPlugins.DataValidators.Remove(plugin);
            }
        }
    }
}