using Avalonia.Animation;
using Avalonia.Controls;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Qomicex.Launcher.Animations
{
    public enum SlideDirection
    {
        LeftToRight,
        RightToLeft
    }

    public class SlidePageTransition : IPageTransition
    {
        public TimeSpan Duration { get; set; } = TimeSpan.FromMilliseconds(200);
        public SlideDirection Direction { get; set; } = SlideDirection.RightToLeft;

        public SlidePageTransition() { }

        public SlidePageTransition(SlideDirection direction)
        {
            Direction = direction;
        }

        public Task Start(Avalonia.Visual? from, Avalonia.Visual? to, bool forward, CancellationToken cancellationToken)
        {
            if (from == null && to == null)
                return Task.CompletedTask;

            var isForward = forward || Direction == SlideDirection.RightToLeft;
            var slide = new PageSlide(Duration, isForward ? PageSlide.SlideAxis.Horizontal : PageSlide.SlideAxis.Horizontal);
            
            return slide.Start(from, to, isForward, cancellationToken);
        }
    }
}
