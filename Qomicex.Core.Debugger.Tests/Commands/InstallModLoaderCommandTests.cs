using Qomicex.Core.Debugger.Commands;
using Qomicex.Core.Debugger.Infrastructure;
using Xunit;

namespace Qomicex.Core.Debugger.Tests.Commands;

public class InstallModLoaderCommandTests
{
    [Fact]
    public async Task ExecuteAsync_ReturnsCommandFailure_WhenForgeJavaPathMissing()
    {
        var command = new InstallModLoaderCommand();
        var parsed = ArgumentParser.Parse(
        [
            "install",
            "modloader",
            "--type",
            "forge",
            "--game-dir",
            "K:\\Deskep\\Works\\CS\\Qomicex.Avalonia",
            "--game-version",
            "1.20.1",
            "--version-id",
            "forge-test",
            "--java-path",
            "missing.exe",
            "--installer-path",
            "missing.jar"
        ]);

        var result = await command.ExecuteAsync(parsed);

        Assert.False(result.IsSuccess);
        Assert.Equal(1, result.ExitCode);
        Assert.Contains("Java path does not exist", result.ErrorMessage);
    }
}
