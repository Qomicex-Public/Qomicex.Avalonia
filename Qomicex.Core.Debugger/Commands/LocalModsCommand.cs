using Qomicex.Core.Debugger.Infrastructure;
using Qomicex.Core.Debugger.Models;
using Qomicex.Core.Modules.Helpers.Resources.Expansion.Local;

namespace Qomicex.Core.Debugger.Commands;

internal sealed class LocalModsCommand : IDebugCommand
{
    public string Name => "local-mods";
    public string Description => "Scan local mod files and display metadata.";
    public string Usage => "local-mods --gameDir <path> --version <mc-version> [--versionSegmented] [--apiKey <key>]";

    public async Task<CommandResult> ExecuteAsync(ParsedCommand command, CancellationToken cancellationToken = default)
    {
        try
        {
            var gameDir = GetRequired(command, "gameDir");
            var version = GetRequired(command, "version");
            var versionSegmented = command.TryGetOption("versionSegmented", out _);
            var apiKey = command.TryGetOption("apiKey", out var key) ? key : "";

            if (!Directory.Exists(gameDir))
            {
                return CommandResult.CommandFailure($"Game directory not found: {gameDir}");
            }

            var mods = new Mods(gameDir, version, versionSegmented, apiKey);
            var result = await mods.GetModList();

            ConsoleOutput.WriteSuccess($"Found {result.Count} mod(s)");
            ConsoleOutput.WriteLine();

            foreach (var mod in result)
            {
                ConsoleOutput.WriteLine($"  Name       : {mod.Name}");
                ConsoleOutput.WriteLine($"  Version    : {mod.Version}");
                ConsoleOutput.WriteLine($"  Authors    : {string.Join(", ", mod.Authors ?? Array.Empty<string>())}");
                ConsoleOutput.WriteLine($"  Description: {mod.Description}");
                ConsoleOutput.WriteLine($"  Icon       : {(string.IsNullOrEmpty(mod.Icon) ? "(none)" : $"{mod.Icon.Length} chars base64")}");
                ConsoleOutput.WriteLine($"  FilePath   : {mod.FilePath}");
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
        {
            throw new ArgumentException($"Missing required option: --{optionName}");
        }

        return value;
    }
}
