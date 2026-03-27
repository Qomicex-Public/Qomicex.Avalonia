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
```

## Project Structure

```
Qomicex.Core/              # Core library (file-scoped namespaces)
├── Common/                # Result types, shared models
├── Modules/               # Business logic (Installers, Helpers, Resources)
├── Tests/                 # Manual test files (not xUnit/NUnit)
├── Resources/             # Embedded resources (JARs, JSON, resx)
Qomicex.Launcher/          # Avalonia UI (block namespaces)
├── ViewModels/            # MVVM ViewModels
├── Views/                 # AXAML views
├── Services/              # DI services
├── Models/                # Data models
├── Controls/Converters/Animations/Behaviors/Helpers/
├── Interfaces/MarkupExtensions/Styles/Themes/
├── Protos/Assets/Languages/  # i18n, Protobuf
Qomicex.Downloader/        # Download engine (block namespaces)
Qomicex.PluginSDK/         # Plugin interfaces & manager (block namespaces)
Qomicex.ModRecommenderModelLib/  # ML recommendation model
Qomicex.ScaffoldingConnector/    # Scaffolding/connector module
```

## Code Style

### C# Conventions

- **Framework**: .NET 10.0, Nullable enabled, ImplicitUsings varies per project
- **Namespaces**: Core uses file-scoped (`namespace X;`), all other projects use block (`namespace X { }`)
- **Imports order**: System → Third-party → Project
- **Collections**: Use collection expressions (`[]`, `new()`)
- **Records**: Use `readonly record struct` for immutable data
- **Pattern matching**: Preferred over `is`/`as` casts (`value is not null`)

### Naming Conventions

| Element | Convention | Example |
|---------|------------|---------|
| Classes/Interfaces | PascalCase | `MainWindowViewModel`, `IInstaller` |
| Methods | PascalCase | `AnalyzeAsync`, `TogglePane` |
| Private fields | `_camelCase` | `_isPaneOpen`, `_pageCache` |
| Properties | PascalCase | `IsPaneOpen`, `CurrentPage` |
| Async methods | Suffix `Async` | `AnalyzeAsync` |
| ViewModels/Views | Suffix `ViewModel`/`View` | `HomeViewModel`, `HomeView` |

### Error Handling - Railway-Oriented Programming

Use `Result<T, TError>` (`Qomicex.Core.Common`) for explicit error handling instead of exceptions for expected failures:

```csharp
public async Task<Result<LogAnalysisResult, LogAnalysisError>> AnalyzeAsync(string filePath)
{
    try
    {
        var content = await File.ReadAllTextAsync(filePath);
        return Result<LogAnalysisResult, LogAnalysisError>.Success(result);
    }
    catch (Exception ex)
    {
        return Result<LogAnalysisResult, LogAnalysisError>.Failure(
            new LogAnalysisError { Code = "FILE_READ_ERROR", Message = ex.Message });
    }
}

result.Match(onSuccess: r => ..., onFailure: e => ...);
```

### MVVM (Launcher - CommunityToolkit.Mvvm)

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

## UI Development Rules

### I18n and Theme Support (REQUIRED)

**All new pages, views, and components MUST support internationalization and theming:**

- **Text Content**: Always use localization keys, never hardcoded strings
  - XAML: `{me:L Key_Name}` or `{Binding [Key_Name], Source={x:Static services:LanguageManager.Instance}}`
  - C#: `LanguageManager.Instance["Key_Name"]`
- **Colors**: Use `{DynamicResource BgPrimary}` etc. for theme support. Avoid hardcoded colors.
- **Adding New Pages**: Add keys to both `zh-CN.json` and `en-US.json`
- **Keys Pattern**: `Category_ElementName` (e.g., `Nav_Home`, `Home_WelcomeMessage`)

### Avalonia XAML

```xml
<UserControl x:Class="Qomicex.Launcher.Views.HomeView"
             xmlns="https://github.com/avaloniaui"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:vm="clr-namespace:Qomicex.Launcher.ViewModels"
             xmlns:me="clr-namespace:Qomicex.Launcher.MarkupExtensions"
             x:DataType="vm:HomeViewModel">
    <TextBlock Text="{me:L Nav_Home}" />
    <Border Background="{DynamicResource BgPrimary}" />
</UserControl>
```

- `x:DataType` for compiled bindings, `x:Name` in PascalCase
- `{DynamicResource}` for theming, `{me:L}` for localization

## Dependencies

| Package | Purpose |
|---------|---------|
| Avalonia 11.3.12 | UI framework |
| CommunityToolkit.Mvvm 8.4.0 | MVVM (source generators) |
| FluentIcons.Avalonia 2.0.319 | Icons |
| Semi.Avalonia 11.3.7.3 / Irihi.Ursa 1.15.0 | Themes |
| Newtonsoft.Json 13.0.5-beta1 | JSON (Core) |
| Microsoft.Extensions.DependencyInjection 10.0.3 | DI |
| Google.Protobuf 3.33.5 | Protobuf serialization |
