using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Qomicex.Launcher.Views.Dialogs;

public partial class RunningInstancesDialog : UserControl
{
    public RunningInstancesDialog()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}
