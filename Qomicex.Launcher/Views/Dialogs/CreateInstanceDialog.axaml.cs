using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Qomicex.Launcher.Views.Dialogs
{
    public partial class CreateInstanceDialog : UserControl
    {
        public CreateInstanceDialog()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}
