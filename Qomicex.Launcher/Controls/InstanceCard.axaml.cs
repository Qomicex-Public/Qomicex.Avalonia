using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Qomicex.Launcher.Models;
using System.ComponentModel;
using System.Collections.Generic;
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

    public static readonly StyledProperty<List<InstanceTag>> TagsProperty =
        AvaloniaProperty.Register<InstanceCard, List<InstanceTag>>(nameof(Tags));
    public List<InstanceTag> Tags
    {
        get => GetValue(TagsProperty);
        set => SetValue(TagsProperty, value);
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

    public static readonly StyledProperty<ICommand> PinToHomeCommandProperty =
        AvaloniaProperty.Register<InstanceCard, ICommand>(nameof(PinToHomeCommand));
    public ICommand PinToHomeCommand
    {
        get => GetValue(PinToHomeCommandProperty);
        set => SetValue(PinToHomeCommandProperty, value);
    }

    public static readonly StyledProperty<object?> PinToHomeCommandParameterProperty =
        AvaloniaProperty.Register<InstanceCard, object?>(nameof(PinToHomeCommandParameter));
    public object? PinToHomeCommandParameter
    {
        get => GetValue(PinToHomeCommandParameterProperty);
        set => SetValue(PinToHomeCommandParameterProperty, value);
    }

    public static readonly StyledProperty<bool> IsPinnedProperty =
        AvaloniaProperty.Register<InstanceCard, bool>(nameof(IsPinned));
    public bool IsPinned
    {
        get => GetValue(IsPinnedProperty);
        set => SetValue(IsPinnedProperty, value);
    }

    // 运行状态相关属性
    public static readonly StyledProperty<Models.InstanceRunningState> RunningStateProperty =
        AvaloniaProperty.Register<InstanceCard, Models.InstanceRunningState>(nameof(RunningState));
    public Models.InstanceRunningState RunningState
    {
        get => GetValue(RunningStateProperty);
        set => SetValue(RunningStateProperty, value);
    }

    public static readonly StyledProperty<string> RunningStateDescriptionProperty =
        AvaloniaProperty.Register<InstanceCard, string>(nameof(RunningStateDescription));
    public string RunningStateDescription
    {
        get => GetValue(RunningStateDescriptionProperty);
        set => SetValue(RunningStateDescriptionProperty, value);
    }

    public static readonly StyledProperty<string> RunningDurationTextProperty =
        AvaloniaProperty.Register<InstanceCard, string>(nameof(RunningDurationText));
    public string RunningDurationText
    {
        get => GetValue(RunningDurationTextProperty);
        set => SetValue(RunningDurationTextProperty, value);
    }

    public static readonly StyledProperty<ICommand> StopCommandProperty =
        AvaloniaProperty.Register<InstanceCard, ICommand>(nameof(StopCommand));
    public ICommand StopCommand
    {
        get => GetValue(StopCommandProperty);
        set => SetValue(StopCommandProperty, value);
    }

    public static readonly StyledProperty<object?> StopCommandParameterProperty =
        AvaloniaProperty.Register<InstanceCard, object?>(nameof(StopCommandParameter));
    public object? StopCommandParameter
    {
        get => GetValue(StopCommandParameterProperty);
        set => SetValue(StopCommandParameterProperty, value);
    }

    /// <summary>
    /// 根据运行状态返回对应的图标
    /// </summary>
    public FluentIcons.Common.Icon RunningStateIcon
    {
        get
        {
            return RunningState switch
            {
                Models.InstanceRunningState.Starting => FluentIcons.Common.Icon.Rocket,
                Models.InstanceRunningState.Running => FluentIcons.Common.Icon.Play,
                Models.InstanceRunningState.Stopping => FluentIcons.Common.Icon.Stop,
                Models.InstanceRunningState.Stopped => FluentIcons.Common.Icon.Stop,
                Models.InstanceRunningState.Crashed => FluentIcons.Common.Icon.ErrorCircle,
                _ => FluentIcons.Common.Icon.Question
            };
        }
    }

    public static readonly StyledProperty<BoxShadows> RevealShadowProperty =
        AvaloniaProperty.Register<InstanceCard, BoxShadows>(nameof(RevealShadow));

    public BoxShadows RevealShadow
    {
        get => GetValue(RevealShadowProperty);
        set => SetValue(RevealShadowProperty, value);
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (MainContainer == null) return;
        var pos = e.GetPosition(MainContainer);
        var centerX = MainContainer.Bounds.Width / 2;
        var centerY = MainContainer.Bounds.Height / 2;
        var offsetX = (pos.X - centerX) * 0.05;
        var offsetY = (pos.Y - centerY) * 0.05;
        RevealShadow = new BoxShadows(new BoxShadow
        {
            OffsetX = offsetX,
            OffsetY = offsetY,
            Blur = 12,
            Spread = -4,
            Color = Color.FromArgb(0x33, 0, 0, 0)
        });
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        RevealShadow = default;
    }

    public InstanceCard()
    {
        InitializeComponent();
    }
}
