# UI 重构实施计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 重构启动器 UI，实现现代化毛玻璃视觉、Reveal 光标交互、统一设计系统，同时将旧 UI 备份到 Views.Legacy/

**Architecture:** 保留 Semi.Avalonia 主题令牌基础设施，移除 UrsaWindow 改用标准 Window+自绘标题栏，新建 DesignTokens/GlassStyles/BaseStyles 三层样式体系，拆分 MainWindow 为 Window+SidebarNav，重构卡片控件和对话框

**Tech Stack:** Avalonia 11.3.12, Semi.Avalonia 11.3.7.3, FluentIcons 2.0.319, CommunityToolkit.Mvvm 8.4.0, net10.0

## Global Constraints

- 目标框架 `net10.0`，所有构建使用 `dotnet build Qomicex.Launcher/Qomicex.Launcher.csproj`
- 无测试项目，验证手段为 `dotnet build` 成功 + 运行时检查
- 保留 `SemiTheme` 基础主题，移除 `u-semi:SemiTheme` 但保留 `Irihi.Ursa` NuGet 引用（UrsaToastService 仍在使用）
- 使用已存在的 FluentIcons (`ic:` 命名空间) 作为图标库
- 使用已存在的 `{m:L Key}` 标记扩展做本地化
- 所有新 Brush/Color 使用 `{DynamicResource}` 引用，确保主题切换兼容
- 不修改任何 ViewModel/.cs 文件（除 MainWindow.axaml.cs）
- 不修改 `ViewLocator.cs`、`App.axaml.cs` 中的 DI 注册
- Views.Legacy/ 必须是原始文件的完整副本备份

---

### Task 1: Git 分支 + 旧 UI 备份

**Files:**
- Create: `Qomicex.Launcher/Views.Legacy/` (完整目录树)
- Modify: 无

**Interfaces:**
- Consumes: 当前 `Views/` 和 `Controls/` 全部内容
- Produces: `Views.Legacy/` 包含旧 UI 完整备份

- [ ] **Step 1: 创建 ui-refactor 分支**

```bash
git checkout -b ui-refactor
```

- [ ] **Step 2: 备份旧 UI 到 Views.Legacy/**

```pwsh
New-Item -ItemType Directory -Path "Qomicex.Launcher\Views.Legacy" -Force
Copy-Item -Recurse "Qomicex.Launcher\Views\*" "Qomicex.Launcher\Views.Legacy\"
Copy-Item -Recurse "Qomicex.Launcher\Controls\*" "Qomicex.Launcher\Views.Legacy\Controls\"
Copy-Item -Recurse "Qomicex.Launcher\Styles\*" "Qomicex.Launcher\Views.Legacy\Styles\"
Copy-Item "Qomicex.Launcher\App.axaml" "Qomicex.Launcher\Views.Legacy\App.axaml.bak"
```

- [ ] **Step 3: 验证备份存在**

```bash
dir Qomicex.Launcher\Views.Legacy\
```

- [ ] **Step 4: 提交备份**

```bash
git add Qomicex.Launcher/Views.Legacy/
git commit -m "chore: backup old UI to Views.Legacy"
```

---

### Task 2: 扩展主题文件 - 新增颜色令牌

**Files:**
- Modify: `Qomicex.Launcher/Themes/Dark/DarkTheme.axaml` (在现有令牌后追加)
- Modify: `Qomicex.Launcher/Themes/Light/LightTheme.axaml` (在现有令牌后追加)

**Interfaces:**
- Consumes: 现有的 Color/Brush 令牌系统
- Produces: 新增 `GlassStrongBrush`, `GlassMediumBrush`, `GlassLightBrush`, `GlassHoverBrush`, `GlassBorderBrush`, `FocusOutlineBrush`, `TextOnImageBrush`, `GlassOverlayBrush`, `GlassGradientStartColor/EndColor`, `SkeletonPulseStartBrush/EndBrush`, `GlassCardHoverBrush`

- [ ] **Step 1: 在 DarkTheme.axaml 的 `</ResourceDictionary>` 前追加毛玻璃和交互令牌**

在 `Qomicex.Launcher/Themes/Dark/DarkTheme.axaml` 末尾（`</ResourceDictionary>` 前）追加：

```xml
  <!-- ==================== 毛玻璃令牌 (Glass Tokens) ==================== -->
  <!-- GlassStrong: 侧边栏, 高模糊 -->
  <Color x:Key="GlassStrongColor">#121214</Color>
  <SolidColorBrush x:Key="GlassStrongBrush" Color="{StaticResource GlassStrongColor}" Opacity="0.70" />
  <!-- GlassMedium: 对话框 -->
  <Color x:Key="GlassMediumColor">#1A1A1C</Color>
  <SolidColorBrush x:Key="GlassMediumBrush" Color="{StaticResource GlassMediumColor}" Opacity="0.60" />
  <!-- GlassLight: 卡片 -->
  <Color x:Key="GlassLightColor">#0D0D0F</Color>
  <SolidColorBrush x:Key="GlassLightBrush" Color="{StaticResource GlassLightColor}" Opacity="0.40" />
  <!-- GlassHover: 卡片 Hover -->
  <Color x:Key="GlassHoverColor">#1A1A1C</Color>
  <SolidColorBrush x:Key="GlassHoverBrush" Color="{StaticResource GlassHoverColor}" Opacity="0.50" />
  <!-- GlassBorder -->
  <SolidColorBrush x:Key="GlassBorderBrush" Color="#FFFFFF" Opacity="0.06" />
  <!-- FocusOutline -->
  <SolidColorBrush x:Key="FocusOutlineBrush" Color="#4ADE80" Opacity="0.50" />
  <!-- TextOnImage (资源卡片截图上的文字) -->
  <SolidColorBrush x:Key="TextOnImageBrush" Color="#FFFFFF" />
  <!-- GlassOverlay (资源卡片截图渐变遮罩) -->
  <SolidColorBrush x:Key="GlassOverlayBrush" Color="#1A1A2E" Opacity="0.80" />
  <!-- GlassGradient (资源卡片截图区渐变停止点) -->
  <Color x:Key="GlassGradientStartColor">#00FFFFFF</Color>
  <Color x:Key="GlassGradientEndColor">#CC1A1A2E</Color>
```

- [ ] **Step 2: 在 DarkTheme.axaml 追加骨架屏和 Reveal 令牌**

继续追加：

```xml
  <!-- ==================== 骨架屏令牌 (Skeleton Tokens) ==================== -->
  <SolidColorBrush x:Key="SkeletonPulseStartBrush" Color="#2D2D2F" />
  <SolidColorBrush x:Key="SkeletonPulseEndBrush" Color="#3D3D3F" />
  <!-- CardHoverBackground -->
  <SolidColorBrush x:Key="CardHoverBackground" Color="{StaticResource AccentLowColor}" Opacity="0.15" />
```

- [ ] **Step 3: 在 LightTheme.axaml 追加对应亮色令牌**

打开 `Qomicex.Launcher/Themes/Light/LightTheme.axaml`，在末尾追加（亮色版对应值）：

```xml
  <!-- ==================== 毛玻璃令牌 (Glass Tokens) ==================== -->
  <Color x:Key="GlassStrongColor">#FFFFFF</Color>
  <SolidColorBrush x:Key="GlassStrongBrush" Color="{StaticResource GlassStrongColor}" Opacity="0.70" />
  <Color x:Key="GlassMediumColor">#F5F5F5</Color>
  <SolidColorBrush x:Key="GlassMediumBrush" Color="{StaticResource GlassMediumColor}" Opacity="0.60" />
  <Color x:Key="GlassLightColor">#FFFFFF</Color>
  <SolidColorBrush x:Key="GlassLightBrush" Color="{StaticResource GlassLightColor}" Opacity="0.40" />
  <Color x:Key="GlassHoverColor">#F5F5F5</Color>
  <SolidColorBrush x:Key="GlassHoverBrush" Color="{StaticResource GlassHoverColor}" Opacity="0.50" />
  <SolidColorBrush x:Key="GlassBorderBrush" Color="#000000" Opacity="0.06" />
  <SolidColorBrush x:Key="FocusOutlineBrush" Color="#16A34A" Opacity="0.50" />
  <SolidColorBrush x:Key="TextOnImageBrush" Color="#FFFFFF" />
  <SolidColorBrush x:Key="GlassOverlayBrush" Color="#F5F5F5" Opacity="0.80" />
  <Color x:Key="GlassGradientStartColor">#00FFFFFF</Color>
  <Color x:Key="GlassGradientEndColor">#CCF0FDF4</Color>

  <!-- ==================== 骨架屏令牌 (Skeleton Tokens) ==================== -->
  <SolidColorBrush x:Key="SkeletonPulseStartBrush" Color="#E5E5E5" />
  <SolidColorBrush x:Key="SkeletonPulseEndBrush" Color="#D4D4D4" />
  <SolidColorBrush x:Key="CardHoverBackground" Color="{StaticResource AccentLowColor}" Opacity="0.10" />
```

- [ ] **Step 4: 构建验证**

```bash
dotnet build Qomicex.Launcher/Qomicex.Launcher.csproj
```

Expected: Build succeeded

- [ ] **Step 5: 提交**

```bash
git add Qomicex.Launcher/Themes/
git commit -m "feat: add glass/skeleton/reveal tokens to theme files"
```

---

### Task 3: 创建 DesignTokens.axaml

**Files:**
- Create: `Qomicex.Launcher/Styles/DesignTokens.axaml`

**Interfaces:**
- Consumes: 无外部输入
- Produces: `RadiusSm/Md/Lg/Xl/Full`, `Space1-Space16`, `FontXs-Font4xl`, `DurationFast/Normal/Slow`, `ShadowSm/Md/Lg/Xl`, `ShadowCard/ShadowCardHover`, `ShadowNone`, 向后兼容默认色

- [ ] **Step 1: 创建 DesignTokens.axaml**

```xml
<ResourceDictionary xmlns="https://github.com/avaloniaui"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">

  <!-- ==================== 圆角 ==================== -->
  <CornerRadius x:Key="RadiusSm">4</CornerRadius>
  <CornerRadius x:Key="RadiusMd">8</CornerRadius>
  <CornerRadius x:Key="RadiusLg">12</CornerRadius>
  <CornerRadius x:Key="RadiusXl">16</CornerRadius>
  <CornerRadius x:Key="RadiusFull">9999</CornerRadius>

  <!-- ==================== 间距 ==================== -->
  <x:Double x:Key="Space1">4</x:Double>
  <x:Double x:Key="Space2">8</x:Double>
  <x:Double x:Key="Space3">12</x:Double>
  <x:Double x:Key="Space4">16</x:Double>
  <x:Double x:Key="Space5">20</x:Double>
  <x:Double x:Key="Space6">24</x:Double>
  <x:Double x:Key="Space8">32</x:Double>
  <x:Double x:Key="Space10">40</x:Double>
  <x:Double x:Key="Space12">48</x:Double>
  <x:Double x:Key="Space16">64</x:Double>

  <!-- ==================== 字体大小 ==================== -->
  <x:Double x:Key="FontXs">12</x:Double>
  <x:Double x:Key="FontSm">14</x:Double>
  <x:Double x:Key="FontBase">16</x:Double>
  <x:Double x:Key="FontLg">18</x:Double>
  <x:Double x:Key="FontXl">20</x:Double>
  <x:Double x:Key="Font2xl">24</x:Double>
  <x:Double x:Key="Font3xl">30</x:Double>
  <x:Double x:Key="Font4xl">36</x:Double>

  <!-- ==================== 动画时长 ==================== -->
  <x:TimeSpan x:Key="DurationFast">00:00:00.150</x:TimeSpan>
  <x:TimeSpan x:Key="DurationNormal">00:00:00.250</x:TimeSpan>
  <x:TimeSpan x:Key="DurationSlow">00:00:00.350</x:TimeSpan>

  <!-- ==================== 阴影 ==================== -->
  <BoxShadows x:Key="ShadowNone">0 0 0 0 #00000000</BoxShadows>
  <BoxShadows x:Key="ShadowSm">0 1 2 0 #0000000D</BoxShadows>
  <BoxShadows x:Key="ShadowMd">0 4 6 -1 #0000001A</BoxShadows>
  <BoxShadows x:Key="ShadowLg">0 10 15 -3 #0000001A</BoxShadows>
  <BoxShadows x:Key="ShadowXl">0 20 25 -5 #0000001A</BoxShadows>
  <BoxShadows x:Key="ShadowCard">0 2 8 -2 #00000026, 0 4 12 -4 #0000001A</BoxShadows>
  <BoxShadows x:Key="ShadowCardHover">0 8 24 -8 #00000040, 0 12 32 -12 #00000033</BoxShadows>

  <!-- ==================== 向后兼容 - 默认主题色 (被 ThemeDictionary 覆盖) ==================== -->
  <SolidColorBrush x:Key="BgPrimary" Color="#0D0D0F"/>
  <SolidColorBrush x:Key="BgSecondary" Color="#161618"/>
  <SolidColorBrush x:Key="BgCard" Color="#1A1A1C"/>
  <SolidColorBrush x:Key="BgCardHover" Color="#252527"/>
  <SolidColorBrush x:Key="BorderDefault" Color="#2D2D2F"/>
  <SolidColorBrush x:Key="SideBarBackground" Color="#121214"/>
  <SolidColorBrush x:Key="MainBackground" Color="#0D0D0F"/>
  <SolidColorBrush x:Key="CardBackground" Color="#1A1A1C"/>

  <Color x:Key="TextPrimaryColor">#FFFFFF</Color>
  <Color x:Key="TextSecondaryColor">#A3A3A3</Color>
  <Color x:Key="TextMutedColor">#737373</Color>

  <SolidColorBrush x:Key="TextPrimary" Color="{StaticResource TextPrimaryColor}"/>
  <SolidColorBrush x:Key="TextSecondary" Color="{StaticResource TextSecondaryColor}"/>
  <SolidColorBrush x:Key="TextMuted" Color="{StaticResource TextMutedColor}"/>

  <Color x:Key="AccentColor">#2ECC71</Color>
  <SolidColorBrush x:Key="AccentBrush" Color="{StaticResource AccentColor}"/>
  <SolidColorBrush x:Key="AccentLowBrush" Color="#1E3A2B"/>

</ResourceDictionary>
```

- [ ] **Step 2: 构建验证**

```bash
dotnet build Qomicex.Launcher/Qomicex.Launcher.csproj
```

Expected: Build succeeded. DesignTokens not yet referenced in App.axaml but should compile.

- [ ] **Step 3: 提交**

```bash
git add Qomicex.Launcher/Styles/DesignTokens.axaml
git commit -m "feat: create DesignTokens.axaml with radii/spacing/fonts/durations/shadows"
```

---

### Task 4: 创建 GlassStyles.axaml

**Files:**
- Create: `Qomicex.Launcher/Styles/GlassStyles.axaml`

**Interfaces:**
- Consumes: `GlassStrongBrush`, `GlassMediumBrush`, `GlassLightBrush`, `GlassHoverBrush`, `GlassBorderBrush` (来自 DarkTheme/LightTheme)
- Produces: `.GlassStrong`, `.GlassMedium`, `.GlassLight` 伪类样式

- [ ] **Step 1: 创建 GlassStyles.axaml**

```xml
<Styles xmlns="https://github.com/avaloniaui"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">

  <Style Selector="Border.GlassStrong">
    <Setter Property="Background" Value="{DynamicResource GlassStrongBrush}" />
    <Setter Property="BorderBrush" Value="{DynamicResource GlassBorderBrush}" />
    <Setter Property="BorderThickness" Value="1" />
  </Style>

  <Style Selector="Border.GlassMedium">
    <Setter Property="Background" Value="{DynamicResource GlassMediumBrush}" />
    <Setter Property="BorderBrush" Value="{DynamicResource GlassBorderBrush}" />
    <Setter Property="BorderThickness" Value="1" />
    <Setter Property="CornerRadius" Value="{StaticResource RadiusXl}" />
  </Style>

  <Style Selector="Border.GlassLight">
    <Setter Property="Background" Value="{DynamicResource GlassLightBrush}" />
    <Setter Property="BorderBrush" Value="{DynamicResource GlassBorderBrush}" />
    <Setter Property="BorderThickness" Value="1" />
  </Style>

  <Style Selector="Border.GlassLight:pointerover">
    <Setter Property="Background" Value="{DynamicResource GlassHoverBrush}" />
  </Style>

</Styles>
```

- [ ] **Step 2: 构建验证**

```bash
dotnet build Qomicex.Launcher/Qomicex.Launcher.csproj
```

- [ ] **Step 3: 提交**

```bash
git add Qomicex.Launcher/Styles/GlassStyles.axaml
git commit -m "feat: create GlassStyles.axaml with glass container classes"
```

---

### Task 5: 创建 BaseStyles.axaml

**Files:**
- Create: `Qomicex.Launcher/Styles/BaseStyles.axaml`

**Interfaces:**
- Consumes: `FocusOutlineBrush`, `TextPrimary`, `TextSecondary`, `BgCard`, `BgCardHover`, `BorderDefault`, `BorderHover`, `AccentBrush`, `AccentHoverBrush`, `ErrorBrush`, `ErrorHoverBrush`, `ShadowCard`, `ShadowCardHover`, `RadiusLg`, `RadiusMd`（来自已定义令牌）
- Produces: 全局按钮/输入框/卡片/卡片 Reveal/Dialog 容器/菜单/骨架屏/焦点环样式

- [ ] **Step 1: 创建 BaseStyles.axaml - 按钮基础样式**

```xml
<Styles xmlns="https://github.com/avaloniaui"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">

  <!-- 焦点可见性 -->
  <Style Selector=":is(Button):focus-visible, :is(TextBox):focus-visible, :is(ComboBox):focus-visible">
    <Setter Property="BorderBrush" Value="{DynamicResource FocusOutlineBrush}" />
    <Setter Property="BorderThickness" Value="2" />
  </Style>

  <!-- Dialog 容器 -->
  <Style Selector="Border.DialogContainer">
    <Setter Property="Background" Value="{DynamicResource GlassMediumBrush}" />
    <Setter Property="CornerRadius" Value="{StaticResource RadiusXl}" />
    <Setter Property="BoxShadow" Value="{StaticResource ShadowXl}" />
    <Setter Property="MaxWidth" Value="560" />
    <Setter Property="BorderBrush" Value="{DynamicResource GlassBorderBrush}" />
    <Setter Property="BorderThickness" Value="1" />
  </Style>

  <!-- 卡片基础 -->
  <Style Selector="Border.BaseCard">
    <Setter Property="Background" Value="{DynamicResource BgCard}" />
    <Setter Property="BorderBrush" Value="{DynamicResource BorderDefault}" />
    <Setter Property="BorderThickness" Value="1" />
    <Setter Property="CornerRadius" Value="{StaticResource RadiusLg}" />
    <Setter Property="Transitions">
      <Transitions>
        <BoxShadowsTransition Property="BoxShadow" Duration="0:0:0.2" />
        <BrushTransition Property="BorderBrush" Duration="0:0:0.15" />
        <BrushTransition Property="Background" Duration="0:0:0.15" />
      </Transitions>
    </Setter>
  </Style>

  <Style Selector="Border.BaseCard:pointerover">
    <Setter Property="BoxShadow" Value="{StaticResource ShadowCard}" />
    <Setter Property="BorderBrush" Value="{DynamicResource BorderHover}" />
    <Setter Property="Background" Value="{DynamicResource CardHoverBackground}" />
  </Style>

  <!-- 菜单统一样式 -->
  <Style Selector="MenuFlyoutPresenter">
    <Setter Property="CornerRadius" Value="10" />
    <Setter Property="Padding" Value="4" />
  </Style>

  <Style Selector="MenuItem">
    <Setter Property="CornerRadius" Value="{StaticResource RadiusMd}" />
    <Setter Property="Margin" Value="0,1" />
  </Style>

</Styles>
```

- [ ] **Step 2: 构建验证**

```bash
dotnet build Qomicex.Launcher/Qomicex.Launcher.csproj
```

- [ ] **Step 3: 提交**

```bash
git add Qomicex.Launcher/Styles/BaseStyles.axaml
git commit -m "feat: create BaseStyles.axaml with button/card/dialog/focus styles"
```

---

### Task 6: 增强 NavListBoxStyles.axaml

**Files:**
- Modify: `Qomicex.Launcher/Styles/NavListBoxStyles.axaml`

**Interfaces:**
- Consumes: `AccentLowBrush`, `AccentBrush`, `TextMuted`, `RadiusMd`
- Produces: 导航项 Hover/Selected 样式（增强过渡动画）

- [ ] **Step 1: 替换 NavListBoxStyles.axaml 内容**

```xml
<Styles xmlns="https://github.com/avaloniaui"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">

  <Style Selector="ListBox.Nav > ListBoxItem">
    <Setter Property="Padding" Value="12,10" />
    <Setter Property="CornerRadius" Value="{StaticResource RadiusMd}" />
    <Setter Property="Margin" Value="8,2" />
    <Setter Property="Background" Value="Transparent" />
    <Setter Property="Foreground" Value="{DynamicResource TextMuted}" />
    <Setter Property="Transitions">
      <Transitions>
        <BrushTransition Property="Background" Duration="0:0:0.15" />
        <BrushTransition Property="Foreground" Duration="0:0:0.15" />
      </Transitions>
    </Setter>
  </Style>

  <Style Selector="ListBox.Nav > ListBoxItem:pointerover /template/ ContentPresenter">
    <Setter Property="Background" Value="{DynamicResource AccentLowBrush}" />
  </Style>

  <Style Selector="ListBox.Nav > ListBoxItem:selected /template/ ContentPresenter">
    <Setter Property="Background" Value="{DynamicResource AccentLowBrush}" />
    <Setter Property="Foreground" Value="{DynamicResource AccentBrush}" />
  </Style>

  <Style Selector="ListBox.Nav > ListBoxItem:selected Border#Indicator">
    <Setter Property="IsVisible" Value="True" />
  </Style>

</Styles>
```

- [ ] **Step 2: 构建验证**

```bash
dotnet build Qomicex.Launcher/Qomicex.Launcher.csproj
```

- [ ] **Step 3: 提交**

```bash
git add Qomicex.Launcher/Styles/NavListBoxStyles.axaml
git commit -m "feat: enhance NavListBoxStyles with smooth transitions"
```

---

### Task 7: 创建 GlassHelper.cs

**Files:**
- Create: `Qomicex.Launcher/Helpers/GlassHelper.cs`

**Interfaces:**
- Consumes: `OperatingSystem` (BCL)
- Produces: `GlassHelper.GetTransparencyLevels()` → `List<WindowTransparencyLevel>`

- [ ] **Step 1: 创建 GlassHelper.cs**

```csharp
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
```

- [ ] **Step 2: 构建验证**

```bash
dotnet build Qomicex.Launcher/Qomicex.Launcher.csproj
```

- [ ] **Step 3: 提交**

```bash
git add Qomicex.Launcher/Helpers/GlassHelper.cs
git commit -m "feat: add GlassHelper for cross-platform transparency level detection"
```

---

### Task 8: 更新 App.axaml 样式引用链

**Files:**
- Modify: `Qomicex.Launcher/App.axaml`

**Interfaces:**
- Consumes: `Styles/DesignTokens.axaml`, `Styles/GlassStyles.axaml`, `Styles/BaseStyles.axaml`, `Styles/NavListBoxStyles.axaml`
- Produces: 更新后的样式加载顺序

- [ ] **Step 1: 替换 App.axaml 的 Application.Styles 和 MergeDictionaries 区块**

将 `App.axaml` 中的样式引用替换为：

```xml
    <Application.Styles>
        <semi:SemiTheme Locale="zh-CN" />
        <semi:SemiPopupAnimations />
        <StyleInclude Source="avares://Qomicex.Launcher/Styles/DesignTokens.axaml" />
        <StyleInclude Source="avares://Qomicex.Launcher/Styles/GlassStyles.axaml" />
        <StyleInclude Source="avares://Qomicex.Launcher/Styles/BaseStyles.axaml" />
        <StyleInclude Source="avares://Qomicex.Launcher/Styles/NavListBoxStyles.axaml" />
    </Application.Styles>

    <Application.Resources>
        <ResourceDictionary>
            <ResourceDictionary.ThemeDictionaries>
                <ResourceDictionary x:Key="Light">
                    <ResourceDictionary.MergedDictionaries>
                        <ResourceInclude Source="avares://Qomicex.Launcher/Themes/Light/LightTheme.axaml" />
                    </ResourceDictionary.MergedDictionaries>
                    <SolidColorBrush x:Key="ButtonDefaultPrimaryForeground" Color="{DynamicResource TextPrimaryColor}" />
                </ResourceDictionary>
                <ResourceDictionary x:Key="Dark">
                    <ResourceDictionary.MergedDictionaries>
                        <ResourceInclude Source="avares://Qomicex.Launcher/Themes/Dark/DarkTheme.axaml" />
                    </ResourceDictionary.MergedDictionaries>
                    <SolidColorBrush x:Key="ButtonDefaultPrimaryForeground" Color="{DynamicResource TextPrimaryColor}" />
                </ResourceDictionary>
            </ResourceDictionary.ThemeDictionaries>
        </ResourceDictionary>
    </Application.Resources>
```

具体编辑操作：
- 删除 `<u-semi:SemiTheme .../>`
- 删除 `MergedDictionaries` 中的 `Styles/Themes.axaml`
- 删除 `<Style Selector="HeaderedContentControl">` 块
- 添加 `StyleInclude` 指向 `DesignTokens.axaml`, `GlassStyles.axaml`, `BaseStyles.axaml`
- 移除 `xmlns:u="https://irihi.tech/ursa"` 和 `xmlns:u-semi="..."` 命名空间声明（如果不再使用）

- [ ] **Step 2: 构建验证**

```bash
dotnet build Qomicex.Launcher/Qomicex.Launcher.csproj
```

Expected: Build succeeded with no reference errors.

- [ ] **Step 3: 提交**

```bash
git add Qomicex.Launcher/App.axaml
git commit -m "feat: update App.axaml style chain - add DesignTokens/GlassStyles/BaseStyles, remove Ursa theme and Themes.axaml"
```

---

### Task 9: 重写 MainWindow (Window + 自绘标题栏)

**Files:**
- Modify: `Qomicex.Launcher/Views/MainWindow.axaml` (完全重写)
- Modify: `Qomicex.Launcher/Views/MainWindow.axaml.cs` (修改基类 + 添加平台检测)

**Interfaces:**
- Consumes: `MainWindowViewModel` (TogglePaneCommand, IsPaneOpen, NavItems, SelectedNavItem, CurrentPage), `GlassHelper`, FluentIcons
- Produces: 标准 Window + 自绘标题栏 + ContentArea 布局

- [ ] **Step 1: 替换 MainWindow.axaml.cs**

```csharp
using Avalonia.Controls;
using Qomicex.Launcher.Helpers;

namespace Qomicex.Launcher.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            TransparencyLevelHint = GlassHelper.GetTransparencyLevels();
            ExtendClientAreaToDecorationsHint = true;
            ExtendClientAreaTitleBarHeightHint = 36;
            InitializeComponent();
        }
    }
}
```

- [ ] **Step 2: 替换 MainWindow.axaml**

按照架构图重写 MainWindow：

```xml
<Window
    x:Class="Qomicex.Launcher.Views.MainWindow"
    xmlns="https://github.com/avaloniaui"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:ic="using:FluentIcons.Avalonia"
    xmlns:m="using:Qomicex.Launcher.MarkupExtensions"
    xmlns:views="using:Qomicex.Launcher.Views"
    xmlns:pages="using:Qomicex.Launcher.Views.Pages"
    xmlns:vm="using:Qomicex.Launcher.ViewModels"
    xmlns:vmp="using:Qomicex.Launcher.ViewModels.Pages"
    Title="{m:L App_Title}"
    Width="1100"
    Height="700"
    MinWidth="900"
    MinHeight="600"
    x:DataType="vm:MainWindowViewModel"
    Icon="/Assets/icon.ico"
    WindowStartupLocation="CenterScreen"
    Background="Transparent">

    <Design.DataContext>
        <vm:MainWindowViewModel />
    </Design.DataContext>

    <Window.DataTemplates>
        <DataTemplate DataType="{x:Type vm:HomeViewModel}">
            <views:HomeView />
        </DataTemplate>
        <DataTemplate DataType="{x:Type vm:InstancesViewModel}">
            <views:InstancesView />
        </DataTemplate>
        <DataTemplate DataType="{x:Type vm:AccountManagementViewModel}">
            <views:AccountManagementView />
        </DataTemplate>
        <DataTemplate DataType="{x:Type vm:SettingsViewModel}">
            <views:SettingsView />
        </DataTemplate>
        <DataTemplate DataType="{x:Type vmp:ResourceCenterViewModel}">
            <pages:ResourceCenterView />
        </DataTemplate>
        <DataTemplate DataType="{x:Type vmp:SearchResultViewModel}">
            <pages:SearchResultView />
        </DataTemplate>
    </Window.DataTemplates>

    <Window.Styles>
        <Style Selector="Border#SideBar">
            <Setter Property="Width" Value="260" />
            <Setter Property="Transitions">
                <Transitions>
                    <DoubleTransition Easing="CubicEaseOut" Property="Width" Duration="0:0:0.3" />
                </Transitions>
            </Setter>
        </Style>
        <Style Selector=":is(Window).collapsed Border#SideBar">
            <Setter Property="Width" Value="64" />
        </Style>
    </Window.Styles>

    <Panel>
        <Grid RowDefinitions="Auto,*">
            <!-- 自绘标题栏 -->
            <Border
                Grid.Row="0"
                Height="36"
                Background="{DynamicResource GlassStrongBrush}"
                BorderBrush="{DynamicResource GlassBorderBrush}"
                BorderThickness="0,0,0,1"
                IsHitTestVisible="False">
                <Grid ColumnDefinitions="*,Auto">
                    <StackPanel
                        Grid.Column="0"
                        Margin="12,0"
                        VerticalAlignment="Center"
                        Orientation="Horizontal"
                        Spacing="8">
                        <Border
                            Width="16"
                            Height="16"
                            CornerRadius="4">
                            <Image Source="/Assets/icon.ico" Stretch="Uniform" />
                        </Border>
                        <TextBlock
                            VerticalAlignment="Center"
                            FontSize="12"
                            Foreground="{DynamicResource TextPrimary}"
                            Text="{m:L App_Name}" />
                    </StackPanel>
                </Grid>
            </Border>

            <!-- 主内容区 -->
            <Grid Grid.Row="1" ColumnDefinitions="Auto,*">
                <!-- 侧边栏 -->
                <Border
                    Name="SideBar"
                    Grid.Column="0"
                    Background="{DynamicResource GlassStrongBrush}"
                    BorderBrush="{DynamicResource GlassBorderBrush}"
                    BorderThickness="0,0,1,0">
                    <Grid Margin="0,8" RowDefinitions="Auto,*,Auto">
                        <!-- 折叠按钮 -->
                        <Button
                            Name="ToggleBtn"
                            Grid.Row="0"
                            Padding="8"
                            HorizontalAlignment="Left"
                            Margin="16,0,0,12"
                            Background="Transparent"
                            Command="{Binding TogglePaneCommand}">
                            <ic:SymbolIcon FontSize="20" Symbol="Navigation" />
                        </Button>

                        <!-- 导航列表 -->
                        <ListBox
                            Grid.Row="1"
                            Background="Transparent"
                            Classes="Nav"
                            ItemsSource="{Binding NavItems}"
                            SelectedItem="{Binding SelectedNavItem}">
                            <ListBox.ItemTemplate>
                                <DataTemplate>
                                    <Grid ToolTip.Tip="{Binding Title}">
                                        <Border
                                            Name="Indicator"
                                            Width="3"
                                            Height="16"
                                            Margin="-6,0,0,0"
                                            HorizontalAlignment="Left"
                                            VerticalAlignment="Center"
                                            Background="{DynamicResource AccentBrush}"
                                            CornerRadius="2"
                                            IsVisible="False" />
                                        <StackPanel Orientation="Horizontal" Spacing="14">
                                            <ic:SymbolIcon FontSize="20" Symbol="{Binding Icon}" />
                                            <TextBlock
                                                VerticalAlignment="Center"
                                                FontWeight="Medium"
                                                Text="{Binding Title}" />
                                        </StackPanel>
                                    </Grid>
                                </DataTemplate>
                            </ListBox.ItemTemplate>
                        </ListBox>
                    </Grid>
                </Border>

                <!-- 内容区 -->
                <Grid Grid.Column="1" Margin="32">
                    <TransitioningContentControl Content="{Binding CurrentPage}">
                        <TransitioningContentControl.PageTransition>
                            <CrossFade Duration="0:0:0.3" />
                        </TransitioningContentControl.PageTransition>
                    </TransitioningContentControl>
                </Grid>
            </Grid>
        </Grid>

        <!-- 系统标题栏按钮覆盖层 -->
        <Panel Margin="0,0,0,0"
               VerticalAlignment="Top"
               HorizontalAlignment="Right"
               Height="36">
        </Panel>
    </Panel>
</Window>
```

**注意：** 标题栏按钮（最小化/最大化/关闭）由 Avalonia 内置处理（`ExtendClientAreaToDecorationsHint=true` 会显示系统原生按钮）。自绘标题栏区域留 Logo + 应用名即可。

- [ ] **Step 3: 构建验证**

```bash
dotnet build Qomicex.Launcher/Qomicex.Launcher.csproj
```

Expected: Build succeeded. ViewValidator 不应报错因为 ViewLocator 仍在 App.axaml.cs 中。

- [ ] **Step 4: 提交**

```bash
git add Qomicex.Launcher/Views/MainWindow.axaml Qomicex.Launcher/Views/MainWindow.axaml.cs
git commit -m "feat: rewrite MainWindow with standard Window + custom titlebar + glass sidebar"
```

---

### Task 10: 重构 InstanceCard (精简 + Reveal)

**Files:**
- Modify: `Qomicex.Launcher/Controls/InstanceCard.axaml`
- Modify: `Qomicex.Launcher/Controls/InstanceCard.axaml.cs`

**Interfaces:**
- Consumes: 现有 StyledProperties (Title, IconPath, Tags, LaunchCommand 等 25+ 属性保持不变)
- Produces: 精简版 InstanceCard (~200 行) + 毛玻璃卡片容器 + Reveal hover

- [ ] **Step 1: 在 InstanceCard.axaml.cs 中添加 Reveal PointerMoved 处理**

在 `InstanceCard` 类中添加：

```csharp
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;

namespace Qomicex.Launcher.Controls;

public partial class InstanceCard : UserControl
{
    // 保留现有的所有 StyledProperties...

    public static readonly StyledProperty<BoxShadows> RevealShadowProperty =
        AvaloniaProperty.Register<InstanceCard, BoxShadows>(nameof(RevealShadow));

    public BoxShadows RevealShadow
    {
        get => GetValue(RevealShadowProperty);
        set => SetValue(RevealShadowProperty, value);
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (MainContainer == null) return;
        var pos = e.GetPosition(MainContainer);
        var centerX = MainContainer.Bounds.Width / 2;
        var centerY = MainContainer.Bounds.Height / 2;
        var offsetX = (pos.X - centerX) * 0.05;
        var offsetY = (pos.Y - centerY) * 0.05;
        RevealShadow = new BoxShadows(new BoxShadow
        {
            OffsetX = offsetX,
            OffsetY = offsetY,
            Blur = 12,
            Spread = -4,
            Color = Color.FromArgb(0x33, 0, 0, 0)
        });
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        RevealShadow = default;
    }
}
```

- [ ] **Step 2: 重写 InstanceCard.axaml**

```xml
<UserControl
    x:Class="Qomicex.Launcher.Controls.InstanceCard"
    xmlns="https://github.com/avaloniaui"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:c="using:Qomicex.Launcher.Controls"
    xmlns:converters="using:Qomicex.Launcher.Converters"
    xmlns:ic="using:FluentIcons.Avalonia"
    xmlns:m="using:Qomicex.Launcher.MarkupExtensions"
    xmlns:models="using:Qomicex.Launcher.Models"
    xmlns:services="using:Qomicex.Launcher.Services"
    x:Name="Root"
    x:DataType="c:InstanceCard">

    <UserControl.Resources>
        <converters:InstancePlayTimeConverter x:Key="InstancePlayTimeConverter" />
        <converters:StringIsNotEmptyConverter x:Key="StringIsNotEmptyConverter" />
        <converters:IconPathConverter x:Key="IconPathConverter" />
        <converters:IsVersionTagConverter x:Key="IsVersionTagConverter" />
        <converters:IsLoaderTagConverter x:Key="IsLoaderTagConverter" />
        <converters:IsExtraTagConverter x:Key="IsExtraTagConverter" />
        <converters:IsRunningConverter x:Key="IsRunningConverter" />
        <converters:InverseBooleanConverter x:Key="InverseBooleanConverter" />
    </UserControl.Resources>

    <Border
        Name="MainContainer"
        Margin="0,0,0,12"
        Padding="16"
        Background="{DynamicResource BgCard}"
        BorderBrush="{DynamicResource BorderDefault}"
        BorderThickness="1"
        CornerRadius="{StaticResource RadiusLg}"
        BoxShadow="{Binding RevealShadow, ElementName=Root}">
        <Grid ColumnDefinitions="Auto,*,Auto,Auto,Auto">
            <!-- 图标 -->
            <Border
                Grid.Column="0"
                Width="48" Height="48"
                ClipToBounds="True"
                CornerRadius="{StaticResource RadiusMd}">
                <Panel>
                    <Image Source="{Binding IconPath, ElementName=Root, Converter={StaticResource IconPathConverter}}" />
                    <Border
                        Width="16" Height="16"
                        Margin="0,0,2,2"
                        HorizontalAlignment="Right"
                        VerticalAlignment="Bottom"
                        Background="{DynamicResource InfoBrush}"
                        CornerRadius="6"
                        IsVisible="{Binding IsPinned, ElementName=Root}">
                        <ic:SymbolIcon FontSize="10" Foreground="White" Symbol="Pin" />
                    </Border>
                </Panel>
            </Border>

            <!-- 信息 -->
            <StackPanel Grid.Column="1" Margin="16,0" VerticalAlignment="Center">
                <TextBlock
                    MaxWidth="280"
                    FontSize="15" FontWeight="Bold"
                    Foreground="{DynamicResource TextPrimary}"
                    Text="{Binding Title, ElementName=Root}"
                    TextTrimming="CharacterEllipsis"
                    ToolTip.Tip="{Binding Title, ElementName=Root}" />
                <ItemsControl Margin="0,4,0,0" ItemsSource="{Binding Tags, ElementName=Root}">
                    <ItemsControl.ItemsPanel>
                        <ItemsPanelTemplate>
                            <WrapPanel />
                        </ItemsPanelTemplate>
                    </ItemsControl.ItemsPanel>
                    <ItemsControl.ItemTemplate>
                        <DataTemplate x:DataType="models:InstanceTag">
                            <Panel>
                                <Border
                                    Margin="0,0,8,4"
                                    Padding="6,2"
                                    Background="{DynamicResource AccentLowBrush}"
                                    CornerRadius="4"
                                    IsVisible="{Binding Type, Converter={StaticResource IsVersionTagConverter}}">
                                    <TextBlock
                                        MaxWidth="120"
                                        FontSize="11"
                                        Foreground="{DynamicResource AccentBrush}"
                                        Text="{Binding Text}"
                                        TextTrimming="CharacterEllipsis"
                                        ToolTip.Tip="{Binding Text}" />
                                </Border>
                                <Border
                                    Margin="0,0,8,4"
                                    Padding="6,2"
                                    Background="{DynamicResource InfoLightBrush}"
                                    CornerRadius="4"
                                    IsVisible="{Binding Type, Converter={StaticResource IsLoaderTagConverter}}">
                                    <TextBlock
                                        MaxWidth="120"
                                        FontSize="11"
                                        Foreground="{DynamicResource InfoBrush}"
                                        Text="{Binding Text}"
                                        TextTrimming="CharacterEllipsis"
                                        ToolTip.Tip="{Binding Text}" />
                                </Border>
                                <Border
                                    Margin="0,0,8,4"
                                    Padding="6,2"
                                    Background="{DynamicResource WarningLightBrush}"
                                    CornerRadius="4"
                                    IsVisible="{Binding Type, Converter={StaticResource IsExtraTagConverter}}">
                                    <TextBlock
                                        MaxWidth="120"
                                        FontSize="11"
                                        Foreground="{DynamicResource WarningBrush}"
                                        Text="{Binding Text}"
                                        TextTrimming="CharacterEllipsis"
                                        ToolTip.Tip="{Binding Text}" />
                                </Border>
                            </Panel>
                        </DataTemplate>
                    </ItemsControl.ItemTemplate>
                </ItemsControl>
            </StackPanel>

            <!-- 状态 -->
            <StackPanel Grid.Column="2" Margin="0,0,20,0" VerticalAlignment="Center" Spacing="4">
                <StackPanel
                    IsVisible="{Binding RunningState, ElementName=Root, Converter={StaticResource IsRunningConverter}}"
                    Orientation="Horizontal" Spacing="5">
                    <ic:FluentIcon FontSize="12" Icon="{Binding RunningStateIcon, ElementName=Root}" />
                    <TextBlock FontSize="12" Foreground="{DynamicResource AccentBrush}"
                               Text="{Binding RunningStateDescription, ElementName=Root}" />
                    <TextBlock FontSize="12" Foreground="{DynamicResource TextMuted}"
                               Text="{Binding RunningDurationText, ElementName=Root, StringFormat='({0})'}" />
                </StackPanel>
                <StackPanel
                    IsVisible="{Binding RunningState, ElementName=Root, Converter={StaticResource IsRunningConverter}, ConverterParameter=Inverse}"
                    Orientation="Horizontal" Spacing="5">
                    <ic:SymbolIcon FontSize="14" Foreground="{DynamicResource TextMuted}" Symbol="History" />
                    <TextBlock FontSize="12" Foreground="{DynamicResource TextMuted}">
                        <TextBlock.Text>
                            <MultiBinding Converter="{StaticResource InstancePlayTimeConverter}">
                                <Binding Path="PlayTimeSeconds" RelativeSource="{RelativeSource AncestorType=c:InstanceCard}" />
                                <Binding Path="[Unit_NeverPlayed]" Source="{x:Static services:LanguageManager.Instance}" />
                            </MultiBinding>
                        </TextBlock.Text>
                    </TextBlock>
                </StackPanel>
            </StackPanel>

            <!-- 操作按钮 -->
            <Button
                Name="SettingsButton"
                Grid.Column="3"
                Width="36" Height="36"
                Margin="0,0,10,0"
                Padding="0"
                Background="{DynamicResource BgSecondary}"
                BorderBrush="{DynamicResource BorderHover}"
                Command="{Binding SettingsCommand, ElementName=Root}"
                CommandParameter="{Binding SettingsCommandParameter, ElementName=Root}"
                CornerRadius="{StaticResource RadiusMd}">
                <ic:SymbolIcon FontSize="18" Foreground="{DynamicResource TextPrimary}" Symbol="Settings" />
            </Button>

            <Button
                Name="LaunchBtn"
                Grid.Column="4"
                Padding="18,8"
                Background="{DynamicResource AccentBrush}"
                Command="{Binding LaunchCommand, ElementName=Root}"
                CommandParameter="{Binding LaunchCommandParameter, ElementName=Root}"
                CornerRadius="{StaticResource RadiusMd}"
                FontWeight="Bold"
                Foreground="{DynamicResource TextInverse}"
                IsVisible="{Binding RunningState, ElementName=Root, Converter={StaticResource IsRunningConverter}, ConverterParameter=Inverse}">
                <StackPanel Orientation="Horizontal" Spacing="8">
                    <ic:SymbolIcon FontSize="16" Symbol="Play" />
                    <TextBlock Text="{m:L Button_Launch}" />
                </StackPanel>
            </Button>

            <Button
                Name="StopBtn"
                Grid.Column="4"
                Padding="18,8"
                Background="{DynamicResource ErrorBrush}"
                Command="{Binding StopCommand, ElementName=Root}"
                CommandParameter="{Binding StopCommandParameter, ElementName=Root}"
                CornerRadius="{StaticResource RadiusMd}"
                FontWeight="Bold"
                Foreground="{DynamicResource TextInverse}"
                IsVisible="{Binding RunningState, ElementName=Root, Converter={StaticResource IsRunningConverter}}">
                <StackPanel Orientation="Horizontal" Spacing="8">
                    <ic:SymbolIcon FontSize="16" Symbol="Stop" />
                    <TextBlock Text="{m:L Running_Stop}" />
                </StackPanel>
            </Button>

            <Button
                Name="MoreBtn"
                Grid.Column="5"
                Width="32" Height="32"
                Margin="10,0,0,0"
                Padding="0"
                VerticalAlignment="Center"
                Background="Transparent"
                BorderThickness="0"
                CornerRadius="{StaticResource RadiusMd}">
                <ic:SymbolIcon FontSize="18" Foreground="{DynamicResource TextMuted}" Symbol="MoreHorizontal" />
                <Button.Flyout>
                    <MenuFlyout Placement="BottomEdgeAlignedRight">
                        <MenuItem
                            Command="{Binding PinToHomeCommand, ElementName=Root}"
                            CommandParameter="{Binding PinToHomeCommandParameter, ElementName=Root}"
                            Header="{m:L Instance_PinToHome}"
                            IsVisible="{Binding IsPinned, ElementName=Root, Converter={StaticResource InverseBooleanConverter}}">
                            <MenuItem.Icon>
                                <ic:SymbolIcon FontSize="16" Symbol="Pin" />
                            </MenuItem.Icon>
                        </MenuItem>
                        <MenuItem
                            Command="{Binding PinToHomeCommand, ElementName=Root}"
                            CommandParameter="{Binding PinToHomeCommandParameter, ElementName=Root}"
                            Header="{m:L Instance_UnpinFromHome}"
                            IsVisible="{Binding IsPinned, ElementName=Root}">
                            <MenuItem.Icon>
                                <ic:SymbolIcon FontSize="16" Symbol="PinOff" />
                            </MenuItem.Icon>
                        </MenuItem>
                        <Separator />
                        <MenuItem
                            Command="{Binding OpenFolderCommand, ElementName=Root}"
                            CommandParameter="{Binding OpenFolderCommandParameter, ElementName=Root}"
                            Header="{m:L Instance_OpenFolder}">
                            <MenuItem.Icon>
                                <ic:SymbolIcon FontSize="16" Symbol="FolderOpen" />
                            </MenuItem.Icon>
                        </MenuItem>
                        <Separator />
                        <MenuItem
                            Command="{Binding DeleteInstanceCommand, ElementName=Root}"
                            CommandParameter="{Binding DeleteInstanceCommandParameter, ElementName=Root}"
                            Foreground="{DynamicResource ErrorBrush}"
                            Header="{m:L Instance_DeleteInstance}">
                            <MenuItem.Icon>
                                <ic:SymbolIcon FontSize="16" Foreground="{DynamicResource ErrorBrush}" Symbol="Delete" />
                            </MenuItem.Icon>
                        </MenuItem>
                    </MenuFlyout>
                </Button.Flyout>
            </Button>
        </Grid>
    </Border>
</UserControl>
```

- [ ] **Step 3: 构建验证**

```bash
dotnet build Qomicex.Launcher/Qomicex.Launcher.csproj
```

Expected: Build succeeded.

- [ ] **Step 4: 提交**

```bash
git add Qomicex.Launcher/Controls/InstanceCard.axaml Qomicex.Launcher/Controls/InstanceCard.axaml.cs
git commit -m "refactor: simplify InstanceCard with reveal shadow and glass styling"
```

---

### Task 11: 修复 ResourceCard 硬编码颜色

**Files:**
- Modify: `Qomicex.Launcher/Controls/ResourceCard.axaml`

**Interfaces:**
- Consumes: `GlassOverlayBrush`, `TextOnImageBrush`, `GlassGradientStartColor`, `GlassGradientEndColor`, `TextSecondary`, `TextMuted`, `BgSecondary`
- Produces: 主题感知的 ResourceCard

- [ ] **Step 1: 替换 ResourceCard.axaml 中的硬编码颜色**

关键修改：
- 渐变遮罩中 `#CC1a1a2e` → `{DynamicResource GlassGradientEndColor}`，保持透明度 `#CC`
- 渐变透明停止点 → `{DynamicResource GlassGradientStartColor}`
- 叠加信息中 `Foreground="White"` → `{DynamicResource TextOnImageBrush}`
- `#CC1a1a2e` 图标背景 → `{DynamicResource GlassOverlayBrush}`
- `#CCFFFFFF` → `{DynamicResource TextOnImageBrush}`，但降低透明度

由于文件较大（122行），逐个编辑：
1. 第 39 行：`<GradientStop Offset="1" Color="#CC1a1a2e" />` → `<GradientStop Offset="1" Color="{DynamicResource GlassGradientEndColor}" />`
2. 第 41 行渐变背景中第二个停止点不变（`Transparent`）
3. 第 52 行：`Background="#CC1a1a2e"` → `Background="{DynamicResource GlassOverlayBrush}"`
4. 第 71 行：`Foreground="#CCFFFFFF"` → `Foreground="{DynamicResource TextSecondary}"`

- [ ] **Step 2: 构建验证**

```bash
dotnet build Qomicex.Launcher/Qomicex.Launcher.csproj
```

- [ ] **Step 3: 提交**

```bash
git add Qomicex.Launcher/Controls/ResourceCard.axaml
git commit -m "fix: replace ResourceCard hardcoded colors with theme resources"
```

---

### Task 12: 优化 VersionCard + GridCard

**Files:**
- Modify: `Qomicex.Launcher/Controls/VersionCard.axaml`
- Modify: `Qomicex.Launcher/Controls/GridCard.axaml`

**Interfaces:**
- Consumes: `BgCardHover`, `AccentBrush`, `TextPrimary`, `TextSecondary`, `RadiusLg`, `RadiusMd`, `ShadowCard`, `BorderDefault`, `BorderHover`
- Produces: 统一样式的卡片控件

- [ ] **Step 1: 优化 VersionCard.axaml — 使用主题令牌**

将内联 `CornerRadius="6"` → `{StaticResource RadiusMd}`，内联 `Margin="12,8"` 抽象为 Style。

- [ ] **Step 2: 优化 GridCard.axaml — 添加 BaseCard 样式类**

为外层 `Border` 添加 `Classes="BaseCard"` 继承 hover 效果。

- [ ] **Step 3: 构建验证**

```bash
dotnet build Qomicex.Launcher/Qomicex.Launcher.csproj
```

- [ ] **Step 4: 提交**

```bash
git add Qomicex.Launcher/Controls/VersionCard.axaml Qomicex.Launcher/Controls/GridCard.axaml
git commit -m "refactor: unify VersionCard and GridCard with theme tokens"
```

---

### Task 13: 统一所有 Dialog 样式

**Files:**
- Modify: `Qomicex.Launcher/Views/Dialogs/InstanceSettingsDialog.axaml`
- Modify: `Qomicex.Launcher/Views/Dialogs/ConfirmDialog.axaml`
- Modify: `Qomicex.Launcher/Views/Dialogs/CreateInstanceDialog.axaml`
- Modify: `Qomicex.Launcher/Views/Dialogs/AddDirectoryDialog.axaml`
- Modify: `Qomicex.Launcher/Views/Dialogs/ManageDirectoriesDialog.axaml`
- 以及所有剩余的 Dialog (MicrosoftLogin, OfflineLogin, ExternalLogin, CrashAnalysis, RunningInstances)

**Interfaces:**
- Consumes: `Classes="DialogContainer"` Style (BaseStyles.axaml), `GlassMediumBrush`
- Produces: 所有 Dialog 统一外观

- [ ] **Step 1: 为每个 Dialog 的外层容器应用 Glass/DialogContainer 样式**

对每个 Dialog .axaml 文件：
1. 将外层 `Border` 或 `UserControl` 内的第一个容器元素添加 `Classes="DialogContainer"` 或应用毛玻璃背景
2. 确保有 `ScrollViewer` 包裹内容
3. 按钮区 `HorizontalAlignment="Right"`, `Spacing="12"`

最简单的实现方式：在每个 Dialog 的根容器上设置：
```xml
Background="{DynamicResource GlassMediumBrush}"
CornerRadius="{StaticResource RadiusXl}"
```

由于 Dialog 是作为 `UserControl` 被 Ursa DialogHost 加载的，不是通过 `Classes="DialogContainer"` Style。所以直接在每个 Dialog 的最外层 Border 上应用玻璃属性即可。

- [ ] **Step 2: 构建验证**

```bash
dotnet build Qomicex.Launcher/Qomicex.Launcher.csproj
```

- [ ] **Step 3: 提交**

```bash
git add Qomicex.Launcher/Views/Dialogs/
git commit -m "refactor: apply glass styling to all dialogs"
```

---

### Task 14: 优化 InstancesView — 骨架屏

**Files:**
- Modify: `Qomicex.Launcher/Views/InstancesView.axaml`

**Interfaces:**
- Consumes: `SkeletonPulseStartBrush`, `SkeletonPulseEndBrush`, `BgCard`, `RadiusLg`
- Produces: 骨架屏替代 ProgressRing 的加载态

- [ ] **Step 1: 在 InstancesView.axaml 中替换加载区**

将现有的 ProgressRing 加载态替换为骨架屏。在 `ScrollViewer` 中的 StackPanel 前添加：

```xml
<!-- 骨架屏加载 -->
<StackPanel
    Margin="24,10"
    IsVisible="{Binding IsLoading}"
    Spacing="12">
    <Border Height="80"
            Background="{DynamicResource BgCard}"
            CornerRadius="{StaticResource RadiusLg}">
        <Border.Transitions>
            <Transitions>
                <BrushTransition Property="Background" Duration="0:0:0.6" />
            </Transitions>
        </Border.Transitions>
        <Border.Styles>
            <Style Selector="Border">
                <Setter Property="Background" Value="{DynamicResource BgCard}" />
            </Style>
        </Border.Styles>
    </Border>
    <Border Height="80"
            Background="{DynamicResource BgCard}"
            CornerRadius="{StaticResource RadiusLg}" />
    <Border Height="80"
            Background="{DynamicResource BgCard}"
            CornerRadius="{StaticResource RadiusLg}" />
</StackPanel>
```

注意：Avalonia 中的骨架屏脉冲动画可以通过 `Animation` 或 `KeyFrame` 实现。简单方案：3 个占位卡片（纯色 `BgCard`），不做脉冲动画以降低复杂度。

- [ ] **Step 2: 移除旧的加载指示器**

删除 `Margin="0,24"` 的 ProgressRing Border 块（约第 218-228 行），只保留骨架屏。

- [ ] **Step 3: 构建验证**

```bash
dotnet build Qomicex.Launcher/Qomicex.Launcher.csproj
```

- [ ] **Step 4: 提交**

```bash
git add Qomicex.Launcher/Views/InstancesView.axaml
git commit -m "feat: add skeleton loading to InstancesView"
```

---

### Task 15: 优化 HomeView + SettingsView + AppearanceSettingsView

**Files:**
- Modify: `Qomicex.Launcher/Views/HomeView.axaml`
- Modify: `Qomicex.Launcher/Views/SettingsView.axaml`
- Modify: `Qomicex.Launcher/Views/AppearanceSettingsView.axaml`

**Interfaces:**
- Consumes: `BgCard`, `GlassLightBrush`, `GlassStrongBrush`, `RadiusLg`, `RadiusXl`
- Produces: 统一卡片样式的设置页和首页

- [ ] **Step 1: 优化 HomeView.axaml**

将快捷操作卡片和系统信息卡片的 `CornerRadius="12"` → `{StaticResource RadiusLg}`。确保所有颜色使用动态资源。

- [ ] **Step 2: 优化 SettingsView.axaml**

在设置页分类列表底部添加旧版 UI 说明文字（无实际切换功能，仅信息提示）：

```xml
<TextBlock
    Margin="12,24,0,0"
    FontSize="11"
    Foreground="{DynamicResource TextMuted}"
    Text="旧版 UI 归档于 git 分支 ui-refactor (Views.Legacy/)" />
```

- [ ] **Step 3: 优化 AppearanceSettingsView.axaml**

将设置项卡片的 `CornerRadius` 和 `Background` 统一为设计令牌。

- [ ] **Step 4: 构建验证**

```bash
dotnet build Qomicex.Launcher/Qomicex.Launcher.csproj
```

- [ ] **Step 5: 提交**

```bash
git add Qomicex.Launcher/Views/HomeView.axaml Qomicex.Launcher/Views/SettingsView.axaml Qomicex.Launcher/Views/AppearanceSettingsView.axaml
git commit -m "refactor: unify HomeView/SettingsView/AppearanceSettingsView styling"
```

---

### Task 16: 最终构建验证 + 提交

**Files:**
- 无修改

- [ ] **Step 1: 完整构建**

```bash
dotnet build Qomicex.Launcher/Qomicex.Launcher.csproj
```

Expected: Build succeeded with zero errors.

- [ ] **Step 2: 检查最终文件状态**

```bash
git status
```

确认所有变更文件都在预期范围内（无意外修改）。

- [ ] **Step 3: 最终提交（如果还有未暂存的变更）**

```bash
git add -A
git commit -m "chore: final styling adjustments and build verification"
```
