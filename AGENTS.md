# AGENTS.md - Qomicex.Avalonia

## Build & Test

```bash
dotnet build Qomicex.Avalonia.slnx
dotnet run --project Qomicex.Launcher/Qomicex.Launcher.csproj    # Run the UI
dotnet publish Qomicex.Launcher/Qomicex.Launcher.csproj -c Release -r win-x64
dotnet format --verify-no-changes                                 # Lint check
dotnet format                                                     # Apply lint fixes
```

Tests live in `Qomicex.Core/Tests/` as manual runners (not a test project). Run via:
```bash
dotnet run --project Qomicex.Core/Qomicex.Core.csproj
```
Uncomment the test method call in `Qomicex.Core/Program.cs` first.

## Project Reference Chain

```
Qomicex.Downloader          (standalone, no deps)
    ↑
Qomicex.Core                (refs Downloader)
    ↑
Qomicex.PluginSDK           (refs Core, adds Avalonia)
    ↑
Qomicex.Launcher            (WinExe, refs Core + PluginSDK)

Standalone: Qomicex.ModRecommenderModelLib (ML), Qomicex.ScaffoldingConnector
Docs:       Qomicex.Docs (docfx, sources Qomicex.Core)
```

## .csproj Quirks

| Project | ImplicitUsings | Notable |
|---------|---------------|---------|
| Core | enable | SkiaSharp, Newtonsoft.Json |
| Downloader | enable | None (pure .NET) |
| Launcher | **NOT set** | `WinExe`, `BuiltInComInteropSupport=true`, `AvaloniaUseCompiledBindingsByDefault=true`, Protobuf codegen via Grpc.Tools |
| PluginSDK | enable | Ref Avalonia |
| ModRecommenderModelLib | enable | Microsoft.ML, ML.Recommender |
| ScaffoldingConnector | enable | Empty (no package refs) |

## Namespace Convention (REQUIRED)

- **Qomicex.Core** → file-scoped: `namespace Qomicex.Core.Modules;`
- **All else** → block: `namespace Qomicex.Launcher.ViewModels { }`

## Code Style

- **Nullable**: enabled everywhere. Prefer `value is not null` over `!= null`.
- **Collections**: use `[]`, `new()`, avoid `new List<T>()`.
- **Error handling**: `Result<TValue, TError>` from `Qomicex.Core.Common` for expected failures (Railway-Oriented Programming). `Match(success:, failure:)` to consume. Do **not** use exceptions for control flow.
- **Async**: `ValueTask<T>` for sync-over-async paths; `Task<T>` for genuinely async; always pass `CancellationToken`.
- **MVVM**: `[ObservableProperty]`, `[RelayCommand]` via CommunityToolkit.Mvvm. All ViewModels are `AddSingleton` in `App.axaml.cs`. ViewLocator resolves by convention: `HomeViewModel` → `HomeView`.
- **Private fields**: `_camelCase`. Classes/methods: PascalCase. Async suffix: `Async`.

## UI Rules

- **i18n**: XAML text → `{me:L Key}`. C# → `LanguageManager.Instance["Key"]`. Keys: `Category_ElementName`. Files: `Assets/Languages/{zh-CN,en-US}.json`.
- **Theming**: Colors via `{DynamicResource BgPrimary}` etc. Defined in `Themes/{Dark,Light}/*.axaml`. App.axaml sets `RequestedThemeVariant="Dark"`.
- **Compiled bindings**: `x:DataType` required on all XAML elements.

## ProtoBuf

`Qomicex.Launcher/Protos/config.proto` → `Qomicex.Launcher.Protos` namespace. Grpc.Tools generates C# at build time. Used by `ConfigurationService` for binary config files (encryption optional).

## Docs

Docfx project at `Qomicex.Docs/`. Build: `dotnet docfx Qomicex.Docs/docfx.json` (requires docfx CLI).

## Skills

Installed: `brainstorming` (from `obra/superpowers`). Activate via the skill tool before creative work.
