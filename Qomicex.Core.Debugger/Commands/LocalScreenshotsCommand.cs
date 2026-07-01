using Qomicex.Core.Debugger.Infrastructure;
using Qomicex.Core.Debugger.Models;
using Qomicex.Core.Modules.Helpers.Resources.Expansion.Local;

namespace Qomicex.Core.Debugger.Commands;

internal sealed class LocalScreenshotsCommand : IDebugCommand
{
    public string Name => "local-screenshots";
    public string Description => "Scan local screenshots and display metadata.";
    public string Usage => "local-screenshots --gameDir <path> --version <mc-version> [--versionSegmented]";

    public Task<CommandResult> ExecuteAsync(ParsedCommand command, CancellationToken cancellationToken = default)
    {
        try
        {
            var gameDir = GetRequired(command, "gameDir");
            var version = GetRequired(command, "version");
            var versionSegmented = command.TryGetOption("versionSegmented", out _);

            if (!Directory.Exists(gameDir))
                return Task.FromResult(CommandResult.CommandFailure($"Game directory not found: {gameDir}"));

            var screenshots = new Screenshots(gameDir, version, versionSegmented, "");
            var result = screenshots.GetScreenshotList();

            ConsoleOutput.WriteSuccess($"Found {result.Count} screenshot(s)");
            ConsoleOutput.WriteLine();

            foreach (var screenshot in result)
            {
                ConsoleOutput.WriteLine($"  FileName   : {screenshot.FileName}");
                ConsoleOutput.WriteLine($"  CreatedAt  : {screenshot.CreatedAt:yyyy-MM-dd HH:mm:ss}");
                ConsoleOutput.WriteLine($"  FileSize   : {screenshot.FileSize:N0} bytes");
                ConsoleOutput.WriteLine($"  FilePath   : {screenshot.FilePath}");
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
