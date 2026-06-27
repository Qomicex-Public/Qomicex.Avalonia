using Qomicex.Core.Debugger.Infrastructure;
using Qomicex.Core.Debugger.Models;
using Qomicex.Core.Modules.Helpers.GameSettings;

namespace Qomicex.Core.Debugger.Commands;

internal sealed class ServersHelperCommand : IDebugCommand
{
    public string Name => "servers-helper";
    public string Description => "Inspect or update Minecraft servers.dat entries through ServersHelper.";
    public string Usage => "servers-helper --game-dir <path> --game-version <version> [--version-specific <true|false>] [--action <list|get|add|remove|state-by-address|state-by-name|discover-lan|clear>] [--name <server name>] [--address <server address>] [--icon <base64>] [--accept-textures <true|false>] [--timeout-seconds <number>]";

    public Task<CommandResult> ExecuteAsync(ParsedCommand command, CancellationToken cancellationToken = default)
    {
        try
        {
            var request = BuildRequest(command);
            var helper = new ServersHelper(request.GameDirectory, request.GameVersion, request.VersionSpecific);

            switch (request.Action)
            {
                case "list":
                    WriteList(helper);
                    break;
                case "get":
                    WriteServer(helper.GetServer(request.Address!), request.Address!);
                    break;
                case "add":
                    AddOrUpdateServer(helper, request);
                    break;
                case "remove":
                    RemoveServer(helper, request.Address!);
                    break;
                case "state-by-address":
                    WriteState(helper.GetServerStateByAddress(request.Address!));
                    break;
                case "state-by-name":
                    WriteStateByName(helper, request.Name!);
                    break;
                case "discover-lan":
                    WriteLanServers(helper.DiscoverLanServers(TimeSpan.FromSeconds(request.TimeoutSeconds)));
                    break;
                case "clear":
                    helper.ClearServers();
                    ConsoleOutput.WriteSuccess("Cleared servers.dat");
                    ConsoleOutput.WriteLine($"Path: {helper.GetServerFilePath()}");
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
            GameDirectory = GetRequired(command, "game-dir"),
            GameVersion = GetRequired(command, "game-version"),
            Action = command.TryGetOption("action", out var action) ? action : "list",
            VersionSpecific = command.TryGetOption("version-specific", out var versionSpecific)
                ? ParseBool(versionSpecific, "version-specific")
                : false,
            Name = command.TryGetOption("name", out var name) ? name : null,
            Address = command.TryGetOption("address", out var address) ? address : null,
            Icon = command.TryGetOption("icon", out var icon) ? icon : null,
            AcceptTextures = command.TryGetOption("accept-textures", out var acceptTextures)
                ? ParseBool(acceptTextures, "accept-textures")
                : null,
            TimeoutSeconds = command.TryGetOption("timeout-seconds", out var timeoutSeconds)
                ? ParsePositiveInt(timeoutSeconds, "timeout-seconds")
                : 5,
        };

        if (RequiresExistingGameDirectory(request.Action) && !Directory.Exists(request.GameDirectory))
        {
            throw new ArgumentException($"Game directory does not exist: {request.GameDirectory}");
        }

        switch (request.Action)
        {
            case "get":
            case "remove":
            case "state-by-address":
                EnsureRequired(request.Address, "address");
                break;
            case "add":
                EnsureRequired(request.Name, "name");
                EnsureRequired(request.Address, "address");
                break;
            case "state-by-name":
                EnsureRequired(request.Name, "name");
                break;
        }

        return request;
    }

    private static void WriteList(ServersHelper helper)
    {
        var path = helper.GetServerFilePath();
        var servers = helper.GetServers();

        ConsoleOutput.WriteSuccess($"Loaded {servers.Count} servers");
        ConsoleOutput.WriteLine($"Path: {path}");
        ConsoleOutput.WriteLine($"Exists: {helper.ServerFileExists()}");

        for (var index = 0; index < servers.Count; index++)
        {
            WriteServerSummary(index + 1, servers[index]);
        }
    }

    private static void WriteServer(ServerEntry? server, string address)
    {
        if (server is null)
        {
            ConsoleOutput.WriteSuccess($"Server not found: {address}");
            return;
        }

        ConsoleOutput.WriteSuccess(server.Name);
        WriteServerDetails(server);
    }

    private static void AddOrUpdateServer(ServersHelper helper, Request request)
    {
        var server = new ServerEntry
        {
            Name = request.Name!,
            Address = request.Address!,
            IconBase64 = request.Icon,
            AcceptTextures = request.AcceptTextures ?? false,
        };

        helper.AddOrUpdateServer(server);
        ConsoleOutput.WriteSuccess($"Saved server: {server.Name}");
        ConsoleOutput.WriteLine($"Path: {helper.GetServerFilePath()}");
        WriteServerDetails(server);
    }

    private static void RemoveServer(ServersHelper helper, string address)
    {
        var removed = helper.RemoveServer(address);
        ConsoleOutput.WriteSuccess(removed ? $"Removed server: {address}" : $"Server not found: {address}");
        ConsoleOutput.WriteLine($"Path: {helper.GetServerFilePath()}");
    }

    private static void WriteStateByName(ServersHelper helper, string name)
    {
        var state = helper.GetServerStateByName(name);
        if (state is null)
        {
            ConsoleOutput.WriteSuccess($"Server not found: {name}");
            return;
        }

        WriteState(state);
    }

    private static void WriteState(ServerState state)
    {
        ConsoleOutput.WriteSuccess(state.Address);
        ConsoleOutput.WriteLine($"Name: {state.Name}");
        ConsoleOutput.WriteLine($"Online: {state.IsOnline}");
        ConsoleOutput.WriteLine($"Ping: {state.Ping}");
        ConsoleOutput.WriteLine($"Players: {state.OnlinePlayers}/{state.MaxPlayers}");
        ConsoleOutput.WriteLine($"Version: {state.Version}");
        ConsoleOutput.WriteLine($"Description: {state.Description}");
        ConsoleOutput.WriteLine($"Error: {state.ErrorMessage}");
    }

    private static void WriteLanServers(IReadOnlyList<LanServerEntry> servers)
    {
        ConsoleOutput.WriteSuccess($"Discovered {servers.Count} LAN servers");
        for (var index = 0; index < servers.Count; index++)
        {
            var server = servers[index];
            ConsoleOutput.WriteLine($"{index + 1}. {server.Motd}");
            ConsoleOutput.WriteLine($"   Address: {server.Address}");
            ConsoleOutput.WriteLine($"   Port: {server.Port}");
            ConsoleOutput.WriteLine($"   DisplayAddress: {server.DisplayAddress}");
        }
    }

    private static void WriteServerSummary(int index, ServerEntry server)
    {
        ConsoleOutput.WriteLine($"{index}. {server.Name}");
        ConsoleOutput.WriteLine($"   Address: {server.Address}");
        ConsoleOutput.WriteLine($"   AcceptTextures: {server.AcceptTextures}");
        ConsoleOutput.WriteLine($"   HasIcon: {!string.IsNullOrWhiteSpace(server.IconBase64)}");
    }

    private static void WriteServerDetails(ServerEntry server)
    {
        ConsoleOutput.WriteLine($"Address: {server.Address}");
        ConsoleOutput.WriteLine($"AcceptTextures: {server.AcceptTextures}");
        ConsoleOutput.WriteLine($"Icon: {(string.IsNullOrWhiteSpace(server.IconBase64) ? "none" : server.IconBase64)}");
    }

    private static string GetRequired(ParsedCommand command, string optionName)
    {
        if (!command.TryGetOption(optionName, out var value) || string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException($"Missing required option: --{optionName}");
        }

        return value;
    }

    private static void EnsureRequired(string? value, string optionName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException($"Missing required option: --{optionName}");
        }
    }

    private static bool ParseBool(string value, string optionName)
    {
        if (!bool.TryParse(value, out var parsed))
        {
            throw new ArgumentException($"Invalid value for --{optionName}. Allowed values: true, false.");
        }

        return parsed;
    }

    private static int ParsePositiveInt(string value, string optionName)
    {
        if (!int.TryParse(value, out var parsed) || parsed <= 0)
        {
            throw new ArgumentException($"Invalid value for --{optionName}. Allowed values: positive integers.");
        }

        return parsed;
    }

    private static bool RequiresExistingGameDirectory(string action)
    {
        return action is "list" or "get" or "add" or "remove" or "state-by-name" or "clear";
    }

    private sealed class Request
    {
        public required string GameDirectory { get; init; }
        public required string GameVersion { get; init; }
        public required string Action { get; init; }
        public required bool VersionSpecific { get; init; }
        public string? Name { get; init; }
        public string? Address { get; init; }
        public string? Icon { get; init; }
        public bool? AcceptTextures { get; init; }
        public int TimeoutSeconds { get; init; }
    }
}
