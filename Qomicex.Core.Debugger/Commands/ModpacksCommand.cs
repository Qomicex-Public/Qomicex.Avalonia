using Qomicex.Core.Debugger.Infrastructure;
using Qomicex.Core.Debugger.Models;
using Qomicex.Core.Modules.Helpers.Installers.Modpacks;

namespace Qomicex.Core.Debugger.Commands;

internal sealed class ModpacksCommand : IDebugCommand
{
    public string Name => "modpacks";

    public string Description => "Test modpack installers (CurseForge / Modrinth): extract info and/or release overrides.";

    public string Usage => "modpacks --type <curseforge|modrinth> --file <modpack-path> --game-dir <path> --version-id <id> [--action <info|release|all>]";

    public Task<CommandResult> ExecuteAsync(ParsedCommand command, CancellationToken cancellationToken = default)
    {
        try
        {
            var request = BuildRequest(command);
            return ExecuteAsync(request);
        }
        catch (ArgumentException ex)
        {
            return Task.FromResult(CommandResult.CommandFailure($"{ex.Message}{Environment.NewLine}Usage: {Usage}"));
        }
        catch (Exception ex)
        {
            return Task.FromResult(CommandResult.CoreFailure(ex.Message));
        }
    }

    private static ModpackRequest BuildRequest(ParsedCommand command)
    {
        var type = GetRequired(command, "type").ToLowerInvariant();
        if (type is not ("curseforge" or "modrinth"))
            throw new ArgumentException("Invalid value for --type. Allowed values: curseforge, modrinth.");

        var gameDir = GetRequired(command, "game-dir");
        if (!Directory.Exists(gameDir))
            throw new ArgumentException($"Game directory does not exist: {gameDir}");

        var modpackPath = GetRequired(command, "file");
        if (!File.Exists(modpackPath))
            throw new ArgumentException($"Modpack file does not exist: {modpackPath}");

        var versionId = GetRequired(command, "version-id");

        if (!command.TryGetOption("action", out var action))
            action = "all";

        if (action is not ("info" or "release" or "all"))
            throw new ArgumentException("Invalid value for --action. Allowed values: info, release, all.");

        return new ModpackRequest
        {
            Type = type,
            GameDir = gameDir,
            ModpackPath = modpackPath,
            VersionId = versionId,
            Action = action,
        };
    }

    private static async Task<CommandResult> ExecuteAsync(ModpackRequest request)
    {
        if (request.Action is "info" or "all")
        {
            await PrintModpackInfo(request);
        }

        if (request.Action is "release" or "all")
        {
            await ReleaseModpackFiles(request);
        }

        ConsoleOutput.WriteSuccess("Done.");
        return CommandResult.Success();
    }

    private static Task PrintModpackInfo(ModpackRequest request)
    {
        ConsoleOutput.WriteInfo($"Reading modpack info from: {request.ModpackPath}");

        if (request.Type == "modrinth")
        {
            var modrinth = new global::Qomicex.Core.Modules.Helpers.Installers.Modpacks.Modrinth(
                request.GameDir, versionIsolation: true, request.ModpackPath);

            var info = modrinth.GetModpackInfo(request.VersionId).Result;

            ConsoleOutput.WriteLine($"  Name:           {info.Name}");
            ConsoleOutput.WriteLine($"  Description:    {info.Description}");
            ConsoleOutput.WriteLine($"  Version:        {info.Version}");
            ConsoleOutput.WriteLine($"  GameVersion:    {info.GameVersion}");
            ConsoleOutput.WriteLine($"  ModLoader:      {info.ModLoader}");
            ConsoleOutput.WriteLine($"  LoaderVersion:  {info.ModLoaderVersion}");
            ConsoleOutput.WriteLine($"  Files count:    {info.Files.Count}");
            foreach (var f in info.Files)
            {
                ConsoleOutput.WriteLine($"    [{f.Path}] sha1={f.Hash}  size={f.Size}  url={f.Url}");
            }
        }
        else
        {
            var curseForge = new CurseForge(request.GameDir, versionIsolation: true, request.ModpackPath);
            var info = curseForge.GetModpackInfo().Result;

            ConsoleOutput.WriteLine($"  Name:           {info.Name}");
            ConsoleOutput.WriteLine($"  Version:        {info.Version}");
            ConsoleOutput.WriteLine($"  GameVersion:    {info.GameVersion}");
            ConsoleOutput.WriteLine($"  ModLoader:      {info.ModLoader}");
            ConsoleOutput.WriteLine($"  LoaderVersion:  {info.ModLoaderVersion}");
            ConsoleOutput.WriteLine($"  Files count:    {info.Files.Count}");
            foreach (var f in info.Files)
            {
                ConsoleOutput.WriteLine($"    ProjectId={f.ProjectId}  FileId={f.FileId}");
            }
        }

        return Task.CompletedTask;
    }

    private static Task ReleaseModpackFiles(ModpackRequest request)
    {
        ConsoleOutput.WriteInfo($"Releasing override files to version: {request.VersionId}");

        if (request.Type == "modrinth")
        {
            var modrinth = new global::Qomicex.Core.Modules.Helpers.Installers.Modpacks.Modrinth(
                request.GameDir, versionIsolation: true, request.ModpackPath);
            modrinth.ReleaseFiles(request.VersionId).Wait();
        }
        else
        {
            var curseForge = new CurseForge(request.GameDir, versionIsolation: true, request.ModpackPath);
            curseForge.ReleaseFiles(request.VersionId).Wait();
        }

        ConsoleOutput.WriteSuccess($"Files released to {request.GameDir}");
        return Task.CompletedTask;
    }

    private static string GetRequired(ParsedCommand command, string optionName)
    {
        if (!command.TryGetOption(optionName, out var value) || string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"Missing required option: --{optionName}");

        return value;
    }

    private sealed class ModpackRequest
    {
        public required string Type { get; init; }
        public required string GameDir { get; init; }
        public required string ModpackPath { get; init; }
        public required string VersionId { get; init; }
        public required string Action { get; init; }
    }
}
