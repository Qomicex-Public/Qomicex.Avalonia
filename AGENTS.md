# AGENTS.md - Qomicex.Avalonia

## Build Commands

```bash
dotnet build Qomicex.Avalonia.slnx
dotnet restore
dotnet publish Qomicex.Launcher/Qomicex.Launcher.csproj -c Release -r win-x64
dotnet run --project Qomicex.Launcher/Qomicex.Launcher.csproj
```

## Lint/Format Commands

```bash
dotnet format --verify-no-changes  # dry run
dotnet format                       # apply fixes
```

## Test Commands

Tests in `Qomicex.Core/Tests/` are regular C# files (not a test project).

```bash
# Run a single test method (edit Program.cs in Qomicex.Core/ temporarily):
# await Qomicex.Core.Tests.DebugLogAnalysisTest.AnalyzeWithDetails();
dotnet run --project Qomicex.Core/Qomicex.Core.csproj

# Or use dotnet test if you convert to a test project later
```

## Project Structure

```
Qomicex.Core/              # Core library (file-scoped namespaces)
├── Common/                # Result types, shared models
├── Modules/               # Business logic (Installers, Helpers, Resources)
Qomicex.Launcher/          # Avalonia UI (block namespaces)
├── ViewModels/            # MVVM ViewModels
├── Views/                 # AXAML views
├── Services/              # DI services
├── Assets/Languages/      # i18n JSON files
Qomicex.PluginSDK/         # Plugin interfaces
```

## Code Style

### C# Conventions

- **Framework**: .NET 10.0, Nullable enabled
- **Implicit Usings**: Core (enabled), Launcher (disabled)
- **Namespaces**: Core uses file-scoped (`namespace X;`), Launcher uses block (`namespace X { }`)

### Naming Conventions

| Element | Convention | Example |
|---------|------------|---------|
| Classes/Interfaces | PascalCase | `MainWindowViewModel`, `IInstaller` |
| Methods | PascalCase | `AnalyzeAsync`, `TogglePane` |
| Private fields | `_camelCase` | `_isPaneOpen`, `_pageCache` |
| Properties | PascalCase | `IsPaneOpen`, `CurrentPage` |
| Async methods | Suffix `Async` | `AnalyzeAsync` |
| XAML files | PascalCase | `MainWindow.axaml`, `HomeView.axaml` |
| ViewModels | Suffix `ViewModel` | `HomeViewModel`, `SettingsViewModel` |
| Views | Suffix `View` | `HomeView`, `SettingsView` |

### Imports Order

1. System 2. Third-party 3. Project

### Types & Patterns

```csharp
// Collections - use collection expressions
Dictionary<string, PageViewModelBase> _pageCache = new();
List<string> items = [];
ObservableCollection<NavItem> NavItems { get; } = [];

// String splitting
var lines = content.Split(['\r', '\n'], StringSplitOptions.None);

// Records for immutable data
public readonly record struct LogAnalysisError { public required string Code { get; init; } }

// Pattern matching
if (value is not null && !string.IsNullOrWhiteSpace(value.Tag))
    Navigate(value.Tag);
```

### Error Handling - Railway-Oriented Programming

Use `Result<T, TError>` for explicit error handling:

```csharp
// Returning
public async Task<Result<LogAnalysisResult, LogAnalysisError>> AnalyzeAsync(string filePath)
{
    try
    {
        var content = await File.ReadAllTextAsync(filePath);
        return Result<LogAnalysisResult, LogAnalysisError>.Success(result);
    }
    catch (Exception ex)
    {
        return Result<LogAnalysisResult, LogAnalysisError>.Failure(new LogAnalysisError
        {
            Code = "FILE_READ_ERROR",
            Message = $"读取文件失败: {ex.Message}"
        });
    }
}

// Consuming
result.Match(
    onSuccess: r => Console.WriteLine(r.MinecraftVersion),
    onFailure: e => Console.WriteLine($"[{e.Code}] {e.Message}")
);
```

### MVVM (Launcher)

```csharp
public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty] private bool _isPaneOpen = true;
    [ObservableProperty] private NavItem? _selectedNavItem;

    [RelayCommand]
    private void TogglePane() => IsPaneOpen = !IsPaneOpen;

    partial void OnSelectedNavItemChanged(NavItem? value)
    {
        if (value is not null && !string.IsNullOrWhiteSpace(value.Tag))
            Navigate(value.Tag);
    }
}
```

### Dependency Injection (App.axaml.cs)

```csharp
var services = new ServiceCollection();
services.AddSingleton<IToastService, UrsaToastService>();
services.AddSingleton<MainWindowViewModel>();
Services = services.BuildServiceProvider();
```

## UI Development Rules

### I18n and Theme Support (REQUIRED)

**All new pages, views, and components MUST support internationalization and theming:**

1. **Text Content**: Always use localization keys, never hardcoded strings
   - XAML: `{me:L Key_Name}` or `{Binding [Key_Name], Source={x:Static services:LanguageManager.Instance}}`
   - C#: `LanguageManager.Instance["Key_Name"]`

2. **Colors**: Use dynamic resources for theme support
   - XAML: `{DynamicResource BgPrimary}`, `{DynamicResource TextPrimary}`
   - Avoid hardcoded colors like `#FFFFFF` or `White`

3. **Adding New Pages/Views**:
   - Add localization keys to both `zh-CN.json` and `en-US.json`
   - Use `{DynamicResource}` for all colors/brushes
   - Test with both light and dark themes

4. **Localization Keys Pattern**: `Category_ElementName` (e.g., `Nav_Home`, `Home_WelcomeMessage`)

### Avalonia XAML

```xml
<UserControl x:Class="Qomicex.Launcher.Views.HomeView"
             xmlns="https://github.com/avaloniaui"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:vm="clr-namespace:Qomicex.Launcher.ViewModels"
             xmlns:me="clr-namespace:Qomicex.Launcher.MarkupExtensions"
             x:DataType="vm:HomeViewModel">
    <ListBox x:Name="ModList" />
    <Border Background="{DynamicResource BgPrimary}" />
    <TextBlock Text="{me:L Nav_Home}" />
</UserControl>
```

- `x:DataType` for compiled bindings, `x:Name` in PascalCase
- `{DynamicResource}` for theming, `{me:L}` for localization

## Dependencies

| Package | Purpose |
|---------|---------|
| Avalonia 11.3.11 | UI framework |
| CommunityToolkit.Mvvm 8.4.0 | MVVM |
| FluentIcons.Avalonia 2.0.317 | Icons |
| Semi.Avalonia / Irihi.Ursa 1.15.0 | Themes |
| Newtonsoft.Json 13.0.5 | JSON |
| Microsoft.Extensions.DependencyInjection 10.0.3 | DI |

## Localization

### Language Files
- Location: `Qomicex.Launcher/Assets/Languages/`
- Format: JSON (`zh-CN.json`, `en-US.json`)
- Keys: `Category_KeyName`

### Usage

```csharp
// C#
var title = LanguageManager.Instance["App_Title"];
var greeting = string.Format(LanguageManager.Instance["Dialog_LoginSuccess"], username);

// XAML
<TextBlock Text="{me:L Nav_Home}" />
```

### Switching Language
```csharp
LanguageManager.Instance.CurrentCulture = "en-US";
```

## Documentation

- XML docs for public APIs (Chinese OK)
