using Avalonia.Controls;
using Qomicex.Launcher.Helpers;
using Ursa.Controls;

namespace Qomicex.Launcher.Views
{
    public partial class MainWindow : Window
    {
        public static WindowToastManager? GlobalToastManager { get; private set; }
        public MainWindow()
        {
            TransparencyLevelHint = GlassHelper.GetTransparencyLevels();
            ExtendClientAreaToDecorationsHint = true;
            ExtendClientAreaTitleBarHeightHint = 36;
            InitializeComponent();
            GlobalToastManager = new WindowToastManager(this) { MaxItems = 3 };
        }
    }
}
