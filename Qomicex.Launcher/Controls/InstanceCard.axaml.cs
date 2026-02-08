using Avalonia;
using Avalonia.Controls;
using System.Windows.Input;

namespace Qomicex.Launcher.Controls;

public partial class InstanceCard : UserControl
{
    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<InstanceCard, string>(nameof(Title));
    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }
    public static readonly StyledProperty<double> PlayTimeSecondsProperty =
        AvaloniaProperty.Register<InstanceCard, double>(nameof(PlayTimeSeconds));
    public double PlayTimeSeconds
    {
        get => GetValue(PlayTimeSecondsProperty);
        set => SetValue(PlayTimeSecondsProperty, value);
    }
    public static readonly StyledProperty<ICommand> LaunchCommandProperty =
        AvaloniaProperty.Register<InstanceCard, ICommand>(nameof(LaunchCommand));
    public ICommand LaunchCommand
    {
        get => GetValue(LaunchCommandProperty);
        set => SetValue(LaunchCommandProperty, value);
    }
    public static readonly StyledProperty<ICommand> SettingsCommandProperty =
        AvaloniaProperty.Register<InstanceCard, ICommand>(nameof(SettingsCommand));

    public ICommand SettingsCommand
    {
        get => GetValue(SettingsCommandProperty);
        set => SetValue(SettingsCommandProperty, value);
    }
    public static readonly StyledProperty<ICommand> OpenFolderCommandProperty =
        AvaloniaProperty.Register<InstanceCard, ICommand>(nameof(OpenFolderCommand));
    public ICommand OpenFolderCommand
    {
        get => GetValue(OpenFolderCommandProperty);
        set => SetValue(OpenFolderCommandProperty, value);
    }
    public static readonly StyledProperty<ICommand> CopyInstanceCommandProperty =
        AvaloniaProperty.Register<InstanceCard, ICommand>(nameof(CopyInstanceCommand));
    public ICommand CopyInstanceCommand
    {
        get => GetValue(CopyInstanceCommandProperty);
        set => SetValue(CopyInstanceCommandProperty, value);
    }
    public static readonly StyledProperty<ICommand> DeleteInstanceCommandProperty =
        AvaloniaProperty.Register<InstanceCard, ICommand>(nameof(DeleteInstanceCommand));
    public ICommand DeleteInstanceCommand
    {
        get => GetValue(DeleteInstanceCommandProperty);
        set => SetValue(DeleteInstanceCommandProperty, value);
    }

    public InstanceCard()
    {
        InitializeComponent();
    }
}