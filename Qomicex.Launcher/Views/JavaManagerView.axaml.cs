using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Qomicex.Launcher.Services;
using Qomicex.Launcher.ViewModels;

namespace Qomicex.Launcher.Views;

public partial class JavaManagerView : UserControl
{
    public JavaManagerView()
    {
        InitializeComponent();
        
        // 为 ViewModel 注入文件选择服务
        this.Loaded += (s, e) =>
        {
            var topLevel = TopLevel.GetTopLevel(this);
            if (topLevel != null && this.DataContext == null)
            {
                var fileSelectionService = new FileSelectionService(topLevel);
                this.DataContext = new JavaManagerViewModel(fileSelectionService);
            }
        };
    }
}