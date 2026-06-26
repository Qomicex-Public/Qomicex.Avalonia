using Qomicex.Core.Debugger.Models;

namespace Qomicex.Core.Debugger.Infrastructure;

internal static class ConsoleOutput
{
    public static void WriteInfo(string message) => Console.WriteLine($"[INFO] {message}");

    public static void WriteSuccess(string message) => Console.WriteLine($"[OK] {message}");

    public static void WriteError(string message) => Console.WriteLine($"[ERROR] {message}");

    public static void WriteLine(string message = "") => Console.WriteLine(message);

    public static void WriteResult(CommandResult result)
    {
        if (result.IsSuccess)
        {
            return;
        }

        WriteError(result.ErrorMessage ?? "Unknown error.");
    }
}
