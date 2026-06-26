using Qomicex.Core.Modules.Helpers.Installers;
using Xunit;

namespace Qomicex.Core.Debugger.Tests.Installers;

public class ProcessorOutputPathTests
{
    [Fact]
    public void ResolveProcessorOutputPath_ReturnsAbsolutePathDirectly()
    {
        var probe = new ForgeInstallerBaseProbe();

        var path = probe.ResolveOutputPath("L:\\MC\\libraries\\net\\minecraft\\client\\1.21.11\\client-1.21.11-mappings.tsrg");

        Assert.Equal("L:\\MC\\libraries\\net\\minecraft\\client\\1.21.11\\client-1.21.11-mappings.tsrg", path);
    }

    private sealed class ForgeInstallerBaseProbe : ForgeInstallerBase
    {
        public string ResolveOutputPath(string outputKey) => ResolveProcessorOutputPath(outputKey);
    }
}
