using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media;
using Qomicex.Launcher.ViewModels.Dialogs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Qomicex.Launcher.Services
{
    public class DialogService : IDialogService
    {
        public async Task<TResult?> ShowDialogAsync<TViewModel, TResult>(
            Func<TViewModel> viewModelFactory)
            where TViewModel : DialogViewModelBase<TResult>
        {
            var viewModel = viewModelFactory();

            // 自动推导 UserControl 类型（命名规则：ViewModel → Dialog）保持命名一致：XxxViewModel → XxxDialog
            var viewModelType = typeof(TViewModel);
            var userControlName = viewModelType.Name.Replace("ViewModel", "");
            var userControlFullName = viewModelType.Namespace?.Replace("ViewModels.Dialogs", "Views.Dialogs") //Qomicex.Launcher.Views.Dialogs.AddVersionDialog
                + "." + userControlName;

            var userControlType = Type.GetType(userControlFullName)
                ?? throw new InvalidOperationException($"找不到对应的对话框控件: {userControlFullName}");

            var content = Activator.CreateInstance(userControlType) as Control
                ?? throw new InvalidOperationException("无法创建对话框控件");

            content.DataContext = viewModel;

            // 创建窗口
            var dialogWindow = new SukiUI.Controls.SukiWindow
            {
                Title = (viewModel as dynamic)?.Title ?? "",  // ViewModel 可以动态设置
                SizeToContent = SizeToContent.WidthAndHeight,
                CanResize = false,
                CanFullScreen = false,
                CanMaximize = false,
                CanMinimize = false,
                SystemDecorations = SystemDecorations.None,
                BackgroundStyle = SukiUI.Enums.SukiBackgroundStyle.Flat,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                TransparencyLevelHint = new[] { WindowTransparencyLevel.AcrylicBlur },
                Background = Brushes.Transparent,
                ExtendClientAreaToDecorationsHint = true,
                Content = content
            };

            dialogWindow.TemplateApplied += (sender, e) =>
            {
                if (e.NameScope.Find<Button>("PART_CloseButton") is { } closeBtn)
                {
                    closeBtn.IsVisible = false;
                }
            };

            // 通用获取 Owner 窗口
            Window? ownerWindow = null;
            if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                ownerWindow = desktop.MainWindow;
            }

            // 显示对话框
            if (ownerWindow != null)
            {
                _ = dialogWindow.ShowDialog(ownerWindow);
            }
            else
            {
                dialogWindow.Show();  // 没有主窗口时非模态
            }

            var result = await viewModel.Task.ConfigureAwait(false);

            // 确保在 UI 线程关闭窗口
            if (Avalonia.Threading.Dispatcher.UIThread.CheckAccess())
            {
                dialogWindow.Close();
            }
            else
            {
                await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() => dialogWindow.Close());
            }

            return result;
        }

        // TODO: 其他快捷方法实现
        public Task<bool> ShowConfirmAsync(string title, string message)
        {
            throw new NotImplementedException("待实现");
        }

        public Task<string?> ShowInputAsync(string title, string message, string defaultValue = "")
        {
            throw new NotImplementedException("待实现");
        }
    }
}
