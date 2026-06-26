using Qomicex.Core.Debugger.Infrastructure;
using Qomicex.Core.Debugger.Models;

namespace Qomicex.Core.Debugger.Commands;

internal interface IDebugCommand
{
    string Name { get; }
    string Description { get; }
    string Usage { get; }
    Task<CommandResult> ExecuteAsync(ParsedCommand command, CancellationToken cancellationToken = default);
}
