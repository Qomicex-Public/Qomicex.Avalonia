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
            if (topLevel == null) return;

            var fileSelectionService = new FileSelectionService(topLevel);

            switch (this.DataContext)
            {
                case null:
                    // 没有 ViewModel，创建新的
                    this.DataContext = new JavaManagerViewModel(fileSelectionService);
                    break;

                case JavaManagerViewModel viewModel when !viewModel.HasFileSelectionService:
                    // 现有的 ViewModel 没有服务，重新创建并保留数据
                    var newViewModel = new JavaManagerViewModel(fileSelectionService);
                    newViewModel.CopyFrom(viewModel);
                    this.DataContext = newViewModel;
                    break;
            }
        };
    }
}