using System.IO.Compression;
using System.Text;
using Qomicex.Core.Modules.Helpers.Installers;
using Xunit;

namespace Qomicex.Core.Debugger.Tests.Installers;

public class GetJarMainClassTests
{
    [Fact]
    public void GetJarMainClass_ReturnsMainClassFromManifest()
    {
        var jarPath = Path.Combine(Path.GetTempPath(), $"qomicex-{Guid.NewGuid():N}.jar");

        try
        {
            using (var archive = ZipFile.Open(jarPath, ZipArchiveMode.Create))
            {
                var entry = archive.CreateEntry("META-INF/MANIFEST.MF");
                using var writer = new StreamWriter(entry.Open(), new UTF8Encoding(false));
                writer.WriteLine("Manifest-Version: 1.0");
                writer.WriteLine("Main-Class: net.neoforged.installertools.ConsoleTool");
                writer.WriteLine();
            }

            var installer = new InstallerBaseProbe();

            var result = installer.ReadMainClass(jarPath);

            Assert.Equal("net.neoforged.installertools.ConsoleTool", result);
        }
        finally
        {
            if (File.Exists(jarPath))
            {
                File.Delete(jarPath);
            }
        }
    }

    private sealed class InstallerBaseProbe : InstallerBase
    {
        public string ReadMainClass(string jarPath) => GetJarMainClass(jarPath);
    }
}
