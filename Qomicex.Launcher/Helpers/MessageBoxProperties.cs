using Avalonia;
using Avalonia.Controls;

namespace Qomicex.Launcher.Helpers;

/// <summary>
/// MessageBox 附加属性，用于控制大小限制行为
/// </summary>
public static class MessageBoxProperties
{
    /// <summary>
    /// 定义 DisableSizeLimit 附加属性
    /// </summary>
    public static readonly AttachedProperty<bool> DisableSizeLimitProperty =
        AvaloniaProperty.RegisterAttached<Window, Window, bool>("DisableSizeLimit", inherits: true);

    /// <summary>
    /// 获取 DisableSizeLimit 属性值
    /// </summary>
    public static bool GetDisableSizeLimit(Window window) => window.GetValue(DisableSizeLimitProperty);

    /// <summary>
    /// 设置 DisableSizeLimit 属性值
    /// </summary>
    public static void SetDisableSizeLimit(Window window, bool value) => window.SetValue(DisableSizeLimitProperty, value);
}