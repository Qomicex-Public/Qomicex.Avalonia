using Qomicex.Core.Debugger.Infrastructure;
using Qomicex.Core.Debugger.Models;
using Qomicex.Core.Modules.Helpers.Resources.Expansion.Local;

namespace Qomicex.Core.Debugger.Commands;

internal sealed class LocalSavesCommand : IDebugCommand
{
    public string Name => "local-saves";
    public string Description => "Scan local save files and display metadata.";
    public string Usage => "local-saves --gameDir <path> --version <mc-version> [--versionSegmented]";

    public Task<CommandResult> ExecuteAsync(ParsedCommand command, CancellationToken cancellationToken = default)
    {
        try
        {
            var gameDir = GetRequired(command, "gameDir");
            var version = GetRequired(command, "version");
            var versionSegmented = command.TryGetOption("versionSegmented", out _);

            if (!Directory.Exists(gameDir))
                return Task.FromResult(CommandResult.CommandFailure($"Game directory not found: {gameDir}"));

            var saves = new Saves(gameDir, version, versionSegmented, "");
            var result = saves.GetSaveList();

            ConsoleOutput.WriteSuccess($"Found {result.Count} save(s)");
            ConsoleOutput.WriteLine();

            foreach (var save in result)
            {
                ConsoleOutput.WriteLine($"  Name       : {save.Name}");
                ConsoleOutput.WriteLine($"  LastPlayed : {(save.LastPlayed > 0 ? DateTimeOffset.FromUnixTimeMilliseconds(save.LastPlayed).ToString("yyyy-MM-dd HH:mm:ss") : "(unknown)")}");
                ConsoleOutput.WriteLine($"  Icon       : {(string.IsNullOrEmpty(save.Icon) ? "(none)" : $"{save.Icon.Length} chars base64")}");
                ConsoleOutput.WriteLine($"  FilePath   : {save.FilePath}");
                ConsoleOutput.WriteLine(new string('-', 60));
            }

            return Task.FromResult(CommandResult.Success());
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

    private static string GetRequired(ParsedCommand command, string optionName)
    {
        if (!command.TryGetOption(optionName, out var value) || string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"Missing required option: --{optionName}");

        return value;
    }
}
