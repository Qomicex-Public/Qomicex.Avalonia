using Qomicex.Core.Debugger.Infrastructure;
using Qomicex.Core.Debugger.Models;
using Qomicex.Core.Modules.Helpers.GameSettings;

namespace Qomicex.Core.Debugger.Commands;

internal sealed class OptionsHelperCommand : IDebugCommand
{
    public string Name => "options-helper";
    public string Description => "Inspect or update Minecraft options metadata through OptionsHelper.";
    public string Usage => "options-helper --options-json <path> --descriptions-json <path> --manifest-json <path> --game-dir <path> --game-version <version> [--language <code>] [--version-specific <true|false>] [--action <list|describe|get-current|set>] [--name <option>] [--value <value>]";

    public Task<CommandResult> ExecuteAsync(ParsedCommand command, CancellationToken cancellationToken = default)
    {
        try
        {
            var request = BuildRequest(command);
            var helper = CreateHelper(request);

            switch (request.Action)
            {
                case "list":
                    WriteList(helper, request.Language);
                    break;
                case "describe":
                    WriteDescription(helper, request);
                    break;
                case "get-current":
                    WriteCurrentValue(helper, request);
                    break;
                case "set":
                    SetValue(helper, request);
                    break;
                default:
                    return Task.FromResult(CommandResult.CommandFailure($"Unsupported action: {request.Action}{Environment.NewLine}Usage: {Usage}"));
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

    private static Request BuildRequest(ParsedCommand command)
    {
        var request = new Request
        {
            OptionsJsonPath = GetRequired(command, "options-json"),
            DescriptionsJsonPath = GetRequired(command, "descriptions-json"),
            ManifestJsonPath = GetRequired(command, "manifest-json"),
            GameDirectory = GetRequired(command, "game-dir"),
            GameVersion = GetRequired(command, "game-version"),
            Language = command.TryGetOption("language", out var language) ? language : "en-US",
            Action = command.TryGetOption("action", out var action) ? action : "list",
            VersionSpecific = command.TryGetOption("version-specific", out var versionSpecific)
                ? ParseBool(versionSpecific, "version-specific")
                : false,
            OptionName = command.TryGetOption("name", out var name) ? name : null,
            OptionValue = command.TryGetOption("value", out var value) ? value : null,
        };

        if (!File.Exists(request.OptionsJsonPath))
        {
            throw new ArgumentException($"Options JSON does not exist: {request.OptionsJsonPath}");
        }

        if (!File.Exists(request.DescriptionsJsonPath))
        {
            throw new ArgumentException($"Descriptions JSON does not exist: {request.DescriptionsJsonPath}");
        }

        if (!File.Exists(request.ManifestJsonPath))
        {
            throw new ArgumentException($"Manifest JSON does not exist: {request.ManifestJsonPath}");
        }

        if (!Directory.Exists(request.GameDirectory))
        {
            throw new ArgumentException($"Game directory does not exist: {request.GameDirectory}");
        }

        if ((request.Action is "describe" or "get-current" or "set") && string.IsNullOrWhiteSpace(request.OptionName))
        {
            throw new ArgumentException("Missing required option: --name");
        }

        if (request.Action == "set" && request.OptionValue is null)
        {
            throw new ArgumentException("Missing required option: --value");
        }

        return request;
    }

    private static OptionsHelper CreateHelper(Request request)
    {
        return new OptionsHelper(
            request.OptionsJsonPath,
            request.DescriptionsJsonPath,
            File.ReadAllText(request.ManifestJsonPath),
            request.GameDirectory,
            request.GameVersion,
            request.VersionSpecific);
    }

    private static void WriteList(OptionsHelper helper, string language)
    {
        var items = helper.GetOptionViewItems(language);
        ConsoleOutput.WriteSuccess($"Loaded {items.Count} options");
        foreach (var item in items)
        {
            ConsoleOutput.WriteLine($"{item.Name} = {item.CurrentValue}");
            ConsoleOutput.WriteLine($"  Default: {item.DefaultValue}");
            ConsoleOutput.WriteLine($"  Type: {item.ValueKind}");
            ConsoleOutput.WriteLine($"  Available: {item.IsAvailableInCurrentVersion}");
            ConsoleOutput.WriteLine($"  Description: {item.Description}");
        }
    }

    private static void WriteDescription(OptionsHelper helper, Request request)
    {
        var description = helper.GetDescription(request.OptionName!, request.Language);
        ConsoleOutput.WriteSuccess(request.OptionName!);
        ConsoleOutput.WriteLine(description);
    }

    private static void WriteCurrentValue(OptionsHelper helper, Request request)
    {
        var value = helper.GetCurrentValue(request.OptionName!);
        ConsoleOutput.WriteSuccess(request.OptionName!);
        ConsoleOutput.WriteLine(value);
    }

    private static void SetValue(OptionsHelper helper, Request request)
    {
        helper.SetOption(request.OptionName!, request.OptionValue!);
        ConsoleOutput.WriteSuccess($"Updated {request.OptionName}");
        ConsoleOutput.WriteLine($"Current value: {helper.GetCurrentValue(request.OptionName!)}");
    }

    private static string GetRequired(ParsedCommand command, string optionName)
    {
        if (!command.TryGetOption(optionName, out var value) || string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException($"Missing required option: --{optionName}");
        }

        return value;
    }

    private static bool ParseBool(string value, string optionName)
    {
        if (!bool.TryParse(value, out var parsed))
        {
            throw new ArgumentException($"Invalid value for --{optionName}. Allowed values: true, false.");
        }

        return parsed;
    }

    private sealed class Request
    {
        public required string OptionsJsonPath { get; init; }
        public required string DescriptionsJsonPath { get; init; }
        public required string ManifestJsonPath { get; init; }
        public required string GameDirectory { get; init; }
        public required string GameVersion { get; init; }
        public required string Language { get; init; }
        public required string Action { get; init; }
        public required bool VersionSpecific { get; init; }
        public string? OptionName { get; init; }
        public string? OptionValue { get; init; }
    }
}
