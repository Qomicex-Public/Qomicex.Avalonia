using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Qomicex.Launcher.ViewModels;

namespace Qomicex.Launcher.Views
{
    public partial class MainWindow : Window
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

        private void NavListBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (sender is ListBox listBox && listBox.SelectedItem is ListBoxItem selectedItem)
            {
                // 获取ListBoxItem的Tag
                if (selectedItem.Tag is string viewName && !string.IsNullOrEmpty(viewName))
                {
                    // 获取ViewModel
                    if (DataContext is MainWindowViewModel viewModel)
                    {
                        viewModel.SwitchViewCommand.Execute(viewName);
                    }
                }
            }
        }
    }
}