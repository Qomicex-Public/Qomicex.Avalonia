using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Markup.Xaml;
using Qomicex.Launcher.ViewModels;
using Qomicex.PluginSDK.Interfaces;

namespace Qomicex.Launcher.Views;

public partial class PluginManagementView : UserControl
{
    public PluginManagementView()
    {
        InitializeComponent();
    }

    private void OnPluginToggle(object? sender, RoutedEventArgs e)
    {
        if (sender is ToggleSwitch toggle && toggle.DataContext is IPlugin plugin)
        {
            // 向上查找 ViewModel
            var viewModel = FindViewModel(toggle);
            viewModel?.TogglePluginCommand.Execute(plugin);
        }
    }

    private static PluginManagementViewModel? FindViewModel(ILogical element)
    {
        var current = element.LogicalParent;
        while (current != null)
        {
            if (current is UserControl { DataContext: PluginManagementViewModel vm })
                return vm;
            current = current.LogicalParent;
        }
        return null;
    }
}
