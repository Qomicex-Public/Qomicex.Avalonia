using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;

namespace Qomicex.Launcher.Helpers;

public static class SmoothScrollBehavior
{
    public static readonly AttachedProperty<bool> IsEnabledProperty =
        AvaloniaProperty.RegisterAttached<ScrollViewer, bool>("IsEnabled", typeof(SmoothScrollBehavior), false);

    public static bool GetIsEnabled(ScrollViewer sv) => sv.GetValue(IsEnabledProperty);
    public static void SetIsEnabled(ScrollViewer sv, bool value) => sv.SetValue(IsEnabledProperty, value);

    static SmoothScrollBehavior()
    {
        IsEnabledProperty.Changed.AddClassHandler<ScrollViewer>((sv, e) =>
        {
            if (e.NewValue is true)
                sv.PointerWheelChanged += OnPointerWheelChanged;
            else
                sv.PointerWheelChanged -= OnPointerWheelChanged;
        });
    }

    private static void OnPointerWheelChanged(object? sender, PointerWheelEventArgs e)
    {
        if (sender is not ScrollViewer sv) return;
        e.Handled = true;

        var delta = e.Delta.Y;
        var target = sv.Offset.Y - delta * 40;
        target = Math.Clamp(target, 0, Math.Max(0, sv.Extent.Height - sv.Viewport.Height));

        _ = AnimateScroll(sv, target);
    }

    private static async Task AnimateScroll(ScrollViewer sv, double targetY)
    {
        var startY = sv.Offset.Y;
        var duration = 200;
        var fps = 60;
        var totalFrames = (int)(duration / 1000.0 * fps);
        var frameDelay = duration / totalFrames;

        for (int i = 1; i <= totalFrames; i++)
        {
            var t = (double)i / totalFrames;
            var eased = t < 0.5 ? 2 * t * t : -1 + (4 - 2 * t) * t;
            var y = startY + (targetY - startY) * eased;
            await Dispatcher.UIThread.InvokeAsync(() => sv.SetCurrentValue(ScrollViewer.OffsetProperty, new(sv.Offset.X, y)));
            await Task.Delay(frameDelay);
        }
    }
}
