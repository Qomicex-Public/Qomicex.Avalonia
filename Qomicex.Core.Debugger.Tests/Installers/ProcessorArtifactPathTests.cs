using Qomicex.Core.Modules.Helpers.Installers;
using Xunit;

namespace Qomicex.Core.Debugger.Tests.Installers;

public class ProcessorArtifactPathTests
{
    [Fact]
    public void GetLibraryFilePath_UsesClassifierForProcessorArtifacts()
    {
        var installer = new ForgeInstallerBaseProbe();

        var path = installer.GetLibraryFilePath("L:\\MC", "net.neoforged.installertools:installertools:4.0.6:fatjar");

        Assert.Equal(
            Path.Combine("L:\\MC", "libraries", "net", "neoforged", "installertools", "installertools", "4.0.6", "installertools-4.0.6-fatjar.jar"),
            path);
    }

    private sealed class ForgeInstallerBaseProbe : ForgeInstallerBase
    {
        public string GetLibraryFilePath(string gameDir, string mavenCoordinate) => ResolveLibraryPath(gameDir, mavenCoordinate);
    }
}
