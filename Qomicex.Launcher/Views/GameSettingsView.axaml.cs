using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Qomicex.Launcher.ViewModels;

namespace Qomicex.Launcher.Views;

public partial class GameSettingsView : UserControl
{
    public GameSettingsView()
    {
        InitializeComponent();

        // 页面加载时刷新 Java 列表
        this.Loaded += async (s, e) =>
        {
            if (DataContext is GameSettingsViewModel viewModel)
            {
                await viewModel.RefreshJavaListAsync();
            }
        };
    }
}