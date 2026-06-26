namespace Qomicex.Core.Debugger.Models;

internal sealed class CommandResult
{
    public int ExitCode { get; init; }
    public bool IsSuccess { get; init; }
    public string? ErrorMessage { get; init; }

    public static CommandResult Success(int exitCode = 0) => new()
    {
        ExitCode = exitCode,
        IsSuccess = true,
    };

    public static CommandResult CommandFailure(string message) => new()
    {
        ExitCode = 1,
        IsSuccess = false,
        ErrorMessage = message,
    };

    public static CommandResult CoreFailure(string message) => new()
    {
        ExitCode = 2,
        IsSuccess = false,
        ErrorMessage = message,
    };

    public static CommandResult UnexpectedFailure(string message) => new()
    {
        ExitCode = 3,
        IsSuccess = false,
        ErrorMessage = message,
    };
}
