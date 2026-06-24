using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.Interactivity;

namespace Qomicex.Launcher.Helpers;

public static class SmoothScrollBehavior
{
    private sealed class ScrollAnimationState
    {
        public CancellationTokenSource? CancellationTokenSource { get; set; }
        public double TargetY { get; set; }
    }

    private static readonly Dictionary<ScrollViewer, ScrollAnimationState> AnimationStates = new();

    public static readonly AttachedProperty<bool> IsEnabledProperty =
        AvaloniaProperty.RegisterAttached<ScrollViewer, ScrollViewer, bool>(
            "IsEnabled",
            defaultValue: false);

    public static bool GetIsEnabled(ScrollViewer sv) => sv.GetValue(IsEnabledProperty);
    public static void SetIsEnabled(ScrollViewer sv, bool value) => sv.SetValue(IsEnabledProperty, value);

    static SmoothScrollBehavior()
    {
        IsEnabledProperty.Changed.AddClassHandler<ScrollViewer>((sv, e) =>
        {
            if (e.NewValue is true)
                sv.AddHandler(InputElement.PointerWheelChangedEvent, OnPointerWheelChanged, RoutingStrategies.Tunnel);
            else
                sv.RemoveHandler(InputElement.PointerWheelChangedEvent, OnPointerWheelChanged);
        });
    }

    private static void OnPointerWheelChanged(object? sender, PointerWheelEventArgs e)
    {
        if (sender is not ScrollViewer sv) return;
        e.Handled = true;

        var delta = e.Delta.Y;
        var currentTarget = AnimationStates.TryGetValue(sv, out var existingState)
            ? existingState.TargetY
            : sv.Offset.Y;

        var target = currentTarget - delta * 72;
        target = Math.Clamp(target, 0, Math.Max(0, sv.Extent.Height - sv.Viewport.Height));

        StartOrUpdateAnimation(sv, target);
    }

    private static void StartOrUpdateAnimation(ScrollViewer sv, double targetY)
    {
        if (!AnimationStates.TryGetValue(sv, out var state))
        {
            state = new ScrollAnimationState();
            AnimationStates[sv] = state;
        }

        state.TargetY = targetY;
        state.CancellationTokenSource?.Cancel();
        state.CancellationTokenSource?.Dispose();
        state.CancellationTokenSource = new CancellationTokenSource();

        _ = AnimateScrollAsync(sv, state, state.CancellationTokenSource.Token);
    }

    private static async Task AnimateScrollAsync(ScrollViewer sv, ScrollAnimationState state, CancellationToken cancellationToken)
    {
        var startY = sv.Offset.Y;
        var duration = 110;
        var fps = 60;
        var totalFrames = Math.Max(1, (int)(duration / 1000.0 * fps));
        var frameDelay = Math.Max(1, duration / totalFrames);
        var targetY = state.TargetY;

        for (int i = 1; i <= totalFrames; i++)
        {
            if (cancellationToken.IsCancellationRequested)
                return;

            var t = (double)i / totalFrames;
            var eased = 1 - Math.Pow(1 - t, 3);
            var y = startY + (targetY - startY) * eased;

            await Dispatcher.UIThread.InvokeAsync(() => sv.SetCurrentValue(ScrollViewer.OffsetProperty, new(sv.Offset.X, y)));

            try
            {
                await Task.Delay(frameDelay, cancellationToken);
            }
            catch (TaskCanceledException)
            {
                return;
            }
        }

        if (!cancellationToken.IsCancellationRequested)
            await Dispatcher.UIThread.InvokeAsync(() => sv.SetCurrentValue(ScrollViewer.OffsetProperty, new(sv.Offset.X, targetY)));
    }
}
