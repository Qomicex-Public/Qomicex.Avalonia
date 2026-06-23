using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Qomicex.Launcher.Views.Dialogs
{
    public partial class InstanceSettingsDialog : UserControl
    {
        public InstanceSettingsDialog()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}
