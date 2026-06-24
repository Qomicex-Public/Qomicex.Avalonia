using System;
using System.Collections.Generic;
using Avalonia.Controls;

namespace Qomicex.Launcher.Helpers;

public static class GlassHelper
{
    public static List<WindowTransparencyLevel> GetTransparencyLevels()
    {
        if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000))
            return [WindowTransparencyLevel.AcrylicBlur, WindowTransparencyLevel.Transparent];
        if (OperatingSystem.IsWindowsVersionAtLeast(10))
            return [WindowTransparencyLevel.Blur, WindowTransparencyLevel.Transparent];
        if (OperatingSystem.IsMacOS())
            return [WindowTransparencyLevel.Blur, WindowTransparencyLevel.Transparent];
        return [WindowTransparencyLevel.Transparent];
    }
}
