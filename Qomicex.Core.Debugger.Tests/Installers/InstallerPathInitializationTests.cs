using System.Reflection;
using Qomicex.Core.Modules.Helpers.Installers;
using Xunit;

namespace Qomicex.Core.Debugger.Tests.Installers;

public class InstallerPathInitializationTests
{
    [Fact]
    public async Task NeoForgeInstaller_InstallAsyncTask_UsesVersionsRelativeMainJarPath()
    {
        var installer = new NeoForgeInstaller((int)InstallerBase.DownloadSource.Official, "L:\\MC", "1.21.11");

        await Assert.ThrowsAnyAsync<Exception>(() =>
            installer.InstallAsyncTask("neoforge-21.11.42", string.Empty, "java.exe", "installer.jar", null, null));

        var mainJarPath = ReadMainJarPath(installer);

        Assert.Equal(Path.Combine("versions", "1.21.11", "1.21.11.jar"), mainJarPath);
    }

    [Fact]
    public async Task ForgeInstaller_InstallAsyncTask_UsesVersionsRelativeMainJarPath()
    {
        var installer = new ForgeInstaller((int)InstallerBase.DownloadSource.Official, "L:\\MC", "1.21.11");

        await Assert.ThrowsAnyAsync<Exception>(() =>
            installer.InstallAsyncTask("forge-1.21.11", string.Empty, "java.exe", "installer.jar", null, null));

        var mainJarPath = ReadMainJarPath(installer);

        Assert.Equal(Path.Combine("versions", "1.21.11", "1.21.11.jar"), mainJarPath);
    }

    private static string ReadMainJarPath(ForgeInstallerBase installer)
    {
        var field = typeof(ForgeInstallerBase).GetField("_mainJarPath", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.NotNull(field);
        return Assert.IsType<string>(field!.GetValue(installer));
    }
}
