using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Qomicex.Launcher.ViewModels.Dialogs;

namespace Qomicex.Launcher.Views.Dialogs
{
    public partial class CreateInstanceStep2 : UserControl
    {
        public CreateInstanceStep2()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }

        private void OnFilterChanged(object? sender, RoutedEventArgs e)
        {
            if (sender is RadioButton radioButton && radioButton.Content is string filter)
            {
                if (DataContext is CreateInstanceDialogViewModel vm)
                {
                    vm.SelectedFilter = filter;
                }
            }
        }
    }
}
