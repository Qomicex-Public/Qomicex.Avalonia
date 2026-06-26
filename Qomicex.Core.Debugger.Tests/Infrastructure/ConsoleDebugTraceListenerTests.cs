using System.Diagnostics;
using System.Text;
using Qomicex.Core.Debugger.Infrastructure;
using Xunit;

namespace Qomicex.Core.Debugger.Tests.Infrastructure;

public class ConsoleDebugTraceListenerTests
{
    [Fact]
    public void WriteLine_PrefixesDebugMessages()
    {
        var builder = new StringBuilder();
        using var writer = new StringWriter(builder);
        using var listener = new ConsoleDebugTraceListener(writer);

        listener.WriteLine("processor message");

        Assert.Equal($"[DEBUG] processor message{Environment.NewLine}", builder.ToString());
    }
}
