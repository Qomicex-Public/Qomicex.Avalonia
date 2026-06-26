using Qomicex.Core.Debugger.Infrastructure;
using Qomicex.Core.Debugger.Models;
using Qomicex.Core.Modules.Helpers;

namespace Qomicex.Core.Debugger.Commands;

internal sealed class SystemInfoCommand : IDebugCommand
{
    public string Name => "system-info";
    public string Description => "Display current system information.";
    public string Usage => "system-info";

    public Task<CommandResult> ExecuteAsync(ParsedCommand command, CancellationToken cancellationToken = default)
    {
        var info = SystemInfoHelper.GetSystemInfo();
        ConsoleOutput.WriteSuccess("System information loaded");
        ConsoleOutput.WriteLine($"OS: {info.OS}");
        ConsoleOutput.WriteLine($"OS Name: {info.OSName}");
        ConsoleOutput.WriteLine($"OS Version: {info.OSVersion}");
        ConsoleOutput.WriteLine($"Architecture: {info.Architecture}");
        ConsoleOutput.WriteLine($"OS Version ID: {info.OSVersionID}");
        return Task.FromResult(CommandResult.Success());
    }
}
