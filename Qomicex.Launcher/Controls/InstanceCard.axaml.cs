using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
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
    public static readonly StyledProperty<string> Tag1Property =
    AvaloniaProperty.Register<InstanceCard, string>(nameof(Tag1));
    public string Tag1
    {
        get => GetValue(Tag1Property);
        set => SetValue(Tag1Property, value);
    }
    public static readonly StyledProperty<string> Tag2Property =
    AvaloniaProperty.Register<InstanceCard, string>(nameof(Tag2));
    public string Tag2
    {
        get => GetValue(Tag2Property);
        set => SetValue(Tag2Property, value);
    }
    public static readonly StyledProperty<string> Tag3Property =
    AvaloniaProperty.Register<InstanceCard, string>(nameof(Tag3));
    public string Tag3
    {
        get => GetValue(Tag3Property);
        set => SetValue(Tag3Property, value);
    }
    public static readonly StyledProperty<IImage> IconProperty =
    AvaloniaProperty.Register<InstanceCard, IImage>(nameof(Icon));
    public IImage Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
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