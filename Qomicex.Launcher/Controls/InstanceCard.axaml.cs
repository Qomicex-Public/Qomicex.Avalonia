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

    public static readonly StyledProperty<string> IconPathProperty =
        AvaloniaProperty.Register<InstanceCard, string>(nameof(IconPath));
    public string IconPath
    {
        get => GetValue(IconPathProperty);
        set => SetValue(IconPathProperty, value);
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

    public static readonly StyledProperty<object?> LaunchCommandParameterProperty =
        AvaloniaProperty.Register<InstanceCard, object?>(nameof(LaunchCommandParameter));
    public object? LaunchCommandParameter
    {
        get => GetValue(LaunchCommandParameterProperty);
        set => SetValue(LaunchCommandParameterProperty, value);
    }
    public static readonly StyledProperty<ICommand> SettingsCommandProperty =
        AvaloniaProperty.Register<InstanceCard, ICommand>(nameof(SettingsCommand));

    public ICommand SettingsCommand
    {
        get => GetValue(SettingsCommandProperty);
        set => SetValue(SettingsCommandProperty, value);
    }

    public static readonly StyledProperty<object?> SettingsCommandParameterProperty =
        AvaloniaProperty.Register<InstanceCard, object?>(nameof(SettingsCommandParameter));
    public object? SettingsCommandParameter
    {
        get => GetValue(SettingsCommandParameterProperty);
        set => SetValue(SettingsCommandParameterProperty, value);
    }
    public static readonly StyledProperty<ICommand> OpenFolderCommandProperty =
        AvaloniaProperty.Register<InstanceCard, ICommand>(nameof(OpenFolderCommand));
    public ICommand OpenFolderCommand
    {
        get => GetValue(OpenFolderCommandProperty);
        set => SetValue(OpenFolderCommandProperty, value);
    }

    public static readonly StyledProperty<object?> OpenFolderCommandParameterProperty =
        AvaloniaProperty.Register<InstanceCard, object?>(nameof(OpenFolderCommandParameter));
    public object? OpenFolderCommandParameter
    {
        get => GetValue(OpenFolderCommandParameterProperty);
        set => SetValue(OpenFolderCommandParameterProperty, value);
    }
    public static readonly StyledProperty<ICommand> CopyInstanceCommandProperty =
        AvaloniaProperty.Register<InstanceCard, ICommand>(nameof(CopyInstanceCommand));
    public ICommand CopyInstanceCommand
    {
        get => GetValue(CopyInstanceCommandProperty);
        set => SetValue(CopyInstanceCommandProperty, value);
    }

    public static readonly StyledProperty<object?> CopyInstanceCommandParameterProperty =
        AvaloniaProperty.Register<InstanceCard, object?>(nameof(CopyInstanceCommandParameter));
    public object? CopyInstanceCommandParameter
    {
        get => GetValue(CopyInstanceCommandParameterProperty);
        set => SetValue(CopyInstanceCommandParameterProperty, value);
    }
    public static readonly StyledProperty<ICommand> DeleteInstanceCommandProperty =
        AvaloniaProperty.Register<InstanceCard, ICommand>(nameof(DeleteInstanceCommand));
    public ICommand DeleteInstanceCommand
    {
        get => GetValue(DeleteInstanceCommandProperty);
        set => SetValue(DeleteInstanceCommandProperty, value);
    }

    public static readonly StyledProperty<object?> DeleteInstanceCommandParameterProperty =
        AvaloniaProperty.Register<InstanceCard, object?>(nameof(DeleteInstanceCommandParameter));
    public object? DeleteInstanceCommandParameter
    {
        get => GetValue(DeleteInstanceCommandParameterProperty);
        set => SetValue(DeleteInstanceCommandParameterProperty, value);
    }

    public InstanceCard()
    {
        InitializeComponent();
    }
}