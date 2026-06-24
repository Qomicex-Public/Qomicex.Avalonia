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

        // FileSelectionService 现在使用无参数构造函数，从 DI 容器获取
        // 如果需要手动创建，使用无参数构造函数
        this.Loaded += (s, e) =>
        {
            switch (this.DataContext)
            {
                case null:
                    // 没有 ViewModel，从 DI 容器获取
                    var app = Application.Current as App;
                    var fileService = app?.Services.GetService(typeof(IFileSelectionService)) as IFileSelectionService;
                    this.DataContext = new JavaManagerViewModel(fileService ?? new FileSelectionService());
                    break;

                case JavaManagerViewModel viewModel when !viewModel.HasFileSelectionService:
                    // 现有的 ViewModel 没有服务，重新创建并保留数据
                    var app2 = Application.Current as App;
                    var fileService2 = app2?.Services.GetService(typeof(IFileSelectionService)) as IFileSelectionService;
                    var newViewModel = new JavaManagerViewModel(fileService2 ?? new FileSelectionService());
                    newViewModel.CopyFrom(viewModel);
                    this.DataContext = newViewModel;
                    break;
            }
        };
    }
}