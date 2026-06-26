using Qomicex.Core.Modules.Helpers.Installers;
using Xunit;

namespace Qomicex.Core.Debugger.Tests.Installers;

public class MavenToPathTests
{
    [Fact]
    public void MavenToPath_IncludesClassifierInGeneratedJarName()
    {
        var installer = new InstallerBaseProbe();

        var path = installer.Convert("net.neoforged.installertools:installertools:4.0.6:fatjar");

        Assert.Equal(
            "net/neoforged/installertools/installertools/4.0.6/installertools-4.0.6-fatjar.jar",
            path);
    }

    [Fact]
    public void MavenToPath_ParsesClassifierWithInlineTypeSuffix()
    {
        var installer = new InstallerBaseProbe();

        var path = installer.Convert("net.minecraft:client:1.21.11:mappings@txt");

        Assert.Equal(
            "net/minecraft/client/1.21.11/client-1.21.11-mappings.txt",
            path);
    }

    [Fact]
    public void LocalResourceHelperMavenToPath_ParsesClassifierWithInlineTypeSuffix()
    {
        var path = Qomicex.Core.Modules.Helpers.Resources.LocalResourceHelper.MavenToPath("net.neoforged:neoform:1.21.11-20251209.172050:mappings@tsrg.lzma");

        Assert.Equal(
            "net/neoforged/neoform/1.21.11-20251209.172050/neoform-1.21.11-20251209.172050-mappings.tsrg.lzma",
            path);
    }

    private sealed class InstallerBaseProbe : InstallerBase
    {
        public string Convert(string maven) => MavenToPath(maven);
    }
}
