using Qomicex.Core.Debugger.Infrastructure;
using Qomicex.Core.Debugger.Models;
using Qomicex.Core.Modules.Helpers.Resources.Expansion.Local;

namespace Qomicex.Core.Debugger.Commands;

internal sealed class LocalShadersCommand : IDebugCommand
{
    public string Name => "local-shaders";
    public string Description => "Scan local shader packs and display metadata.";
    public string Usage => "local-shaders --gameDir <path> --version <mc-version> [--versionSegmented] [--apiKey <key>]";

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

            var shaders = new Shaders(gameDir, version, versionSegmented, apiKey);
            var result = await shaders.GetShaderList();

            ConsoleOutput.WriteSuccess($"Found {result.Count} shader(s)");
            ConsoleOutput.WriteLine();

            foreach (var shader in result)
            {
                ConsoleOutput.WriteLine($"  Name       : {shader.Name}");
                ConsoleOutput.WriteLine($"  Version    : {shader.Version}");
                ConsoleOutput.WriteLine($"  Description: {shader.Description}");
                ConsoleOutput.WriteLine($"  CurseForge : {shader.CurseForgeId}");
                ConsoleOutput.WriteLine($"  Modrinth   : {shader.ModrinthId}");
                ConsoleOutput.WriteLine($"  FilePath   : {shader.FilePath}");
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
