using Qomicex.Core.Modules.Helpers.Installers;
using Xunit;

namespace Qomicex.Core.Debugger.Tests.Installers;

public class NeoForgeInstallerTests
{
    [Fact]
    public void GetMissNeoForgeLibraries_IncludesNeoformMappingsArtifact()
    {
        var gameDir = Path.Combine(Path.GetTempPath(), $"qomicex-game-{Guid.NewGuid():N}");
        Directory.CreateDirectory(gameDir);

        try
        {
            var installer = new NeoForgeInstaller((int)InstallerBase.DownloadSource.Official, gameDir, "1.21.11");
            var result = installer.GetMissNeoForgeLibraries(
                Path.Combine("M:", "Downloads", "neoforge-21.11.42-installer.jar"),
                "neoforge-21.11.42");

            var allPaths = string.Join(Environment.NewLine, result.Select(item => item.Path));
            var expectedSuffix = Path.Combine("net", "neoforged", "neoform", "1.21.11-20251209.172050", "neoform-1.21.11-20251209.172050-mappings.tsrg.lzma")
                .Replace('\\', '/');
            var containsNeoform = result.Any(item =>
                item.Path.Replace('\\', '/').EndsWith(expectedSuffix, StringComparison.OrdinalIgnoreCase));

            Assert.True(containsNeoform, $"Expected neoform mappings artifact in miss file list, actual paths:{Environment.NewLine}{allPaths}");
        }
        finally
        {
            if (Directory.Exists(gameDir))
            {
                Directory.Delete(gameDir, true);
            }
        }
    }
}
