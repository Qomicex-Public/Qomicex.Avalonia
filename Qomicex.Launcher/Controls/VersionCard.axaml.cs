using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media.Imaging;
using Avalonia.Markup.Xaml;
using System;

namespace Qomicex.Launcher.Controls
{
    public partial class VersionCard : UserControl
    {
        public event EventHandler<string>? CardClicked;

        public static readonly StyledProperty<string> VersionProperty =
            AvaloniaProperty.Register<VersionCard, string>(nameof(Version), string.Empty);

        public static readonly StyledProperty<string> TypeProperty =
            AvaloniaProperty.Register<VersionCard, string>(nameof(Type), "正式版");

        public static readonly StyledProperty<string> DateProperty =
            AvaloniaProperty.Register<VersionCard, string>(nameof(Date), string.Empty);

        public static readonly StyledProperty<bool> AprilFoolsProperty =
            AvaloniaProperty.Register<VersionCard, bool>(nameof(AprilFools), false);

        public static readonly StyledProperty<bool> IsSelectedProperty =
            AvaloniaProperty.Register<VersionCard, bool>(nameof(IsSelected), false);

        public static readonly StyledProperty<string?> IconPathProperty =
            AvaloniaProperty.Register<VersionCard, string?>(nameof(IconPath));

        public string? IconPath
        {
            get => GetValue(IconPathProperty);
            set => SetValue(IconPathProperty, value);
        }

        public string Version
        {
            get => GetValue(VersionProperty);
            set => SetValue(VersionProperty, value);
        }

        public string Type
        {
            get => GetValue(TypeProperty);
            set => SetValue(TypeProperty, value);
        }

        public string Date
        {
            get => GetValue(DateProperty);
            set => SetValue(DateProperty, value);
        }

        public bool AprilFools
        {
            get => GetValue(AprilFoolsProperty);
            set => SetValue(AprilFoolsProperty, value);
        }

        public bool IsSelected
        {
            get => GetValue(IsSelectedProperty);
            set => SetValue(IsSelectedProperty, value);
        }

        public VersionCard()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }


        private void OnCardPointerPressed(object? sender, PointerPressedEventArgs e)
        {
            CardClicked?.Invoke(this, Version);
        }
    }
}
