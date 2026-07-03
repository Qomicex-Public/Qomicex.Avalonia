using Qomicex.Core.Debugger.Infrastructure;
using Qomicex.Core.Debugger.Models;
using Qomicex.Core.Modules.Helpers;

namespace Qomicex.Core.Debugger.Commands;

internal sealed class GameVersionCommand : IDebugCommand
{
    public string Name => "game-version";
    public string Description => "Read the vanilla Minecraft version for a given version name.";
    public string Usage => "game-version <version> <game-dir>";

    public Task<CommandResult> ExecuteAsync(ParsedCommand command, CancellationToken cancellationToken = default)
    {
        var args = command.CommandSegments.Skip(1).Concat(command.Positionals).ToList();

        if (args.Count < 2)
        {
            return Task.FromResult(CommandResult.CommandFailure("Usage: game-version <version> <game-dir>"));
        }

        var versionName = args[0];
        var gameDir = args[1];

        if (!Directory.Exists(gameDir))
        {
            return Task.FromResult(CommandResult.CommandFailure($"Game directory not found: {gameDir}"));
        }

        var helper = new GeneralHelper();
        var version = helper.GetVanillaVersion(versionName, gameDir);

        ConsoleOutput.WriteSuccess($"Vanilla version: {version}");
        return Task.FromResult(CommandResult.Success());
    }
}
