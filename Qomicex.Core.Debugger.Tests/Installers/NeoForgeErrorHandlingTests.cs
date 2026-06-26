using System.Reflection;
using Qomicex.Core.Modules.Helpers.Installers;
using Xunit;

namespace Qomicex.Core.Debugger.Tests.Installers;

public class NeoForgeErrorHandlingTests
{
    [Fact]
    public void BackInstall_RemovesTrackedFilesAndDirectories()
    {
        var tempRoot = Path.Combine(Path.GetTempPath(), $"qomicex-neoforge-{Guid.NewGuid():N}");
        var fileDir = Path.Combine(tempRoot, "versions", "demo");
        Directory.CreateDirectory(fileDir);
        var filePath = Path.Combine(fileDir, "demo.json");
        File.WriteAllText(filePath, "{}");

        var nestedDir = Path.Combine(tempRoot, "libraries", "demo");
        Directory.CreateDirectory(nestedDir);

        try
        {
            var installer = new NeoForgeInstaller((int)InstallerBase.DownloadSource.Official, tempRoot, "1.21.11");
            InvokeBackInstall(installer, [filePath], [fileDir, nestedDir]);

            Assert.False(File.Exists(filePath));
            Assert.False(Directory.Exists(fileDir));
            Assert.False(Directory.Exists(nestedDir));
        }
        finally
        {
            if (Directory.Exists(tempRoot))
            {
                Directory.Delete(tempRoot, true);
            }
        }
    }

    private static void InvokeBackInstall(NeoForgeInstaller installer, List<string> files, List<string> dirs)
    {
        var method = typeof(NeoForgeInstaller).GetMethod("BackInstall", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.NotNull(method);
        method!.Invoke(installer, [files, dirs]);
    }
}
