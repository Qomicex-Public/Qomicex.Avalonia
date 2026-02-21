using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Qomicex.Launcher.Views.Dialogs
{
    public partial class CrashAnalysisDialog : UserControl
    {
        public CrashAnalysisDialog()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}
