namespace Qomicex.Core.Debugger.Infrastructure;

internal sealed class ParsedCommand
{
    public required IReadOnlyList<string> CommandSegments { get; init; }
    public required IReadOnlyDictionary<string, string> Options { get; init; }
    public required IReadOnlyList<string> Positionals { get; init; }

    public bool TryGetOption(string name, out string value) => Options.TryGetValue(name, out value!);
}
