using Newtonsoft.Json.Linq;
using Qomicex.Core.Modules.Helpers.Installers;
using Xunit;

namespace Qomicex.Core.Debugger.Tests.Installers;

public class ReplaceArgumentsTests
{
    [Fact]
    public void ReplaceArguments_ConvertsBracketedMavenOutputToLibraryPath()
    {
        var installer = new ForgeInstallerBaseProbe
        {
            GameDirValue = "L:\\MC",
            InstallerPathValue = "M:\\Downloads\\neoforge-21.11.42-installer.jar",
            GameVersionValue = "1.21.11",
        };

        var installProfile = JObject.Parse(
            """
            {
              "data": {
                "MOJMAPS": {
                  "client": "[net.minecraft:client:1.21.11:mappings@txt]"
                }
              }
            }
            """);

        var result = installer.Replace(installProfile, "--output {MOJMAPS}");

        Assert.Equal("--output L:\\MC\\libraries\\net\\minecraft\\client\\1.21.11\\client-1.21.11-mappings.txt", result);
    }

    [Fact]
    public void ReplaceArguments_ConvertsMinecraftJarPlaceholderToAbsoluteGamePath()
    {
        var installer = new ForgeInstallerBaseProbe
        {
            GameDirValue = "L:\\MC",
            InstallerPathValue = "M:\\Downloads\\neoforge-21.11.42-installer.jar",
            GameVersionValue = "1.21.11",
            MainJarPathValue = Path.Combine("versions", "1.21.11", "1.21.11.jar"),
        };

        var installProfile = JObject.Parse("{ } ");

        var result = installer.Replace(installProfile, "--input {MINECRAFT_JAR}");

        Assert.Equal("--input L:\\MC\\versions\\1.21.11\\1.21.11.jar", result);
    }

    [Fact]
    public void ReplaceArguments_ConvertsInlineBracketedMavenCoordinateInArgs()
    {
        var installer = new ForgeInstallerBaseProbe
        {
            GameDirValue = "L:\\MC",
            InstallerPathValue = "M:\\Downloads\\neoforge-21.11.42-installer.jar",
            GameVersionValue = "1.21.11",
        };

        var installProfile = JObject.Parse("{ } ");

        var result = installer.Replace(installProfile, "--neoform-data [net.neoforged:neoform:1.21.11-20251209.172050:mappings@tsrg.lzma]");

        Assert.Equal("--neoform-data L:\\MC\\libraries\\net\\neoforged\\neoform\\1.21.11-20251209.172050\\neoform-1.21.11-20251209.172050-mappings.tsrg.lzma", result);
    }

    private sealed class ForgeInstallerBaseProbe : ForgeInstallerBase
    {
        public string GameDirValue { set => gameDir = value; }
        public string InstallerPathValue { set => _installerPath = value; }
        public string GameVersionValue { set => gameVersion = value; }
        public string MainJarPathValue { set => _mainJarPath = value; }

        public string Replace(JObject installProfile, string args) => ReplaceArguments(installProfile, args);
    }
}
