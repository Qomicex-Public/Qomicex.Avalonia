# AGENTS.md - Qomicex.Avalonia

## Build Commands

```bash
# Build entire solution
dotnet build Qomicex.Avalonia.slnx

# Build specific project
dotnet build Qomicex.Core/Qomicex.Core.csproj
dotnet build Qomicex.Launcher/Qomicex.Launcher.csproj

# Restore dependencies
dotnet restore

# Pack NuGet package (Core only)
dotnet pack Qomicex.Core/Qomicex.Core.csproj --configuration Release

# Run launcher
dotnet run --project Qomicex.Launcher/Qomicex.Launcher.csproj
```

## Test Commands

```bash
# Run all tests (when test project exists)
dotnet test

# Run specific test class
dotnet test --filter "FullyQualifiedName~DebugLogAnalysisTest"

# Run specific test method
dotnet test --filter "FullyQualifiedName~AnalyzeWithDetails"

# Run with verbosity
dotnet test --verbosity normal
```

## Project Structure

- **Qomicex.Core** - Core library with Minecraft launcher logic
- **Qomicex.Launcher** - Avalonia UI application
- **Qomicex.Downloader** - Download utilities
- **Qomicex.ScaffoldingConnector** - Scaffolding connector

## Code Style Guidelines

### C# Conventions

- **Target Framework**: .NET 10.0
- **Nullable**: Enabled (`<Nullable>enable</Nullable>`)
- **Implicit Usings**: Enabled in Core, disabled in Launcher
- **File-scoped namespaces**: Not used - use traditional block namespaces

### Naming Conventions

- **Classes/Interfaces**: PascalCase (`MainWindowViewModel`, `IInstaller`)
- **Methods**: PascalCase (`AnalyzeAsync`, `TogglePane`)
- **Private fields**: `_camelCase` with underscore prefix (`_isPaneOpen`, `_pageCache`)
- **Properties**: PascalCase (`IsPaneOpen`, `CurrentPage`)
- **Constants**: PascalCase
- **Async methods**: Suffix with `Async` (`AnalyzeAsync`, `ReadAllTextAsync`)

### Imports Organization

```csharp
// 1. System namespaces
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

// 2. Third-party libraries
using Avalonia;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using Newtonsoft.Json;

// 3. Project namespaces
using Qomicex.Core.Modules.Helpers;
using Qomicex.Launcher.ViewModels;
```

### MVVM Pattern (Launcher)

- ViewModels inherit from `ObservableObject` or use `[ObservableProperty]`/`[RelayCommand]` attributes
- Views are in `Views/` folder with `.axaml` and `.axaml.cs` files
- ViewModels are in `ViewModels/` folder
- Use compiled bindings: `x:DataType="vm:MainWindowViewModel"`
- ViewLocator maps ViewModel -> View by name convention

### Type Guidelines

- Always use explicit types over `var` when type isn't obvious
- Use nullable reference types properly (`string?`, `NavItem?`)
- Use C# 12+ collection expressions: `[]` instead of `new List<T>()`
- Use pattern matching and switch expressions

### Error Handling

```csharp
// Use null checks with pattern matching
if (value is not null && !string.IsNullOrWhiteSpace(value.Tag))

// Prefer early returns
try
{
    var content = await File.ReadAllTextAsync(filePath);
    return AnalyzeContent(content, filePath);
}
catch (Exception ex)
{
    // Handle or log
    throw;
}
```

### Documentation

- Use XML doc comments for public APIs:
```csharp
/// <summary>
/// 崩溃报告分析器
/// 解析 crash-reports/*.txt 文件格式
/// </summary>
public class CrashReportAnalyzer
```
- Add inline comments in Chinese for business logic

## Avalonia XAML Guidelines

- Use compiled bindings: `x:DataType` attribute
- Organize xmlns declarations: Avalonia, x, vm, views, ic (FluentIcons)
- Name elements with PascalCase: `x:Name="SideBar"`
- Use DynamicResource for theming: `{DynamicResource BgPrimary}`
- Prefer custom MarkupExtensions for localization: `{m:L App_Title}`

## Testing

- Tests are in `[Project]/Tests/` folder
- Use descriptive Chinese comments for test purpose
- Tests use static methods (current pattern in DebugLogAnalysisTest)

## Localization

- Use `LanguageManager` for runtime localization
- Keys are defined in `Assets/I18n/*.axaml` files
- Access via markup extension: `{m:L KeyName}`

## Dependencies

Key packages:
- Avalonia 11.3.11 (UI framework)
- CommunityToolkit.Mvvm 8.4.0 (MVVM support)
- FluentIcons.Avalonia 2.0.317 (Icons)
- Semi.Avalonia 11.3.7.2 (Theme)
- Newtonsoft.Json 13.0.4 (JSON)
