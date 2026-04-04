using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;
using Ursa.Controls;

namespace Qomicex.Launcher.Helpers;

/// <summary>
/// 扩展的消息框，支持大小限制和特殊标记重载
/// </summary>
public static class MessageBoxEx
{
    private static readonly MethodInfo? _showOverlayAsyncMethod;
    private static readonly ParameterInfo[]? _parameters;

    static MessageBoxEx()
    {
        // 通过反射获取 ShowOverlayAsync 方法
        var methods = typeof(MessageBox).GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Where(m => m.Name == "ShowOverlayAsync" && m.GetParameters().Length == 4)
            .ToList();

        // 选择返回类型为 Task<MessageBoxResult> 的方法
        _showOverlayAsyncMethod = methods.FirstOrDefault(m => m.ReturnType == typeof(Task<MessageBoxResult>));
        if (_showOverlayAsyncMethod != null)
        {
            _parameters = _showOverlayAsyncMethod.GetParameters();
        }
    }

    /// <summary>
    /// 显示覆盖层消息框，默认限制大小为父窗口的 80%
    /// </summary>
    public static async Task<MessageBoxResult> ShowOverlayAsync(
        string? message,
        string? title = null,
        MessageBoxIcon icon = MessageBoxIcon.None,
        MessageBoxButton button = MessageBoxButton.OK,
        bool limitSize = true)
    {
        if (_showOverlayAsyncMethod == null || _parameters == null)
        {
            // 回退到原始调用（使用命名参数）
            return await MessageBox.ShowOverlayAsync(message: message, title: title, icon: icon, button: button);
        }

        // 准备参数数组，根据参数名称匹配
        var args = new object?[4];
        for (int i = 0; i < _parameters.Length; i++)
        {
            var param = _parameters[i];
            if (param.Name?.Equals("message", StringComparison.OrdinalIgnoreCase) == true)
                args[i] = message;
            else if (param.Name?.Equals("title", StringComparison.OrdinalIgnoreCase) == true)
                args[i] = title;
            else if (param.Name?.Equals("icon", StringComparison.OrdinalIgnoreCase) == true)
                args[i] = icon;
            else if (param.Name?.Equals("button", StringComparison.OrdinalIgnoreCase) == true)
                args[i] = button;
            else
                args[i] = null;
        }

        try
        {
            var task = (Task<MessageBoxResult>)_showOverlayAsyncMethod.Invoke(null, args)!;
            var result = await task;

            if (limitSize)
            {
                await ApplySizeLimitToTopmostWindowAsync();
            }

            return result;
        }
        catch
        {
            // 如果反射调用失败，回退到原始调用
            return await MessageBox.ShowOverlayAsync(message: message, title: title, icon: icon, button: button);
        }
    }

    /// <summary>
    /// 显示覆盖层消息框（不带大小限制标记的重载，用于特殊场景）
    /// </summary>
    public static async Task<MessageBoxResult> ShowOverlayUnlimitedAsync(
        string? message,
        string? title = null,
        MessageBoxIcon icon = MessageBoxIcon.None,
        MessageBoxButton button = MessageBoxButton.OK)
    {
        return await ShowOverlayAsync(message, title, icon, button, limitSize: false);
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

                var messageBoxWindow = desktop.Windows
                    .FirstOrDefault(w => w != mainWindow && w.GetType().Name.Contains("MessageBoxWindow"));
                if (messageBoxWindow is null)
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
                    messageBoxWindow.MaxWidth = maxWidth;
                    messageBoxWindow.MaxHeight = maxHeight;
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