using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Markup.Xaml;

namespace Qomicex.Launcher.Views.Dialogs
{
    public partial class CreateInstanceStep1 : UserControl
    {
        public CreateInstanceStep1()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }

        private void OnTypeCardPressed(object? sender, Avalonia.Input.PointerPressedEventArgs e)
        {
            // Step1: 选择实例类型（功能待实现）
        }
    }
}
