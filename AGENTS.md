# Repository Notes

- Target `net10.0` across all projects; use a .NET 10 SDK/runtime for any build or run command.
- There is no solution file and no test project in this repo. Work at the project level with `dotnet build <project>.csproj` and `dotnet run --project Qomicex.Launcher/Qomicex.Launcher.csproj`.
- The practical app entrypoint is `Qomicex.Launcher/Program.cs`; DI is assembled in `Qomicex.Launcher/App.axaml.cs`.

# Project Boundaries

- `Qomicex.Launcher/` is the Avalonia desktop app and the main integration point.
- `Qomicex.Core/` holds shared launcher logic and embedded resources; it references `Qomicex.Downloader/`.
- `Qomicex.PluginSDK/` contains plugin-facing contracts used by the launcher plugin loader.
- `Qomicex.ModRecommenderModelLib/` is a separate DI-based library and is not wired into launcher startup by default.
- `Qomicex.Docs/` is a DocFX site for `Qomicex.Core` API/docs, built independently from the app.

# Commands

- Build launcher: `dotnet build Qomicex.Launcher/Qomicex.Launcher.csproj`
- Build a library: `dotnet build Qomicex.Core/Qomicex.Core.csproj`
- Run launcher: `dotnet run --project Qomicex.Launcher/Qomicex.Launcher.csproj`
- Build docs: run `docfx build` in `Qomicex.Docs`
- Serve docs: run `docfx docfx.json --serve` in `Qomicex.Docs`

# Repo-Specific Gotchas

- Launcher config and plugin data are stored under `AppContext.BaseDirectory/QML/...`, not `%AppData%`. `ConfigurationService` writes `.qmcx` files to `QML/Config`, and `PluginService` loads plugins from `QML/Plugins`.
- `Qomicex.Launcher` generates code from `Protos/config.proto` via `Grpc.Tools`; avoid editing generated protobuf outputs manually.
- `Qomicex.Core/Resources/Resources.Designer.cs` is generated from `Resources.resx`; update the `.resx`, not the designer file.
- In launcher startup, many view models and stateful services are intentionally registered as singletons in `App.axaml.cs`; changing lifetimes can break shared UI state.
- File/folder pickers are expected to go through `IFileSelectionService` so they resolve the current Avalonia `TopLevel` correctly.
