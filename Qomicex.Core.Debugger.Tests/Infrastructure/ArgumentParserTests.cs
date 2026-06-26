using Qomicex.Core.Debugger.Infrastructure;
using Xunit;

namespace Qomicex.Core.Debugger.Tests.Infrastructure;

public class ArgumentParserTests
{
    [Fact]
    public void Parse_SplitsCommandSegmentsAndOptions()
    {
        var parsed = ArgumentParser.Parse(["install", "modloader", "--type", "fabric", "--game-dir", "C:\\Games\\Minecraft"]);

        Assert.Equal(["install", "modloader"], parsed.CommandSegments);
        Assert.Equal("fabric", parsed.Options["type"]);
        Assert.Equal("C:\\Games\\Minecraft", parsed.Options["game-dir"]);
    }

    [Fact]
    public void Tokenize_PreservesQuotedPath()
    {
        var tokens = ArgumentParser.Tokenize("install modloader --game-dir \"C:\\Program Files\\Minecraft\" --type forge");

        Assert.Equal(
        [
            "install",
            "modloader",
            "--game-dir",
            "C:\\Program Files\\Minecraft",
            "--type",
            "forge"
        ],
        tokens);
    }
}
