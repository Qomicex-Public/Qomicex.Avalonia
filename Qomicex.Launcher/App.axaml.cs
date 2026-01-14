using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using Qomicex.Launcher.Themes;
using Qomicex.Launcher.ViewModels;
using Qomicex.Launcher.Views;
using System.Diagnostics;
using System.Linq;
using System.Threading;


namespace Qomicex.Launcher
{
    public partial class App : Application
    {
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
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                // Avoid duplicate validations from both Avalonia and the CommunityToolkit. 
                // More info: https://docs.avaloniaui.net/docs/guides/development-guides/data-validation#manage-validationplugins
                DisableAvaloniaDataAnnotationValidation();
                desktop.MainWindow = new MainWindow
                {
                    DataContext = new MainWindowViewModel(),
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