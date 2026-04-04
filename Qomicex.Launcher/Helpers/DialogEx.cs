using System;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;
using Ursa.Controls;

namespace Qomicex.Launcher.Helpers;

/// <summary>
/// 扩展的对话框，支持大小限制和特殊标记重载
/// </summary>
public static class DialogEx
{
    /// <summary>
    /// 显示模态对话框，默认限制大小为父窗口的 80%
    /// </summary>
    public static async Task<DialogResult> ShowModal<TView, TViewModel>(
        TViewModel vm,
        OverlayDialogOptions? options = null,
        bool limitSize = true)
        where TView : Control, new()
        where TViewModel : class
    {
        var view = new TView();

        if (limitSize)
        {
            var mainWindow = Avalonia.Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop
                ? desktop.MainWindow
                : null;

            if (mainWindow != null)
            {
                var bounds = mainWindow.Bounds;
                view.Width = bounds.Width * 0.8;
                view.Height = bounds.Height * 0.8;
            }
        }

        // 使用命名参数确保正确调用
        //var result = await OverlayDialog.ShowModal<TView, TViewModel>(vm: vm, options: options);
        var result = await OverlayDialog.ShowModal(view, vm, null, options);
        return result;
    }

    /// <summary>
    /// 显示自定义模态对话框，默认限制大小为父窗口的 80%
    /// </summary>
    public static async Task<TResult> ShowCustomModal<TView, TViewModel, TResult>(
        TViewModel vm,
        OverlayDialogOptions? options = null,
        bool limitSize = true)
        where TView : Control, new()
        where TViewModel : class
    {
        // 使用命名参数确保正确调用
        var result = await OverlayDialog.ShowCustomModal<TView, TViewModel, TResult>(vm: vm, options: options);

        if (limitSize)
        {
            await ApplySizeLimitToTopmostWindowAsync();
        }

        return result;
    }

    /// <summary>
    /// 显示模态对话框（不带大小限制标记的重载，用于特殊场景）
    /// </summary>
    public static async Task<DialogResult> ShowModalUnlimited<TView, TViewModel>(
        TViewModel vm,
        OverlayDialogOptions? options = null)
        where TView : Control, new()
        where TViewModel : class
    {
        return await ShowModal<TView, TViewModel>(vm, options, limitSize: false);
    }

    /// <summary>
    /// 显示自定义模态对话框（不带大小限制标记的重载，用于特殊场景）
    /// </summary>
    public static async Task<TResult> ShowCustomModalUnlimited<TView, TViewModel, TResult>(
        TViewModel vm,
        OverlayDialogOptions? options = null)
        where TView : Control, new()
        where TViewModel : class
    {
        return await ShowCustomModal<TView, TViewModel, TResult>(vm, options, limitSize: false);
    }

    private static async Task ApplySizeLimitToTopmostWindowAsync()
    {
        const int maxRetries = 10;
        const int delayMs = 50;

        for (int i = 0; i < maxRetries; i++)
        {
            try
            {
                if (Application.Current?.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime desktop)
                    return;

                // 使用主窗口作为父窗口，确保跨平台兼容性
                var mainWindow = desktop.MainWindow;
                if (mainWindow is null) return;

                // 查找最近打开的对话框窗口
                var dialogWindow = desktop.Windows
                    .FirstOrDefault(w => w != mainWindow &&
                                       (w.GetType().Name.Contains("DialogWindow") ||
                                        w.GetType().Name.Contains("OverlayDialogWindow")));
                if (dialogWindow is null)
                {
                    // 窗口尚未创建，等待后重试
                    await Task.Delay(delayMs);
                    continue;
                }

                double maxWidth = mainWindow.Bounds.Width * 0.8;
                double maxHeight = mainWindow.Bounds.Height * 0.8;

                // 确保在UI线程上设置属性
                await Dispatcher.UIThread.InvokeAsync(() =>
                {
                    dialogWindow.MaxWidth = maxWidth;
                    dialogWindow.MaxHeight = maxHeight;
                });

                return; // 成功应用限制
            }
            catch
            {
                // 忽略错误，继续重试
                await Task.Delay(delayMs);
            }
        }

        // 达到最大重试次数仍未找到窗口，放弃
    }
}