using Qomicex.Core.Debugger.Commands;
using Qomicex.Core.Debugger.Models;

namespace Qomicex.Core.Debugger.Infrastructure;

internal sealed class CommandRouter(IEnumerable<IDebugCommand> commands)
{
    private readonly Dictionary<string, IDebugCommand> _commands = commands.ToDictionary(
        command => command.Name,
        StringComparer.OrdinalIgnoreCase);

    public IReadOnlyCollection<IDebugCommand> Commands => _commands.Values;

    public async Task<CommandResult> ExecuteAsync(string[] args, CancellationToken cancellationToken = default)
    {
        try
        {
            var parsed = ArgumentParser.Parse(args);
            if (parsed.CommandSegments.Count == 0)
            {
                return CommandResult.CommandFailure("No command provided. Use 'help' to list commands.");
            }

            if (IsHelpCommand(parsed))
            {
                return ExecuteHelp(parsed);
            }

            var key = ResolveCommandKey(parsed.CommandSegments);
            if (key is null || !_commands.TryGetValue(key, out var command))
            {
                return CommandResult.CommandFailure($"Unknown command: {string.Join(' ', parsed.CommandSegments)}");
            }

            return await command.ExecuteAsync(parsed, cancellationToken);
        }
        catch (ArgumentException ex)
        {
            return CommandResult.CommandFailure(ex.Message);
        }
        catch (Exception ex)
        {
            return CommandResult.UnexpectedFailure($"Unexpected error: {ex.Message}");
        }
    }

    private static bool IsHelpCommand(ParsedCommand parsed) =>
        parsed.CommandSegments.Count > 0 &&
        parsed.CommandSegments[0].Equals("help", StringComparison.OrdinalIgnoreCase);

    private CommandResult ExecuteHelp(ParsedCommand parsed)
    {
        if (parsed.CommandSegments.Count == 1)
        {
            ConsoleOutput.WriteInfo("Available commands:");
            foreach (var registeredCommand in _commands.Values.OrderBy(command => command.Name, StringComparer.OrdinalIgnoreCase))
            {
                ConsoleOutput.WriteLine($"  {registeredCommand.Name} - {registeredCommand.Description}");
            }

            ConsoleOutput.WriteLine("  help - Show help for commands");
            ConsoleOutput.WriteLine("  clear - Clear the screen (REPL only)");
            ConsoleOutput.WriteLine("  exit - Exit interactive mode (REPL only)");
            return CommandResult.Success();
        }

        var targetName = string.Join(' ', parsed.CommandSegments.Skip(1));
        if (!_commands.TryGetValue(targetName, out var command))
        {
            return CommandResult.CommandFailure($"Unknown command for help: {targetName}");
        }

        ConsoleOutput.WriteInfo(command.Name);
        ConsoleOutput.WriteLine(command.Description);
        ConsoleOutput.WriteLine($"Usage: {command.Usage}");
        return CommandResult.Success();
    }

    private string? ResolveCommandKey(IReadOnlyList<string> commandSegments)
    {
        for (var length = Math.Min(2, commandSegments.Count); length >= 1; length--)
        {
            var candidate = string.Join(' ', commandSegments.Take(length));
            if (_commands.ContainsKey(candidate))
            {
                return candidate;
            }
        }

        return null;
    }
}
