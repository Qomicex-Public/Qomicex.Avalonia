using Qomicex.Core.Debugger.Infrastructure;
using Qomicex.Core.Debugger.Models;
using Qomicex.Core.Modules.Helpers.Resources.Expansion.Local;

namespace Qomicex.Core.Debugger.Commands;

internal sealed class LocalResourcepacksCommand : IDebugCommand
{
    public string Name => "local-resourcepacks";
    public string Description => "Scan local resource packs and display metadata.";
    public string Usage => "local-resourcepacks --gameDir <path> --version <mc-version> [--versionSegmented] [--apiKey <key>]";

    public async Task<CommandResult> ExecuteAsync(ParsedCommand command, CancellationToken cancellationToken = default)
    {
        try
        {
            var gameDir = GetRequired(command, "gameDir");
            var version = GetRequired(command, "version");
            var versionSegmented = command.TryGetOption("versionSegmented", out _);
            var apiKey = command.TryGetOption("apiKey", out var key) ? key : "";

            if (!Directory.Exists(gameDir))
                return CommandResult.CommandFailure($"Game directory not found: {gameDir}");

            var resourcepacks = new Resourcepack(gameDir, version, versionSegmented, apiKey);
            var result = await resourcepacks.GetResourcePackList();

            ConsoleOutput.WriteSuccess($"Found {result.Count} resource pack(s)");
            ConsoleOutput.WriteLine();

            foreach (var pack in result)
            {
                ConsoleOutput.WriteLine($"  Name       : {pack.Name}");
                ConsoleOutput.WriteLine($"  Version    : {pack.Version}");
                ConsoleOutput.WriteLine($"  Description: {pack.Description}");
                ConsoleOutput.WriteLine($"  PackFormat : {pack.PackFormat}");
                ConsoleOutput.WriteLine($"  IsDirectory: {pack.IsDirectory}");
                ConsoleOutput.WriteLine($"  Icon       : {(string.IsNullOrEmpty(pack.Icon) ? "(none)" : $"{pack.Icon.Length} chars base64")}");
                ConsoleOutput.WriteLine($"  CurseForge : {pack.CurseForgeId}");
                ConsoleOutput.WriteLine($"  Modrinth   : {pack.ModrinthId}");
                ConsoleOutput.WriteLine($"  FilePath   : {pack.FilePath}");
                ConsoleOutput.WriteLine(new string('-', 60));
            }

            return CommandResult.Success();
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

    private static string GetRequired(ParsedCommand command, string optionName)
    {
        if (!command.TryGetOption(optionName, out var value) || string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"Missing required option: --{optionName}");

        return value;
    }
}
