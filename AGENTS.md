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

## Lint/Format Commands

```bash
# Format code (dry run)
dotnet format --verify-no-changes

# Format code (apply fixes)
dotnet format

# Format specific project
dotnet format Qomicex.Core/Qomicex.Core.csproj
dotnet format Qomicex.Launcher/Qomicex.Launcher.csproj
```

## Test Commands

```bash
# Note: Tests are in Qomicex.Core/Tests/ folder as regular C# files
# NOT a test project - run directly via:

# Run test method directly (add Program.cs entry point temporarily)
dotnet run --project Qomicex.Core/Qomicex.Core.csproj
```

## Project Structure

- **Qomicex.Core** - Core library with Minecraft launcher logic (file-scoped namespaces preferred)
- **Qomicex.Launcher** - Avalonia UI application (block namespaces)
- **Qomicex.Downloader** - Download utilities
- **Qomicex.ScaffoldingConnector** - Scaffolding connector

## Code Style Guidelines

### C# Conventions

- **Target Framework**: .NET 10.0
- **Nullable**: Enabled (`<Nullable>enable</Nullable>`)
- **Implicit Usings**: Enabled in Core, disabled in Launcher
- **Namespaces**: 
  - Core: Prefer file-scoped (`namespace X;`), older files may use block
  - Launcher: Always use block namespaces (`namespace X { }`)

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
- Register ViewModels as singletons in DI container

### Type Guidelines

- Always use explicit types over `var` when type isn't obvious
- Use nullable reference types properly (`string?`, `NavItem?`)
- Use C# 12+ collection expressions: `[]` instead of `new List<T>()`
- Use pattern matching and switch expressions
- Use `record struct` for value types (see Result types)
- Use `required` keyword for init-only properties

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

// Use Result<T> types for Railway-Oriented Programming (Core project)
return Result<string>.Success(value);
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

## Localization

- Use `LanguageManager` for runtime localization
- Keys are defined in `Assets/I18n/*.axaml` files
- Access via markup extension: `{m:L KeyName}`

## Dependencies

Key packages:
- Avalonia 11.3.11 (UI framework)
- CommunityToolkit.Mvvm 8.4.0 (MVVM support)
- FluentIcons.Avalonia 2.0.317 (Icons)
- Semi.Avalonia 11.3.7.2 / Irihi.Ursa 1.15.0 (Themes)
- Newtonsoft.Json 13.0.4 (JSON)
- Microsoft.Extensions.DependencyInjection 10.0.3 (DI)
- Google.Protobuf 3.29.3 + Grpc.Tools 2.69.0 (Protobuf)
