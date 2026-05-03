# AGENTS.md - Qomicex.Avalonia

## Build Commands

```bash
# Build entire solution
dotnet build Qomicex.Avalonia.slnx

# Restore dependencies
dotnet restore

# Build and run Launcher in dev
dotnet run --project Qomicex.Launcher/Qomicex.Launcher.csproj

# Publish for release
dotnet publish Qomicex.Launcher/Qomicex.Launcher.csproj -c Release -r win-x64
```

## Lint/Format Commands

```bash
# Verify format (dry run)
dotnet format --verify-no-changes

# Apply format fixes
dotnet format
```

## Test Commands

Tests in `Qomicex.Core/Tests/` are regular C# files (not a test project).
Uncomment the test method call in Program.cs and run:

```bash
dotnet run --project Qomicex.Core/Qomicex.Core.csproj
```

## Project Structure

```
Qomicex.Avalonia/
├── Qomicex.Core/              # Core library - file-scoped namespaces
│   ├── Common/               # Result<T,E>, shared models
│   ├── Modules/              # Business logic
│   ├── Tests/                # Manual test runners
│   └── Resources/             # Embedded resources
├── Qomicex.Launcher/         # Avalonia UI - BLOCK namespaces
│   ├── ViewModels/           # MVVM ViewModels
│   ├── Views/                # AXAML views
│   ├── Services/              # DI services
│   ├── Models/               # Data models
│   └── Controls/Converters/Animations/Behaviors/
├── Qomicex.Downloader/        # Download engine
├── Qomicex.PluginSDK/        # Plugin interfaces
├── Qomicex.ModRecommenderModelLib/  # ML model
└── Qomicex.ScaffoldingConnector/    # Connector module
```

## Code Style

### Namespace Convention (REQUIRED)

| Project | Namespace Style | Example |
|---------|---------------|---------|
| Qomicex.Core | File-scoped | `namespace Qomicex.Core.Modules;` |
| Qomicex.Launcher | Block | `namespace Qomicex.Launcher.ViewModels { }` |
| All others | Block | Same as Launcher |

### C# Conventions

- **Framework**: .NET 10.0, Nullable enabled
- **ImplicitUsings**: Varies per project (check .csproj)
- **Imports Order**: System → Third-party → Project (alphabetical within groups)
- **Collections**: Use collection expressions `[]`, `new()`, avoid `new List<T>()`
- **Pattern Matching**: Prefer `value is not null` over `value != null`
- **Nullability**: Use `?` consistently, avoid `#nullable disable`

### Type Selection

| Type | Use When |
|------|----------|
| `record` | Reference type with value equality (inheritance possible) |
| `readonly record struct` | Immutable value type, small (< 4 fields) |
| `record struct` | Mutable value type, performance-critical |
| `class` | Reference type with identity/mutation |

### Naming Conventions

| Element | Convention | Example |
|---------|------------|---------|
| Classes/Interfaces | PascalCase | `MainWindowViewModel`, `IInstaller` |
| Methods | PascalCase | `AnalyzeAsync`, `TogglePane` |
| Private fields | `_camelCase` | `_isPaneOpen`, `_pageCache` |
| Properties | PascalCase | `IsPaneOpen`, `CurrentPage` |
| Async methods | Suffix `Async` | `AnalyzeAsync` |
| ViewModels/Views | Suffix `ViewModel`/`View` | `HomeViewModel`, `HomeView` |
| XAML elements | PascalCase | `MainWindow`, `HomeView` |
| Resource keys | PascalCase | `Nav_Home`, `Home_Welcome` |

### Error Handling - Railway-Oriented Programming

Use `Result<T, TError>` from `Qomicex.Core.Common` for expected failures:

```csharp
public async Task<Result<LogAnalysisResult, LogAnalysisError>> AnalyzeAsync(string path)
{
    try
    {
        var content = await File.ReadAllTextAsync(path);
        return Result<LogAnalysisResult, LogAnalysisError>.Success(result);
    }
    catch (Exception ex)
    {
        return Result<LogAnalysisResult, LogAnalysisError>.Failure(
            new LogAnalysisError { Code = "FILE_READ_ERROR", Message = ex.Message });
    }
}

// Usage
result.Match(success: r => ..., failure: e => ...);
```

**Do NOT** use exceptions for control flow. Only use for truly exceptional cases.

### Async/Await Patterns

```csharp
// Prefer ValueTask for sync-over-async orsync-over-sync paths
public ValueTask<Result<T, E>> ProcessAsync() => ...;

// Use Task for genuinely async operations
public async Task<Result<T, E>> FetchAsync(CancellationToken ct) => ...;

// Always pass CancellationToken to cancelable operations
public async Task<Result<T, E>> LongOperationAsync(CancellationToken ct = default)
```

### MVVM (CommunityToolkit.Mvvm)

```csharp
public partial class HomeViewModel : ViewModelBase
{
    [ObservableProperty] private bool _isPaneOpen = true;
    [ObservableProperty] private NavItem? _selectedNavItem;

    [RelayCommand]
    private void TogglePane() => IsPaneOpen = !IsPaneOpen;

    partial void OnSelectedNavItemChanged(NavItem? value)
    {
        if (value is not null)
            Navigate(value.Tag);
    }
}
```

## UI Development Rules (REQUIRED)

### I18n and Theme Support

**ALL new UI text and colors MUST support i18n and theming:**

| Requirement | How |
|------------|-----|
| Text content | Use `{me:L Key}` in XAML, `LanguageManager.Instance["Key"]` in C# |
| Colors | Use `{DynamicResource BgPrimary}`, never hardcoded hex |
| Theming | Define colors in Themes/*.xaml, reference via DynamicResource |

### Localization Keys

```json
// zh-CN.json / en-US.json
{
  "Nav_Home": "首页 / Home",
  "Home_Welcome": "欢迎 / Welcome"
}
```

Pattern: `Category_ElementName` (e.g., `Nav_Home`, `Settings_SaveButton`)

### Avalonia XAML Template

```xml
<UserControl x:Class="Qomicex.Launcher.Views.HomeView"
             xmlns="https://github.com/avaloniaui"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:vm="clr-namespace:Qomicex.Launcher.ViewModels"
             xmlns:me="clr-namespace:Qomicex.Launcher.MarkupExtensions"
             x:DataType="vm:HomeViewModel">
    <StackPanel>
        <TextBlock Text="{me:L Nav_Home}" />
        <Border Background="{DynamicResource BgPrimary}" />
    </StackPanel>
</UserControl>
```

- Use `x:DataType` for compiled bindings (REQUIRED)
- Use `x:Name` in PascalCase
- Use `{DynamicResource}` for theme colors
- Use `{me:L}` for localization

## Dependencies

| Package | Version | Purpose |
|---------|---------|---------|
| Avalonia | 11.3.12 | UI framework |
| CommunityToolkit.Mvvm | 8.4.0 | MVVM |
| FluentIcons.Avalonia | 2.0.319 | Icons |
| Semi.Avalonia | 11.3.7.3 | Theme |
| Irihi.Ursa | 1.15.0 | Additional controls |
| Newtonsoft.Json | 13.0.5-beta1 | JSON (Core) |
| Microsoft.Extensions.DependencyInjection | 10.0.3 | DI |
| Google.Protobuf | 3.33.5 | Protobuf |
