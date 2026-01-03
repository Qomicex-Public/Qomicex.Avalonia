using Avalonia.Controls;
using Avalonia.Interactivity;
using Qomicex.Launcher.ViewModels;
using SukiUI.Controls;

namespace Qomicex.Launcher.Views
{
    public partial class MainWindow : SukiWindow
    {
        public MainWindow()
        {
            InitializeComponent();
        }



        private void OnMinimizeClick(object? sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void OnCloseClick(object? sender, RoutedEventArgs e)
        {
            Close();
        }

        private void TitleBar_PointerPressed(object? sender, Avalonia.Input.PointerPressedEventArgs e)
        {
            if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            {
                // 开始拖动窗口
                BeginMoveDrag(e);
            }
        }

        private void TitleBar_DoubleTapped(object? sender, Avalonia.Input.TappedEventArgs e)
        {
            WindowState = WindowState == WindowState.Maximized
                ? WindowState.Normal
                : WindowState.Maximized;
        }

    }
}