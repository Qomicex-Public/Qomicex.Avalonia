using Qomicex.Core.Debugger.Commands;
using Qomicex.Core.Debugger.Infrastructure;
using Qomicex.Core.Debugger.Models;
using System.Diagnostics;

Trace.Listeners.Add(new ConsoleDebugTraceListener(Console.Out));

var commands = new IDebugCommand[]
{
    new SystemInfoCommand(),
    new JavaSearchCommand(),
    new JavaResourceCommand(),
    new InstallModLoaderCommand(),
    new OptionsHelperCommand(),
    new ServersHelperCommand(),
    new LocalModsCommand(),
    new LocalResourcepacksCommand(),
    new LocalShadersCommand(),
    new LocalDataPacksCommand(),
    new LocalScreenshotsCommand(),
    new LocalSavesCommand(),
    new LaunchCommand(),
    new ModpacksCommand(),
    new GameVersionCommand(),
};

var router = new CommandRouter(commands);

return args.Length > 0
    ? await ExecuteOnceAsync(args, router)
    : await RunReplAsync(router);

static async Task<int> ExecuteOnceAsync(string[] args, CommandRouter router)
{
    var result = await router.ExecuteAsync(args);
    ConsoleOutput.WriteResult(result);
    return result.ExitCode;
}

static async Task<int> RunReplAsync(CommandRouter router)
{
    ConsoleOutput.WriteInfo("Qomicex.Core.Debugger interactive mode");
    ConsoleOutput.WriteInfo("Type 'help' to list commands, 'exit' to quit.");

    while (true)
    {
        Console.Write("> ");
        var line = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(line))
        {
            continue;
        }

        var trimmed = line.Trim();
        if (trimmed.Equals("exit", StringComparison.OrdinalIgnoreCase))
        {
            return 0;
        }

        if (trimmed.Equals("clear", StringComparison.OrdinalIgnoreCase))
        {
            Console.Clear();
            continue;
        }

        try
        {
            var tokens = ArgumentParser.Tokenize(trimmed);
            var result = await router.ExecuteAsync(tokens);
            ConsoleOutput.WriteResult(result);
        }
        catch (Exception ex)
        {
            ConsoleOutput.WriteResult(CommandResult.UnexpectedFailure($"Unexpected error: {ex.Message}"));
        }
    }
}
