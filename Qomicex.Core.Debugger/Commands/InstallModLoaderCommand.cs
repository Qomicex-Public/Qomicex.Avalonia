using Qomicex.Core.Debugger.Infrastructure;
using Qomicex.Core.Debugger.Models;
using Qomicex.Core.Modules.Helpers.Installers;

namespace Qomicex.Core.Debugger.Commands;

internal sealed class InstallModLoaderCommand : IDebugCommand
{
    public string Name => "install modloader";
    public string Description => "Install a modloader into a Minecraft game directory.";
    public string Usage => "install modloader --type <fabric|quilt|forge|neoforge> --game-dir <path> --game-version <version> --version-id <id> [--loader-version <version>] [--java-path <path>] [--installer-path <path>] [--inherits-from-json <path>] [--source <official|bmclapi>]";

    public async Task<CommandResult> ExecuteAsync(ParsedCommand command, CancellationToken cancellationToken = default)
    {
        try
        {
            var request = BuildRequest(command);
            WriteSummary(request);
            return await ExecuteInstallAsync(request);
        }
        catch (ArgumentException ex)
        {
            return CommandResult.CommandFailure($"{ex.Message}{Environment.NewLine}Usage: {Usage}");
        }
        catch (Exception ex)
        {
            return CommandResult.CoreFailure(ex.Message);
        }
    }

    private static InstallRequest BuildRequest(ParsedCommand command)
    {
        var type = GetRequired(command, "type").ToLowerInvariant();
        if (type is not ("fabric" or "quilt" or "forge" or "neoforge"))
        {
            throw new ArgumentException("Invalid value for --type. Allowed values: fabric, quilt, forge, neoforge.");
        }

        var gameDir = GetRequired(command, "game-dir");
        if (!Directory.Exists(gameDir))
        {
            throw new ArgumentException($"Game directory does not exist: {gameDir}");
        }

        var request = new InstallRequest
        {
            Type = type,
            GameDir = gameDir,
            GameVersion = GetRequired(command, "game-version"),
            VersionId = GetRequired(command, "version-id"),
            SourceId = ParseSource(command.TryGetOption("source", out var source) ? source : "official"),
        };

        if (command.TryGetOption("inherits-from-json", out var inheritsPath))
        {
            if (!File.Exists(inheritsPath))
            {
                throw new ArgumentException($"inherits-from-json file does not exist: {inheritsPath}");
            }

            request.InheritsFromJson = File.ReadAllText(inheritsPath);
            request.InheritsFromJsonPath = inheritsPath;
        }

        if (request.Type is "fabric" or "quilt")
        {
            request.LoaderVersion = GetRequired(command, "loader-version");
            return request;
        }

        request.JavaPath = GetRequired(command, "java-path");
        if (!File.Exists(request.JavaPath))
        {
            throw new ArgumentException($"Java path does not exist: {request.JavaPath}");
        }

        request.InstallerPath = GetRequired(command, "installer-path");
        if (!File.Exists(request.InstallerPath))
        {
            throw new ArgumentException($"Installer path does not exist: {request.InstallerPath}");
        }

        return request;
    }

    private static void WriteSummary(InstallRequest request)
    {
        ConsoleOutput.WriteInfo("Installing modloader");
        ConsoleOutput.WriteLine($"Type: {request.Type}");
        ConsoleOutput.WriteLine($"GameDir: {request.GameDir}");
        ConsoleOutput.WriteLine($"GameVersion: {request.GameVersion}");
        ConsoleOutput.WriteLine($"VersionId: {request.VersionId}");
        ConsoleOutput.WriteLine($"Source: {(request.SourceId == (int)InstallerBase.DownloadSource.Bmclapi ? "bmclapi" : "official")}");
        ConsoleOutput.WriteLine($"InheritsFromJson: {(string.IsNullOrWhiteSpace(request.InheritsFromJsonPath) ? "none" : request.InheritsFromJsonPath)}");
        ConsoleOutput.WriteLine();
    }

    private static async Task<CommandResult> ExecuteInstallAsync(InstallRequest request)
    {
        ConsoleOutput.WriteLine("[STEP] Validating arguments");

        switch (request.Type)
        {
            case "fabric":
            {
                ConsoleOutput.WriteLine("[STEP] Building Fabric loader profile");
                var installer = new FabricInstaller(request.SourceId, request.GameDir);
                var installed = await installer.InstallFabricAsync(request.VersionId, request.LoaderVersion!, request.GameVersion, request.InheritsFromJson);
                if (!installed)
                {
                    return CommandResult.CoreFailure("Fabric installation did not complete successfully.");
                }

                ConsoleOutput.WriteSuccess("Modloader installed successfully");
                return CommandResult.Success();
            }
            case "quilt":
            {
                ConsoleOutput.WriteLine("[STEP] Building Quilt loader profile");
                var installer = new QuiltInstaller(request.SourceId, request.GameDir);
                var installed = await installer.InstallQuiltAsync(request.VersionId, request.LoaderVersion!, request.GameVersion, request.InheritsFromJson);
                if (!installed)
                {
                    return CommandResult.CoreFailure("Quilt installation did not complete successfully.");
                }

                ConsoleOutput.WriteSuccess("Modloader installed successfully");
                return CommandResult.Success();
            }
            case "forge":
            {
                ConsoleOutput.WriteLine("[STEP] Checking Forge installer inputs");
                ConsoleOutput.WriteLine("[STEP] Starting Forge install flow");
                var installer = new ForgeInstaller(request.SourceId, request.GameDir, request.GameVersion);
                await installer.InstallAsyncTask(request.VersionId, request.InheritsFromJson ?? string.Empty, request.JavaPath, request.InstallerPath, null, null);
                ConsoleOutput.WriteSuccess("Modloader installed successfully");
                return CommandResult.Success();
            }
            case "neoforge":
            {
                ConsoleOutput.WriteLine("[STEP] Checking NeoForge installer inputs");
                ConsoleOutput.WriteLine("[STEP] Starting NeoForge install flow");
                var installer = new NeoForgeInstaller(request.SourceId, request.GameDir, request.GameVersion);
                await installer.InstallAsyncTask(request.VersionId, request.InheritsFromJson ?? string.Empty, request.JavaPath, request.InstallerPath, null, null);
                ConsoleOutput.WriteSuccess("Modloader installed successfully");
                return CommandResult.Success();
            }
            default:
                throw new ArgumentException($"Unsupported modloader type: {request.Type}");
        }
    }

    private static string GetRequired(ParsedCommand command, string optionName)
    {
        if (!command.TryGetOption(optionName, out var value) || string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException($"Missing required option: --{optionName}");
        }

        return value;
    }

    private static int ParseSource(string source) => source.ToLowerInvariant() switch
    {
        "official" => (int)InstallerBase.DownloadSource.Official,
        "bmclapi" => (int)InstallerBase.DownloadSource.Bmclapi,
        _ => throw new ArgumentException("Invalid value for --source. Allowed values: official, bmclapi."),
    };

    private sealed class InstallRequest
    {
        public required string Type { get; init; }
        public required string GameDir { get; init; }
        public required string GameVersion { get; init; }
        public required string VersionId { get; init; }
        public required int SourceId { get; init; }
        public string? LoaderVersion { get; set; }
        public string? JavaPath { get; set; }
        public string? InstallerPath { get; set; }
        public string? InheritsFromJsonPath { get; set; }
        public string? InheritsFromJson { get; set; }
    }
}
