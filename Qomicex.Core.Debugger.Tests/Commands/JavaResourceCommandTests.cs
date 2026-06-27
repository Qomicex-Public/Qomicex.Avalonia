using Qomicex.Core.Debugger.Commands;
using Qomicex.Core.Debugger.Infrastructure;
using Qomicex.Core.Modules.Helpers.Resources;
using Xunit;

namespace Qomicex.Core.Debugger.Tests.Commands;

public class JavaResourceCommandTests
{
    [Fact]
    public async Task ExecuteAsync_UsesExplicitSource_WhenSourceOptionProvided()
    {
        var helper = new FakeJavaResourceQuery
        {
            SingleSourceResult = new JavaPackageInfo
            {
                MajorVersion = 21,
                FullVersion = "21.0.8+9",
                Build = "9",
                Platform = JavaPlatform.Windows,
                Architecture = JavaArchitecture.X64,
                PackageType = JavaPackageType.JRE,
                Source = DownloadSource.Adoptium,
                FileName = "OpenJDK21U-jre_x64_windows_hotspot_21.0.8_9.zip",
                DownloadUrl = "https://example.invalid/jre.zip",
                Sha256 = "abc",
                Size = 123L
            }
        };
        var command = new JavaResourceCommand(helper);
        var parsed = ArgumentParser.Parse(["java-resource", "--major", "21", "--platform", "windows", "--arch", "x64", "--type", "jre", "--source", "adoptium"]);

        var result = await command.ExecuteAsync(parsed);

        Assert.True(result.IsSuccess);
        Assert.Equal(21, helper.SingleSourceCall?.MajorVersion);
        Assert.Equal(JavaPlatform.Windows, helper.SingleSourceCall?.Platform);
        Assert.Equal(JavaArchitecture.X64, helper.SingleSourceCall?.Architecture);
        Assert.Equal(JavaPackageType.JRE, helper.SingleSourceCall?.PackageType);
        Assert.Equal(DownloadSource.Adoptium, helper.SingleSourceCall?.Source);
        Assert.Null(helper.FallbackCall);
    }

    [Fact]
    public async Task ExecuteAsync_UsesFallbackSources_WhenSourceOptionMissing()
    {
        var helper = new FakeJavaResourceQuery
        {
            FallbackResult = new JavaPackageInfo
            {
                MajorVersion = 17,
                FullVersion = "17.0.16+8",
                Build = "8",
                Platform = JavaPlatform.Linux,
                Architecture = JavaArchitecture.Arm64,
                PackageType = JavaPackageType.JDK,
                Source = DownloadSource.Zulu,
                FileName = "zulu17.tar.gz",
                DownloadUrl = "https://example.invalid/jdk.tar.gz",
                Sha256 = "def",
                Size = 456L
            }
        };
        var command = new JavaResourceCommand(helper);
        var parsed = ArgumentParser.Parse(["java-resource", "--major", "17", "--platform", "linux", "--arch", "arm64", "--type", "jdk"]);

        var result = await command.ExecuteAsync(parsed);

        Assert.True(result.IsSuccess);
        Assert.Equal(17, helper.FallbackCall?.MajorVersion);
        Assert.Equal(JavaPlatform.Linux, helper.FallbackCall?.Platform);
        Assert.Equal(JavaArchitecture.Arm64, helper.FallbackCall?.Architecture);
        Assert.Equal(JavaPackageType.JDK, helper.FallbackCall?.PackageType);
        Assert.Equal([DownloadSource.Adoptium, DownloadSource.Zulu, DownloadSource.BMCLAPI], helper.FallbackCall?.Sources);
        Assert.Null(helper.SingleSourceCall);
    }

    [Fact]
    public async Task ExecuteAsync_ReturnsCommandFailure_WhenPlatformInvalid()
    {
        var command = new JavaResourceCommand(new FakeJavaResourceQuery());
        var parsed = ArgumentParser.Parse(["java-resource", "--major", "21", "--platform", "solaris", "--arch", "x64", "--type", "jre"]);

        var result = await command.ExecuteAsync(parsed);

        Assert.False(result.IsSuccess);
        Assert.Equal(1, result.ExitCode);
        Assert.Contains("Invalid value for --platform", result.ErrorMessage);
    }

    private sealed class FakeJavaResourceQuery : IJavaResourceQuery
    {
        public SingleSourceCall? SingleSourceCall { get; private set; }
        public FallbackCall? FallbackCall { get; private set; }
        public JavaPackageInfo? SingleSourceResult { get; init; }
        public JavaPackageInfo? FallbackResult { get; init; }

        public Task<JavaPackageInfo?> GetLatestPackageAsync(int majorVersion, JavaPlatform platform, JavaArchitecture architecture, JavaPackageType packageType, DownloadSource source)
        {
            SingleSourceCall = new SingleSourceCall(majorVersion, platform, architecture, packageType, source);
            return Task.FromResult(SingleSourceResult);
        }

        public Task<JavaPackageInfo?> GetLatestPackageWithFallbackAsync(int majorVersion, JavaPlatform platform, JavaArchitecture architecture, JavaPackageType packageType, params DownloadSource[] sources)
        {
            FallbackCall = new FallbackCall(majorVersion, platform, architecture, packageType, sources);
            return Task.FromResult(FallbackResult);
        }
    }

    private sealed record SingleSourceCall(int MajorVersion, JavaPlatform Platform, JavaArchitecture Architecture, JavaPackageType PackageType, DownloadSource Source);

    private sealed record FallbackCall(int MajorVersion, JavaPlatform Platform, JavaArchitecture Architecture, JavaPackageType PackageType, IReadOnlyList<DownloadSource> Sources);
}
