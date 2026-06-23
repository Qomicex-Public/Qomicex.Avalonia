using Avalonia.Controls;
using Ursa.Controls;

namespace Qomicex.Launcher.Views
{
    public partial class MainWindow : UrsaWindow
    {
        public static WindowToastManager? GlobalToastManager { get; private set; }
        public MainWindow()
        {
            InitializeComponent();
            GlobalToastManager = new WindowToastManager(this) { MaxItems = 3 };
        }
    }
}