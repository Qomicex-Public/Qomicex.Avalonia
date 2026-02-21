# AGENTS.md - Qomicex.Avalonia

## Build Commands

```bash
dotnet build Qomicex.Avalonia.slnx
dotnet restore
dotnet pack Qomicex.Core/Qomicex.Core.csproj --configuration Release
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
Qomicex.Core/           # Core library (file-scoped namespaces)
├── Common/             # Result types
├── Modules/Helpers/    # Business logic
├── Tests/              # Manual test files
Qomicex.Launcher/       # Avalonia UI (block namespaces)
├── ViewModels/         # MVVM ViewModels
├── Views/              # AXAML views
├── Services/           # DI services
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

```csharp
// 1. System
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
// 2. Third-party
using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
// 3. Project
using Qomicex.Core.Modules.Helpers;
using Qomicex.Launcher.ViewModels;
```

### Types

```csharp
// Explicit type when not obvious
Dictionary<string, PageViewModelBase> _pageCache = new();
// var when type obvious
var lines = content.Split(['\r', '\n'], StringSplitOptions.None);
// C# 12+ collection expressions
public ObservableCollection<NavItem> NavItems { get; } = [];
// Pattern matching
if (value is not null && !string.IsNullOrWhiteSpace(value.Tag))
// Record struct with required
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

// Consuming with Match
result.Match<Unit>(
    onSuccess: r => { Console.WriteLine(r.MinecraftVersion); return Unit.Value; },
    onFailure: e => { Console.WriteLine($"[{e.Code}] {e.Message}"); return Unit.Value; }
);

// Early return on failure
if (crashInfo.IsFailure) return Result<LogAnalysisResult, LogAnalysisError>.Failure(crashInfo.Error);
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
             x:DataType="vm:HomeViewModel">
    <ListBox x:Name="ModList" />
    <Border Background="{DynamicResource BgPrimary}" />
    <TextBlock Text="{m:L Nav_Home}" />
</UserControl>
```

- `x:DataType` for compiled bindings
- xmlns order: Avalonia, x, vm, views, ic (FluentIcons)
- PascalCase for `x:Name`
- `{DynamicResource}` for theming, `{m:L}` for localization

## Documentation

- XML docs for public APIs (Chinese OK)
- Inline comments in Chinese for business logic

## Dependencies

| Package | Version | Purpose |
|---------|---------|---------|
| Avalonia | 11.3.11 | UI framework |
| CommunityToolkit.Mvvm | 8.4.0 | MVVM |
| FluentIcons.Avalonia | 2.0.317 | Icons |
| Semi.Avalonia / Irihi.Ursa | 1.15.0 | Themes |
| Newtonsoft.Json | 13.0.5 | JSON |
| Microsoft.Extensions.DependencyInjection | 10.0.3 | DI |
| Google.Protobuf + Grpc.Tools | 3.29.3 / 2.69.0 | Protobuf |

## Localization

- Keys in `Assets/I18n/*.axaml`
- Access: `LanguageManager.Instance[Key]` or `{m:L KeyName}`
