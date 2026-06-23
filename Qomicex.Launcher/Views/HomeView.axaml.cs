using Avalonia.Controls;
using Qomicex.Launcher.Helpers;
using System.Diagnostics;

namespace Qomicex.Launcher.Views;

public partial class HomeView : UserControl
{
    public HomeView()
    {
        InitializeComponent();

        Debug.WriteLine($"Machine Code:{CryptHelper.GetMachineCode()}");
    }

}
