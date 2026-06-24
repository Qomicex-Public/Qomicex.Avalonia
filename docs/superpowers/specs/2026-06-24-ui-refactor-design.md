# UI 重构设计文档

> 日期: 2026-06-24 | 分支: `ui-refactor` | 方案: B (结构化重构)

---

## 目标

重构启动器 UI，实现现代化、优雅、流畅的视觉体验，同时保留旧 UI 作为备份。
核心优化方向：人机交互体验、视觉一致性、跨平台毛玻璃效果。

---

## 一、技术决策

| 决策点 | 选择 |
|--------|------|
| Semi.Avalonia | 保留，用作主题令牌基础设施和基础控件 |
| Ursa | 移除 UrsaWindow，保留 UrsaToastService |
| 窗口基类 | 标准 Avalonia `Window` + 自绘标题栏 |
| 导航模式 | 侧边栏，重构结构和交互动画 |
| 毛玻璃范围 | 侧边栏、对话框、卡片、容器面板 |
| 跨平台毛玻璃 | Windows: AcrylicBlur; macOS: Blur; Linux: 半透明回退 |
| 旧版 UI | 备份到 `Views.Legacy/` + Git 分支记录，不做运行时切换 |
| 重构方式 | 覆盖原文件 + 新增文件，保留文件名和路径，内部结构重写 |

---

## 二、文件结构变更

```
Qomicex.Launcher/
├── Views.Legacy/                  ← 新增：旧 UI 完整备份
│   └── (Views/ + Controls/ 目录树)
│
├── Views/
│   ├── MainWindow.axaml           ← 重写：标准 Window + 自绘标题栏 + ContentArea
│   ├── MainWindow.axaml.cs        ← 修改：继承 Window，平台检测毛玻璃
│   ├── HomeView.axaml             ← 优化：应用新样式令牌
│   ├── InstancesView.axaml        ← 优化：骨架屏加载 + 自适应间距
│   ├── SettingsView.axaml         ← 轻改：增加"旧版 UI"说明
│   ├── AppearanceSettingsView.axaml  ← 轻改：应用新样式
│   ├── SidebarNav.axaml           ← 新增：独立侧边栏控件
│   ├── SidebarNav.axaml.cs        ← 新增
│   ├── Dialogs/                   ← 所有 Dialog 统一 Glass 容器样式
│   └── Pages/                     ← 不改结构，样式引用更新
│
├── Controls/
│   ├── InstanceCard.axaml         ← 重构：紧凑版 + 样式提取 (397→~200行)
│   ├── ResourceCard.axaml         ← 重构：修复硬编码颜色
│   ├── VersionCard.axaml          ← 优化
│   └── GridCard.axaml             ← 优化
│
├── Styles/
│   ├── DesignTokens.axaml         ← 新增：颜色令牌/间距/字体/圆角/阴影/动画时长
│   ├── GlassStyles.axaml          ← 新增：毛玻璃效果定义
│   ├── BaseStyles.axaml           ← 新增：按钮/输入框/卡片/对话框/滚动条统一样式
│   └── NavListBoxStyles.axaml     ← 保留并增强交互反馈
│
├── Themes/
│   ├── Dark/DarkTheme.axaml       ← 保留微调
│   └── Light/LightTheme.axaml     ← 保留微调
│
├── Helpers/
│   └── GlassHelper.cs             ← 新增：平台检测 + 透明度级别选择
│
└── App.axaml                      ← 修改：更新 Style 引用链
```

**文件变更清单：**
- 新增 6 个: `SidebarNav.axaml`, `SidebarNav.axaml.cs`, `DesignTokens.axaml`, `GlassStyles.axaml`, `BaseStyles.axaml`, `GlassHelper.cs`
- 重写 2 个: `MainWindow.axaml`, `MainWindow.axaml.cs`
- 重构 4 个: `InstanceCard.axaml`, `ResourceCard.axaml`, `VersionCard.axaml`, `GridCard.axaml`
- 优化 4 个: `HomeView.axaml`, `InstancesView.axaml`, `AppearanceSettingsView.axaml`, `SettingsView.axaml`
- 删除 1 个: `Styles/Themes.axaml` (内容迁移到 DesignTokens)
- 样式增强 2 个: `NavListBoxStyles.axaml`, Dialogs 统一样式
- 备份: `Views.Legacy/` 完整目录

---

## 三、设计系统

### 3.1 毛玻璃体系

| 层级 | 暗色透明度 | 亮色透明度 | 模糊强度 | 用途 |
|------|-----------|-----------|---------|------|
| GlassStrong | #B3121214 | #B3FFFFFF | 高 | 侧边栏 |
| GlassMedium | #991A1A1C | #99F5F5F5 | 中 | 对话框 |
| GlassLight | #660D0D0F | #66FFFFFF | 低 | 卡片 |
| GlassHover | #801A1A1C | #80F5F5F5 | 中 | 卡片 Hover |

### 3.2 Reveal 光标跟随交互

WinUI 2 风格，卡片/按钮通过 `PointerMoved` 计算相对位置驱动阴影偏移：

```
光标在区域左上 → BoxShadow 偏移偏右下
光标在区域中心 → BoxShadow 居中扩散
光标在区域右下 → BoxShadow 偏移偏左上
光标离开     → BoxShadow 归零 (200ms 过渡)
```

实现：`PointerMoved` 事件 → 计算 (dx, dy) 相对中心偏移 → `BoxShadow.OffsetX = dx * 0.05`, `OffsetY = dy * 0.05` → `BoxShadowsTransition(200ms)` 平滑。

### 3.3 交互反馈体系

| 交互点 | 视觉反馈 | 时长 | 缓动 |
|--------|---------|------|------|
| 按钮 Hover | 背景色亮 10% | 150ms | - |
| 按钮 Press | scale(0.96) | 100ms | - |
| 卡片 Hover | 阴影增强 + Reveal 偏移 | 200ms | - |
| 卡片 Press | scale(0.98) | 100ms | - |
| 导航项 Hover | 指示条滑入 + 背景 AccentLowBrush | 150ms | - |
| 导航项 Select | 指示条停留 + 文字加粗 + AccentBrush | 200ms | - |
| 对话框打开 | scale(0.92→1) + 透明度 | 250ms | CubicEaseOut |
| 页面切换 | CrossFade (保留现有) | 300ms | QuarticEaseOut |
| 侧边栏折叠 | Width 动画 | 300ms | CubicEaseOut |
| 加载态 | 骨架屏脉冲 | 循环 | - |
| 空状态 | 图标 + 引导文案 | 静态 | - |

### 3.4 颜色令牌结构

在 Semi 令牌基础上扩展：

```xml
<!-- 自定义令牌 (DesignTokens.axaml) -->
GlassBackground / GlassBorderBrush       ← 毛玻璃
CardBackground / CardHoverBackground    ← 卡片
ShadowCard / ShadowCardHover            ← 卡片阴影
RevealOffsetX / RevealOffsetY           ← Reveal 偏移
AccentHoverBrush                        ← 强调色 hover
FocusOutlineBrush                       ← 焦点指示环
GlassOverlay / TextOnImage              ← 截图叠加
GlassGradientStart / GlassGradientEnd   ← 渐变停止点
SkeletonPulseStart / SkeletonPulseEnd   ← 骨架屏动画色
```

### 3.5 骨骼屏加载

实例列表/资源列表加载时替代 ProgressRing：
- 3 个占位卡片，带脉冲动画（背景色在 SkeletonPulseStart/End 之间交替）
- 每个占位卡片包含占位图块 + 文字行块
- 避免闪烁的 ProgressRing 破坏视觉统一性

---

## 四、主窗口架构

```
Window (标准 Avalonia, TransparencyLevelHint=平台检测)
├── Grid (RowDefinitions="Auto,*")
│   ├── [Row 0] TitleBar (自绘, Height=36)
│   │   ├── 整行可拖拽 (PointerPressed → Window.DragMove)
│   │   ├── 左: Logo图标(16x16) + 应用名 TextBlock
│   │   └── 右: 最小化/最大化/关闭 按钮 (FluentIcons)
│   │
│   └── [Row 1] Grid (ColumnDefinitions="Auto,*")
│       ├── [Col 0] SidebarNav (自定义控件)
│       │   ├── 折叠按钮 (Always visible, ☰/✕ 图标切换)
│       │   ├── ListBox (Classes="Nav", 垂直导航项)
│       │   │   ├── 展开: Icon(20px) + Text
│       │   │   └── 折叠: Icon(20px) only + ToolTip
│       │   └── 用户卡片 (头像36px + 用户名 + 在线指示器)
│       │
│       └── [Col 1] ContentArea
│           ├── Margin: 展开=32, 折叠=24, 根据窗口宽度自适应
│           └── TransitioningContentControl (CrossFade 300ms)
```

### 侧边栏尺寸

| 状态 | 宽度 | 导航项布局 | 用户卡片 |
|------|------|-----------|---------|
| 展开 | 260px | Icon + Text, 左对齐 | 完整显示 |
| 折叠 | 64px | Icon only, 居中 | 仅头像 |

### SidebarNav 控件 API

| 属性 | 类型 | 说明 |
|------|------|------|
| IsExpanded | bool | 展开/折叠状态 |
| NavItems | ObservableCollection | 导航项列表 |
| SelectedItem | object | 当前选中项 |
| TogglePaneCommand | ICommand | 折叠切换命令 |

### 标题栏要点

- 全窗口可拖拽，但仅在标题栏区域响应 `DragMove()`
- 按钮宽度 46px，Hover 时背景 `BgCardHover`
- 关闭按钮 Hover 时背景 `ErrorBrush`
- 背景跟随 `GlassStrong`

---

## 五、卡片体系

### 5.1 InstanceCard 精简

397 行 → 约 200 行。结构拆分为控件定义 + 独立样式文件：

```
InstanceCard.axaml (控件定义 ~150行)
└── Border (GlassLight 毛玻璃容器, CornerRadius=12)
    └── Grid (5列: Icon, Info, Status, Actions, Menu)
        ├── [Col0] 图标区 48x48 + Pin 角标
        ├── [Col1] 信息区 标题(15px Bold) + Tags(WrapPanel)
        ├── [Col2] 状态区 运行时长 / 游戏时长(history图标)
        ├── [Col3] 操作区 设置(icon) + 启动/停止按钮
        └── [Col4] 更多菜单 MenuFlyout

InstanceCard.axaml (样式部分迁移到 BaseStyles.axaml)
```

样式交互：
- Hover: Reveal 阴影跟随 + 边框 `BorderHover` + 设置按钮渐显(Opacity 0→1)
- Press: scale(0.98)
- 启动按钮: Hover 背景 `AccentHoverBrush`, Press scale(0.95)
- 停止按钮: Hover 背景 `ErrorHoverBrush`, Press scale(0.95)
- MenuFlyout: CornerRadius=10, Padding=4, MenuItem CornerRadius=6

### 5.2 ResourceCard 颜色修复

硬编码颜色 → 动态资源：
- `#CC1a1a2e` → `{DynamicResource GlassOverlay}`
- `#CCFFFFFF` → `{DynamicResource TextOnImage}`
- 渐变停止点 → `{DynamicResource GlassGradientStart/End}` (ThemeDictionary 配置)

### 5.3 卡片交互规范

| 卡片 | Hover(200ms) | Press(100ms) |
|------|-------------|--------------|
| InstanceCard | Reveal阴影 + BorderHover | scale(0.98) |
| ResourceCard | Reveal阴影 + BorderHover | scale(0.97) |
| VersionCard | BgCardHover + 选中图标微动 | - |
| GridCard | Reveal阴影 | scale(0.98) |

---

## 六、对话框统一规范

不创建 Dialog 基类控件，通过 Style 统一所有 Dialog：

```xml
<Style Selector="Border.DialogContainer">
    <Setter Property="Background" Value="{DynamicResource GlassMedium}"/>
    <Setter Property="CornerRadius" Value="16"/>
    <Setter Property="BoxShadow" Value="{DynamicResource ShadowXl}"/>
    <Setter Property="MaxWidth" Value="560"/>
    <!-- MaxHeight 通过代码设置: dialog.Loaded += (s,e) => dialog.MaxHeight = parent.Bounds.Height * 0.8 -->
</Style>
```

**所有 Dialog 结构模板：**
```
Border (Classes="DialogContainer")
├── ScrollViewer
│   └── StackPanel
│       ├── 标题区 (TextBlock FontWeight=Bold)
│       ├── 内容区 (表单控件)
│       └── 按钮区 (确认/取消, HorizontalAlignment=Right, Spacing=12)
```

**受影响 Dialog 文件：**
- `AddDirectoryDialog.axaml`, `ConfirmDialog.axaml`, `CrashAnalysisDialog.axaml`
- `CreateInstanceDialog.axaml`, `ExternalLoginDialog.axaml`, `InstanceSettingsDialog.axaml`
- `ManageDirectoriesDialog.axaml`, `MicrosoftLoginDialog.axaml`, `OfflineLoginDialog.axaml`
- `RunningInstancesDialog.axaml`

---

## 七、样式引用链

```
App.axaml
├── Application.Styles
│   ├── semi:SemiTheme (保留)
│   ├── semi:SemiPopupAnimations (保留, 用于 ComboBox/Popup 动画)
│   ├── StyleInclude → Styles/DesignTokens.axaml     ← 新增
│   ├── StyleInclude → Styles/GlassStyles.axaml       ← 新增
│   ├── StyleInclude → Styles/BaseStyles.axaml        ← 新增
│   └── StyleInclude → Styles/NavListBoxStyles.axaml  ← 保留
│
└── Application.Resources
    └── ResourceDictionary
        └── ThemeDictionaries
            ├── Light → LightTheme.axaml (保留微调)
            └── Dark  → DarkTheme.axaml  (保留微调)
```

移除项：
- `StyleInclude → Styles/Themes.axaml` (迁移到 DesignTokens)
- `u-semi:SemiTheme` (移除 Ursa 主题)
- `semi:SemiPopupAnimations` 可能不需要（如果不用 Semi Popup）

---

## 八、跨平台毛玻璃实现

```csharp
// Helpers/GlassHelper.cs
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
        return [WindowTransparencyLevel.Transparent]; // Linux 回退
    }
}
```

毛玻璃容器在 Linux 上的回退方案：
- GlassStrong → `#D8121214` (不透明暗色)
- GlassMedium → `#EA1A1A1C` (近不透明)
- GlassLight → `#F50D0D0F` (近不透明)
- 视觉效果：深色不透明背景 + 微弱边框替代模糊

---

## 九、人机交互重点

1. **Reveal 阴影跟随** — 卡片和按钮 Hover 时光标位置驱动阴影偏移
2. **骨架屏加载** — 替代 ProgressRing，减少视觉闪烁
3. **焦点可见性** — 所有可交互元素有 FocusOutline，Tab 键导航顺序合理
4. **空状态引导** — 无数据时显示图标 + 引导文案 + 操作按钮
5. **操作反馈即时** — 按钮 Press scale 动画即时响应，不等后端
6. **过渡平滑** — 所有状态切换有动画，无突兀闪现
7. **Tooltip 补充** — 折叠态导航项有 ToolTip 显示文字，图标按钮有 ToolTip
8. **错误友好提示** — 错误 Border 有图标 + 红色边框，不阻塞操作

---

## 十、实施顺序

1. 建立 `ui-refactor` 分支，备份旧 UI 到 `Views.Legacy/`
2. 创建 `DesignTokens.axaml` + `GlassStyles.axaml` + `BaseStyles.axaml`
3. 创建 `GlassHelper.cs` 跨平台检测
4. 重构 `MainWindow.axaml` + `MainWindow.axaml.cs` (Window + 自绘标题栏 + 内容区)
5. 创建 `SidebarNav.axaml` 独立控件
6. 更新 `App.axaml` 样式引用链
7. 重构卡片控件 (InstanceCard → ResourceCard → VersionCard → GridCard)
8. 统一 Dialog 样式
9. 优化页面视图 (InstancesView → HomeView → SettingsView)
10. 构建测试 + 本地运行验证
11. 提交到 `ui-refactor` 分支
