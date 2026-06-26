using Qomicex.Core.Debugger.Infrastructure;
using Qomicex.Core.Debugger.Models;
using Qomicex.Core.Modules.Helpers;

namespace Qomicex.Core.Debugger.Commands;

internal sealed class JavaSearchCommand : IDebugCommand
{
    public string Name => "java-search";
    public string Description => "Search available Java runtimes.";
    public string Usage => "java-search [--mode <quick|deep|custom>] [--game-dir <path>] [--root <path>] [--include-jre <true|false>] [--include-jdk <true|false>] [--max-depth <int>] [--max-results <int>]";

    public Task<CommandResult> ExecuteAsync(ParsedCommand command, CancellationToken cancellationToken = default)
    {
        try
        {
            var options = BuildOptions(command);
            var results = JavaHelper.SearchJava(options);

            ConsoleOutput.WriteSuccess("Java search completed");
            ConsoleOutput.WriteLine($"Mode: {options.Mode.ToString().ToLowerInvariant()}");
            ConsoleOutput.WriteLine($"Results: {results.Count}");
            ConsoleOutput.WriteLine();

            for (var index = 0; index < results.Count; index++)
            {
                var result = results[index];
                ConsoleOutput.WriteLine($"{index + 1}. {result.Name}");
                ConsoleOutput.WriteLine($"   Path: {result.Path}");
                ConsoleOutput.WriteLine($"   Version: {result.Version}");
                ConsoleOutput.WriteLine($"   Type: {result.Type}");
                ConsoleOutput.WriteLine($"   State: {result.State}");
                ConsoleOutput.WriteLine($"   Source: {result.DiscoveredBy}");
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

    private static JavaHelper.JavaSearchOptions BuildOptions(ParsedCommand command)
    {
        var options = new JavaHelper.JavaSearchOptions();

        if (command.TryGetOption("mode", out var modeValue))
        {
            options.Mode = modeValue.ToLowerInvariant() switch
            {
                "quick" => JavaHelper.JavaSearchMode.Quick,
                "deep" => JavaHelper.JavaSearchMode.Deep,
                "custom" => JavaHelper.JavaSearchMode.Custom,
                _ => throw new ArgumentException("Invalid value for --mode. Allowed values: quick, deep, custom."),
            };
        }

        if (command.TryGetOption("game-dir", out var gameDir))
        {
            options.GameDir = gameDir;
        }

        if (command.TryGetOption("root", out var root))
        {
            options.CustomRootPath = root;
        }

        if (command.TryGetOption("include-jre", out var includeJre))
        {
            options.IncludeJRE = ParseBool(includeJre, "include-jre");
        }

        if (command.TryGetOption("include-jdk", out var includeJdk))
        {
            options.IncludeJDK = ParseBool(includeJdk, "include-jdk");
        }

        if (command.TryGetOption("max-depth", out var maxDepth))
        {
            options.MaxDepth = ParseInt(maxDepth, "max-depth");
        }

        if (command.TryGetOption("max-results", out var maxResults))
        {
            options.MaxResults = ParseInt(maxResults, "max-results");
        }

        if (options.Mode == JavaHelper.JavaSearchMode.Custom && string.IsNullOrWhiteSpace(options.CustomRootPath))
        {
            throw new ArgumentException("Missing required option: --root for custom mode.");
        }

        return options;
    }

    private static bool ParseBool(string value, string optionName)
    {
        if (!bool.TryParse(value, out var parsed))
        {
            throw new ArgumentException($"Invalid value for --{optionName}. Allowed values: true, false.");
        }

        return parsed;
    }

    private static int ParseInt(string value, string optionName)
    {
        if (!int.TryParse(value, out var parsed))
        {
            throw new ArgumentException($"Invalid value for --{optionName}. Expected integer.");
        }

        return parsed;
    }
}
