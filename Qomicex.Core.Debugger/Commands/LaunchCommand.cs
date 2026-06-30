using Qomicex.Core.Debugger.Infrastructure;
using Qomicex.Core.Debugger.Models;
using static Qomicex.Core.DataModules.DataDetails;

namespace Qomicex.Core.Debugger.Commands;

internal sealed class LaunchCommand : IDebugCommand
{
    public string Name => "launch";

    public string Description => "Build Minecraft launch parameters (dry-run) and extract natives.";

    public string Usage => "launch params --gameDir <path> --version <version> --javaPath <path> [--javaVersionId <int>] [--maxMemory <mb>] [--accountName <name>] [--uuid <uuid>] [--accessToken <token>] [--divideVersion]\n" +
                           "launch unzip-natives --gameDir <path> --version <version>";

    public async Task<CommandResult> ExecuteAsync(ParsedCommand command, CancellationToken cancellationToken = default)
    {
        try
        {
            if (command.Positionals.Count == 0)
            {
                return CommandResult.CommandFailure($"Missing subcommand. Usage:{Environment.NewLine}{Usage}");
            }

            var subCommand = command.Positionals[0].ToLowerInvariant();

            return subCommand switch
            {
                "params" => await BuildParamsAsync(command),
                "unzip-natives" => await UnzipNativesAsync(command),
                _ => CommandResult.CommandFailure($"Unknown subcommand: {subCommand}. Available: params, unzip-natives")
            };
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

    private static Task<CommandResult> BuildParamsAsync(ParsedCommand command)
    {
        var gameDir = GetRequired(command, "gameDir");
        var version = GetRequired(command, "version");
        var javaPath = GetRequired(command, "javaPath");
        var javaVersionId = command.TryGetOption("javaVersionId", out var jv) && int.TryParse(jv, out var vid) ? vid : 17;
        var maxMemory = command.TryGetOption("maxMemory", out var mm) && int.TryParse(mm, out var mb) ? mb : 4096;
        var accountName = command.TryGetOption("accountName", out var an) ? an : "Player";
        var uuid = command.TryGetOption("uuid", out var uid) ? uid : "00000000-0000-0000-0000-000000000000";
        var accessToken = command.TryGetOption("accessToken", out var at) ? at : "0";
        var divideVersion = command.TryGetOption("divideVersion", out _);

        if (!Directory.Exists(gameDir))
        {
            return Task.FromResult(CommandResult.CommandFailure($"Game directory not found: {gameDir}"));
        }

        var versionJsonPath = Path.Combine(gameDir, "versions", version, $"{version}.json");
        if (!File.Exists(versionJsonPath))
        {
            return Task.FromResult(CommandResult.CommandFailure($"Version JSON not found: {versionJsonPath}"));
        }

        var launcher = new Core.Modules.Launcher.Launcher();
        var param = new Core.Modules.Launcher.Launcher.LauncherParam
        {
            GameDir = gameDir,
            Version = version,
            LauncherName = "Qomicex",
            MaxMemory = maxMemory.ToString(),
            DevideVersion = divideVersion,
            Java = new Java
            {
                Path = javaPath,
                VersionID = javaVersionId
            },
            Account = new Account
            {
                Name = accountName,
                Uuid = uuid,
                AccessToken = accessToken,
                LoginMethod = accessToken == "0" ? "Legacy" : "Microsoft"
            }
        };

        try
        {
            var paramString = launcher.SelectParam(param, "Qomicex");
            ConsoleOutput.WriteSuccess("Launch parameters built successfully");
            ConsoleOutput.WriteLine();
            ConsoleOutput.WriteLine($"Java: {javaPath}");
            ConsoleOutput.WriteLine($"Max Memory: {maxMemory} MB");
            ConsoleOutput.WriteLine($"Version: {version}");
            ConsoleOutput.WriteLine($"GameDir: {gameDir}");
            ConsoleOutput.WriteLine($"Account: {accountName}");
            ConsoleOutput.WriteLine(new string('-', 60));
            ConsoleOutput.WriteLine("Arguments:");
            ConsoleOutput.WriteLine(paramString);
            return Task.FromResult(CommandResult.Success());
        }
        catch (FileNotFoundException ex)
        {
            return Task.FromResult(CommandResult.CommandFailure(ex.Message));
        }
    }

    private static Task<CommandResult> UnzipNativesAsync(ParsedCommand command)
    {
        var gameDir = GetRequired(command, "gameDir");
        var version = GetRequired(command, "version");

        var versionPath = Path.Combine(gameDir, "versions", version);
        var jsonPath = Path.Combine(versionPath, $"{version}.json");

        if (!File.Exists(jsonPath))
        {
            return Task.FromResult(CommandResult.CommandFailure($"Version JSON not found: {jsonPath}"));
        }

        var launcher = new Core.Modules.Launcher.Launcher();
        var result = launcher.UnzipNatives(jsonPath, gameDir, versionPath);

        if (result)
        {
            var nativesDir = Path.Combine(versionPath, $"{version}-natives");
            ConsoleOutput.WriteSuccess($"Natives extracted to: {nativesDir}");
            return Task.FromResult(CommandResult.Success());
        }
        else
        {
            return Task.FromResult(CommandResult.CoreFailure("Failed to unzip natives. Check Debug output for details."));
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
