using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using FluentIcons.Common;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace Qomicex.Launcher.Controls
{
    /// <summary>
    /// 异步图片控件：有 URL 时加载远程图片，失败/为空时显示 FluentIcon 占位
    /// 用法: <c:AsyncImage Url="{Binding IconUrl}" FallbackIcon="Box" Width="48" Height="48" />
    /// </summary>
    public class AsyncImage : UserControl
    {
        public static readonly StyledProperty<string?> UrlProperty =
            AvaloniaProperty.Register<AsyncImage, string?>(nameof(Url));

        public static readonly StyledProperty<Symbol> FallbackIconProperty =
            AvaloniaProperty.Register<AsyncImage, Symbol>(nameof(FallbackIcon), Symbol.Box);

        public static readonly StyledProperty<Avalonia.Media.Stretch> StretchProperty =
            AvaloniaProperty.Register<AsyncImage, Avalonia.Media.Stretch>(nameof(Stretch), Avalonia.Media.Stretch.Uniform);

        public string? Url
        {
            get => GetValue(UrlProperty);
            set => SetValue(UrlProperty, value);
        }

        public Symbol FallbackIcon
        {
            get => GetValue(FallbackIconProperty);
            set => SetValue(FallbackIconProperty, value);
        }

        public Avalonia.Media.Stretch Stretch
        {
            get => GetValue(StretchProperty);
            set => SetValue(StretchProperty, value);
        }

        private readonly Image _image;
        private readonly FluentIcons.Avalonia.SymbolIcon _fallbackIcon;
        private static readonly HttpClient _http = new();

        public AsyncImage()
        {
            _image = new Image { Stretch = Avalonia.Media.Stretch.UniformToFill };
            _fallbackIcon = new FluentIcons.Avalonia.SymbolIcon
            {
                Symbol = FallbackIcon,
                FontSize = 24,
                Foreground = Avalonia.Media.Brush.Parse("#888")
            };

            var grid = new Grid();
            grid.Children.Add(_image);
            grid.Children.Add(_fallbackIcon);
            Content = grid;
        }

        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);

            if (change.Property == UrlProperty)
            {
                _ = LoadImageAsync(change.GetNewValue<string?>());
            }
            else if (change.Property == FallbackIconProperty)
            {
                _fallbackIcon.Symbol = FallbackIcon;
            }
            else if (change.Property == StretchProperty)
            {
                _image.Stretch = Stretch;
            }
        }

        private async Task LoadImageAsync(string? url)
        {
            if (string.IsNullOrEmpty(url))
            {
                ShowFallback();
                return;
            }

            try
            {
                var bytes = await _http.GetByteArrayAsync(url);
                using var stream = new System.IO.MemoryStream(bytes);
                var bitmap = new Bitmap(stream);

                await Dispatcher.UIThread.InvokeAsync(() =>
                {
                    _image.Source = bitmap;
                    _image.IsVisible = true;
                    _fallbackIcon.IsVisible = false;
                });
            }
            catch
            {
                await Dispatcher.UIThread.InvokeAsync(ShowFallback);
            }
        }

        private void ShowFallback()
        {
            _image.IsVisible = false;
            _fallbackIcon.IsVisible = true;
            _fallbackIcon.Symbol = FallbackIcon;
        }
    }
}
