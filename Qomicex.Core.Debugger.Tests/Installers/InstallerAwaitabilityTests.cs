using Qomicex.Core.Modules.Helpers.Installers;
using Xunit;

namespace Qomicex.Core.Debugger.Tests.Installers;

public class InstallerAwaitabilityTests
{
    [Fact]
    public async Task ForgeInstaller_InstallAsyncTask_ThrowsForMissingJavaPath()
    {
        var installer = new ForgeInstaller((int)InstallerBase.DownloadSource.Official, "C:\\temp", "1.20.1");

        await Assert.ThrowsAsync<ArgumentNullException>(() =>
            installer.InstallAsyncTask("forge-test", string.Empty, null, "installer.jar", null, null));
    }

    [Fact]
    public async Task NeoForgeInstaller_InstallAsyncTask_ThrowsForMissingJavaPath()
    {
        var installer = new NeoForgeInstaller((int)InstallerBase.DownloadSource.Official, "C:\\temp", "1.20.1");

        await Assert.ThrowsAsync<ArgumentNullException>(() =>
            installer.InstallAsyncTask("neoforge-test", string.Empty, null, "installer.jar", null, null));
    }
}
