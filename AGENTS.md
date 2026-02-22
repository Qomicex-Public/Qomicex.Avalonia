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
# Create temporary Program.cs in Qomicex.Core/:
# await Qomicex.Core.Tests.DebugLogAnalysisTest.AnalyzeWithDetails();
dotnet run --project Qomicex.Core/Qomicex.Core.csproj
```

## Project Structure

```
Qomicex.Core/       # Core library (file-scoped namespaces)
├── Common/         # Result types
├── Modules/        # Business logic
Qomicex.Launcher/   # Avalonia UI (block namespaces)
├── ViewModels/     # MVVM ViewModels
├── Views/          # AXAML views
├── Services/       # DI services
```

## Code Style

### C# Conventions

- **Framework**: .NET 10.0, Nullable enabled
- **Implicit Usings**: Core (enabled), Launcher (disabled)
- **Namespaces**: Core uses file-scoped (`namespace X;`), Launcher uses block (`namespace X { }`)

### Naming

| Element | Convention | Example |
|---------|------------|---------|
| Classes/Interfaces | PascalCase | `MainWindowViewModel`, `IInstaller` |
| Methods | PascalCase | `AnalyzeAsync`, `TogglePane` |
| Private fields | `_camelCase` | `_isPaneOpen`, `_pageCache` |
| Properties | PascalCase | `IsPaneOpen`, `CurrentPage` |
| Async methods | Suffix `Async` | `AnalyzeAsync` |

### Imports Order

1. System 2. Third-party 3. Project

### Types

```csharp
Dictionary<string, PageViewModelBase> _pageCache = new();
var lines = content.Split(['\r', '\n'], StringSplitOptions.None);
public ObservableCollection<NavItem> NavItems { get; } = [];
public readonly record struct LogAnalysisError { public required string Code { get; init; } }
```

### Result Type (Railway-Oriented Programming)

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
    onSuccess: r => { Console.WriteLine(r.MinecraftVersion); },
    onFailure: e => { Console.WriteLine($"[{e.Code}] {e.Message}"); }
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

## Avalonia XAML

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
| Google.Protobuf + Grpc.Tools | Protobuf |

## Localization

### Language Files

- Location: `Qomicex.Launcher/Assets/Languages/`
- Format: JSON files (`zh-CN.json`, `en-US.json`)
- Keys follow pattern: `Category_KeyName` (e.g., `Nav_Home`, `Home_Welcome`)

### Usage

```csharp
// C# code
var title = LanguageManager.Instance["App_Title"];
var greeting = string.Format(LanguageManager.Instance["Dialog_LoginSuccess"], username);

// XAML - use the L markup extension
TextBlock Text="{Binding [Nav_Home], Source={x:Static services:LanguageManager.Instance}}"
// Or use the L markup extension (requires xmlns:me="clr-namespace:Qomicex.Launcher.MarkupExtensions")
TextBlock Text="{me:L Nav_Home}"
```

### Switching Language

```csharp
LanguageManager.Instance.CurrentCulture = "en-US";
```

### Adding New Keys

1. Add key to both `zh-CN.json` and `en-US.json`
2. Use `{me:L Key}` in XAML or `LanguageManager.Instance["Key"]` in C#

## Documentation

- XML docs for public APIs (Chinese OK)
