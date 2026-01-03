using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Styling;
using SukiUI;

namespace Qomicex.Launcher.Views.Pages;

public partial class SettingsPage : UserControl
{
    public SettingsPage()
    {
        InitializeComponent();
    }

    private void ToggleSwitch_IsCheckedChanged(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (ToggleTheme.IsChecked == true) 
        {
            SukiTheme.GetInstance().ChangeBaseTheme(ThemeVariant.Dark);
        }
        else
        {
            SukiTheme.GetInstance().ChangeBaseTheme(ThemeVariant.Light);
        }
    }

}