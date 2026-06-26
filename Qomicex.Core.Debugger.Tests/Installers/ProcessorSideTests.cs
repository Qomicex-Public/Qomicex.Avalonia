using Newtonsoft.Json.Linq;
using Qomicex.Core.Modules.Helpers.Installers;
using Xunit;

namespace Qomicex.Core.Debugger.Tests.Installers;

public class ProcessorSideTests
{
    [Fact]
    public void ShouldRunProcessor_ReturnsFalseForServerOnlyProcessorOnClient()
    {
        var processor = JObject.Parse(
            """
            {
              "sides": ["server"]
            }
            """);

        var probe = new ForgeInstallerBaseProbe();

        var result = probe.ShouldRun(processor, "client");

        Assert.False(result);
    }

    [Fact]
    public void ShouldRunProcessor_ReturnsTrueForClientOnlyProcessorOnClient()
    {
        var processor = JObject.Parse(
            """
            {
              "sides": ["client"]
            }
            """);

        var probe = new ForgeInstallerBaseProbe();

        var result = probe.ShouldRun(processor, "client");

        Assert.True(result);
    }

    [Fact]
    public void ShouldRunProcessor_ReturnsTrueWhenSidesMissing()
    {
        var processor = JObject.Parse("{} ");
        var probe = new ForgeInstallerBaseProbe();

        var result = probe.ShouldRun(processor, "client");

        Assert.True(result);
    }

    private sealed class ForgeInstallerBaseProbe : ForgeInstallerBase
    {
        public bool ShouldRun(JObject processor, string side) => ShouldRunProcessor(processor, side);
    }
}
