using Qomicex.Core.Debugger.Infrastructure;
using Qomicex.Core.Debugger.Models;
using Qomicex.Core.Modules.Helpers.Resources;

namespace Qomicex.Core.Debugger.Commands;

internal sealed class JavaResourceCommand(IJavaResourceQuery query) : IDebugCommand
{
    public JavaResourceCommand() : this(new JavaResourceQuery())
    {
    }

    public string Name => "java-resource";
    public string Description => "Query the latest portable Java package metadata.";
    public string Usage => "java-resource --major <int> --platform <windows|linux|macos> --arch <x64|arm64> --type <jre|jdk> [--source <adoptium|zulu|bmclapi>]";

    public async Task<CommandResult> ExecuteAsync(ParsedCommand command, CancellationToken cancellationToken = default)
    {
        try
        {
            var request = BuildRequest(command);
            var info = request.Source is DownloadSource source
                ? await query.GetLatestPackageAsync(request.MajorVersion, request.Platform, request.Architecture, request.PackageType, source)
                : await query.GetLatestPackageWithFallbackAsync(
                    request.MajorVersion,
                    request.Platform,
                    request.Architecture,
                    request.PackageType,
                    DownloadSource.Adoptium,
                    DownloadSource.Zulu,
                    DownloadSource.BMCLAPI);

            if (info is null)
            {
                return CommandResult.CoreFailure("No Java package matched the request.");
            }

            WriteInfo(info);
            return CommandResult.Success();
        }
        catch (ArgumentException ex)
        {
            return CommandResult.CommandFailure($"{ex.Message}{Environment.NewLine}Usage: {Usage}");
        }
        catch (Exception ex)
        {
            return CommandResult.CoreFailure(ex.Message);
        }
    }

    private static Request BuildRequest(ParsedCommand command)
    {
        return new Request
        {
            MajorVersion = ParseMajorVersion(GetRequired(command, "major")),
            Platform = ParsePlatform(GetRequired(command, "platform")),
            Architecture = ParseArchitecture(GetRequired(command, "arch")),
            PackageType = ParsePackageType(GetRequired(command, "type")),
            Source = command.TryGetOption("source", out var sourceValue) ? ParseSource(sourceValue) : null,
        };
    }

    private static void WriteInfo(JavaPackageInfo info)
    {
        ConsoleOutput.WriteSuccess("Java resource query completed");
        ConsoleOutput.WriteLine($"MajorVersion: {info.MajorVersion}");
        ConsoleOutput.WriteLine($"FullVersion: {info.FullVersion}");
        ConsoleOutput.WriteLine($"Build: {info.Build}");
        ConsoleOutput.WriteLine($"Platform: {info.Platform}");
        ConsoleOutput.WriteLine($"Architecture: {info.Architecture}");
        ConsoleOutput.WriteLine($"PackageType: {info.PackageType}");
        ConsoleOutput.WriteLine($"Source: {info.Source}");
        ConsoleOutput.WriteLine($"FileName: {info.FileName}");
        ConsoleOutput.WriteLine($"DownloadUrl: {info.DownloadUrl}");
        ConsoleOutput.WriteLine($"Sha256: {info.Sha256}");
        ConsoleOutput.WriteLine($"Size: {info.Size}");
    }

    private static string GetRequired(ParsedCommand command, string optionName)
    {
        if (!command.TryGetOption(optionName, out var value) || string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException($"Missing required option: --{optionName}");
        }

        return value;
    }

    private static int ParseMajorVersion(string value)
    {
        if (!int.TryParse(value, out var majorVersion) || majorVersion <= 0)
        {
            throw new ArgumentException("Invalid value for --major. Expected integer greater than 0.");
        }

        return majorVersion;
    }

    private static JavaPlatform ParsePlatform(string value)
    {
        return value.ToLowerInvariant() switch
        {
            "windows" => JavaPlatform.Windows,
            "linux" => JavaPlatform.Linux,
            "macos" => JavaPlatform.MacOS,
            "mac" => JavaPlatform.MacOS,
            _ => throw new ArgumentException("Invalid value for --platform. Allowed values: windows, linux, macos."),
        };
    }

    private static JavaArchitecture ParseArchitecture(string value)
    {
        return value.ToLowerInvariant() switch
        {
            "x64" => JavaArchitecture.X64,
            "arm64" => JavaArchitecture.Arm64,
            _ => throw new ArgumentException("Invalid value for --arch. Allowed values: x64, arm64."),
        };
    }

    private static JavaPackageType ParsePackageType(string value)
    {
        return value.ToLowerInvariant() switch
        {
            "jre" => JavaPackageType.JRE,
            "jdk" => JavaPackageType.JDK,
            _ => throw new ArgumentException("Invalid value for --type. Allowed values: jre, jdk."),
        };
    }

    private static DownloadSource ParseSource(string value)
    {
        return value.ToLowerInvariant() switch
        {
            "adoptium" => DownloadSource.Adoptium,
            "zulu" => DownloadSource.Zulu,
            "bmclapi" => DownloadSource.BMCLAPI,
            _ => throw new ArgumentException("Invalid value for --source. Allowed values: adoptium, zulu, bmclapi."),
        };
    }

    private sealed class Request
    {
        public required int MajorVersion { get; init; }
        public required JavaPlatform Platform { get; init; }
        public required JavaArchitecture Architecture { get; init; }
        public required JavaPackageType PackageType { get; init; }
        public DownloadSource? Source { get; init; }
    }
}

internal interface IJavaResourceQuery
{
    Task<JavaPackageInfo?> GetLatestPackageAsync(int majorVersion, JavaPlatform platform, JavaArchitecture architecture, JavaPackageType packageType, DownloadSource source);
    Task<JavaPackageInfo?> GetLatestPackageWithFallbackAsync(int majorVersion, JavaPlatform platform, JavaArchitecture architecture, JavaPackageType packageType, params DownloadSource[] sources);
}

internal sealed class JavaResourceQuery : IJavaResourceQuery
{
    private readonly JavaResourceHelper _helper = new();

    public Task<JavaPackageInfo?> GetLatestPackageAsync(int majorVersion, JavaPlatform platform, JavaArchitecture architecture, JavaPackageType packageType, DownloadSource source)
    {
        return _helper.GetLatestPackageAsync(majorVersion, platform, architecture, packageType, source);
    }

    public Task<JavaPackageInfo?> GetLatestPackageWithFallbackAsync(int majorVersion, JavaPlatform platform, JavaArchitecture architecture, JavaPackageType packageType, params DownloadSource[] sources)
    {
        return _helper.GetLatestPackageWithFallbackAsync(majorVersion, platform, architecture, packageType, sources);
    }
}
