using System.Diagnostics;

namespace Qomicex.Core.Debugger.Infrastructure;

internal sealed class ConsoleDebugTraceListener(TextWriter writer) : TraceListener
{
    private readonly TextWriter _writer = writer;

    public override void Write(string? message)
    {
        if (string.IsNullOrEmpty(message))
        {
            return;
        }

        _writer.Write($"[DEBUG] {message}");
        _writer.Flush();
    }

    public override void WriteLine(string? message)
    {
        _writer.WriteLine($"[DEBUG] {message}");
        _writer.Flush();
    }
}
