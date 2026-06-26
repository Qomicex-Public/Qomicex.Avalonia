using Qomicex.Core.Debugger.Commands;
using Qomicex.Core.Debugger.Infrastructure;
using Qomicex.Core.Debugger.Models;
using Xunit;

namespace Qomicex.Core.Debugger.Tests.Infrastructure;

public class CommandRouterTests
{
    [Fact]
    public async Task ExecuteAsync_ReturnsCommandErrorForUnknownCommand()
    {
        var router = new CommandRouter([]);

        var result = await router.ExecuteAsync(["unknown"]);

        Assert.False(result.IsSuccess);
        Assert.Equal(1, result.ExitCode);
        Assert.Contains("Unknown command", result.ErrorMessage);
    }

    [Fact]
    public async Task ExecuteAsync_DispatchesToMatchingCommand()
    {
        var command = new FakeCommand("system-info");
        var router = new CommandRouter([command]);

        var result = await router.ExecuteAsync(["system-info"]);

        Assert.True(result.IsSuccess);
        Assert.True(command.WasExecuted);
    }

    [Fact]
    public async Task ExecuteAsync_DispatchesToNestedCommand()
    {
        var command = new FakeCommand("install modloader");
        var router = new CommandRouter([command]);

        var result = await router.ExecuteAsync(["install", "modloader", "--type", "fabric"]);

        Assert.True(result.IsSuccess);
        Assert.True(command.WasExecuted);
    }

    private sealed class FakeCommand(string name) : IDebugCommand
    {
        public string Name { get; } = name;
        public string Description => "fake";
        public string Usage => name;
        public bool WasExecuted { get; private set; }

        public Task<CommandResult> ExecuteAsync(ParsedCommand command, CancellationToken cancellationToken = default)
        {
            WasExecuted = true;
            return Task.FromResult(CommandResult.Success());
        }
    }
}
