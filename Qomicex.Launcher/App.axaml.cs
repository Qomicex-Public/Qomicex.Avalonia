using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using Qomicex.Launcher.Services;
using Qomicex.Launcher.Themes;
using Qomicex.Launcher.ViewModels;
using Qomicex.Launcher.Views;
using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;


namespace Qomicex.Launcher
{
    public partial class App : Application
    {
        public IServiceProvider? Services { get; private set; }
        public override void Initialize()
        {
            //Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo("en-us"); // 加载语言
            Debug.WriteLine($"CurrentUICulture: {Thread.CurrentThread.CurrentUICulture.Name}");
            AvaloniaXamlLoader.Load(this);
            // 加载默认语言
            // TODO: 从配置文件或用户设置中读取
            //Localizer.Instance.LoadLanguage("zh-CN");
        }

        public override void OnFrameworkInitializationCompleted()
        {
            var services = new ServiceCollection();

            // 注册Dialog服务
            services.AddSingleton<IDialogService, DialogService>();

            // 注册所有需要的 ViewModel
            services.AddTransient<MainWindowViewModel>();
            services.AddTransient<LibraryPageViewModel>();
            services.AddTransient<SettingsPageViewModel>();
            services.AddTransient<HomePageViewModel>();

            Services = services.BuildServiceProvider();

            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                // Avoid duplicate validations from both Avalonia and the CommunityToolkit. 
                // More info: https://docs.avaloniaui.net/docs/guides/development-guides/data-validation#manage-validationplugins
                DisableAvaloniaDataAnnotationValidation();
                desktop.MainWindow = new MainWindow
                {
                    DataContext = Services.GetRequiredService<MainWindowViewModel>(),
                };
            }
            // 初始化主题管理器
            ThemeManager.Initialize();

            // TODO: 应用保存的主题设置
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