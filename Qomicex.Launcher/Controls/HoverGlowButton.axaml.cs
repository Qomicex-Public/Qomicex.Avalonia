using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Styling;
using System;
using System.Threading.Tasks;

namespace Qomicex.Launcher;

public partial class HoverGlowButton : Button
{
    public static readonly new StyledProperty<CornerRadius> CornerRadiusProperty =
        Border.CornerRadiusProperty.AddOwner<HoverGlowButton>();

    public new CornerRadius CornerRadius
    {
        get => GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    private Canvas? _glowCanvas;
    private Canvas? _rippleCanvas;
    private Rectangle? _glowRect;

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        _glowCanvas = e.NameScope.Find<Canvas>("PART_GlowCanvas");
        _rippleCanvas = e.NameScope.Find<Canvas>("PART_RippleCanvas");
        _glowRect = e.NameScope.Find<Rectangle>("PART_GlowRect");

        // Êó±êÊÂ¼þ
        PointerMoved += OnPointerMoved;
        PointerPressed += OnPointerPressed;
    }

    private void OnPointerMoved(object? sender, PointerEventArgs e)
    {
        if (_glowRect is null || _glowCanvas is null) return;

        var point = e.GetPosition(this);
        Canvas.SetLeft(_glowRect, point.X - 75); // 150/2 = 75
        Canvas.SetTop(_glowRect, point.Y - 75);
    }

    private void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed && _rippleCanvas is not null)
        {
            var point = e.GetPosition(this);

            var ellipse = new Ellipse
            {
                Width = 100,
                Height = 100,
                Fill = new SolidColorBrush(Color.FromArgb(60, 0, 0, 0)),
                [Canvas.LeftProperty] = point.X - 50,
                [Canvas.TopProperty] = point.Y - 50,
            };

            var scale = new ScaleTransform(0, 0);
            ellipse.RenderTransform = scale;

            _rippleCanvas.Children.Add(ellipse);

            var maxScale = Math.Max(Bounds.Width, Bounds.Height) * 2 / 100;

            var scaleAnim = new Animation
            {
                Duration = TimeSpan.FromSeconds(0.5),
                Easing = new CircularEaseOut(),
                Children =
                {
                    new KeyFrame { Setters = { new Setter(ScaleTransform.ScaleXProperty, 0.0) }, Cue = new Cue(0) },
                    new KeyFrame { Setters = { new Setter(ScaleTransform.ScaleXProperty, maxScale) }, Cue = new Cue(1) },
                    new KeyFrame { Setters = { new Setter(ScaleTransform.ScaleYProperty, 0.0) }, Cue = new Cue(0) },
                    new KeyFrame { Setters = { new Setter(ScaleTransform.ScaleYProperty, maxScale) }, Cue = new Cue(1) },
                }
            };

            var opacityAnim = new Animation
            {
                Duration = TimeSpan.FromSeconds(0.5),
                Children =
                {
                    new KeyFrame { Setters = { new Setter(Visual.OpacityProperty, 0.6) }, Cue = new Cue(0) },
                    new KeyFrame { Setters = { new Setter(Visual.OpacityProperty, 0.0) }, Cue = new Cue(1) },
                }
            };

            scaleAnim.RunAsync(ellipse);
            opacityAnim.RunAsync(ellipse).ContinueWith(_ => _rippleCanvas.Children.Remove(ellipse), TaskScheduler.FromCurrentSynchronizationContext());
        }
    }
}