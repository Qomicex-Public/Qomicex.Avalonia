using System.Text;

namespace Qomicex.Core.Debugger.Infrastructure;

internal static class ArgumentParser
{
    public static ParsedCommand Parse(string[] args)
    {
        var commandSegments = new List<string>();
        var options = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var positionals = new List<string>();

        var index = 0;
        while (index < args.Length && !args[index].StartsWith("--", StringComparison.Ordinal))
        {
            commandSegments.Add(args[index]);
            index++;
        }

        while (index < args.Length)
        {
            var current = args[index];
            if (!current.StartsWith("--", StringComparison.Ordinal))
            {
                positionals.Add(current);
                index++;
                continue;
            }

            var key = current[2..];
            if (string.IsNullOrWhiteSpace(key))
            {
                throw new ArgumentException("Option name cannot be empty.");
            }

            if (index + 1 >= args.Length || args[index + 1].StartsWith("--", StringComparison.Ordinal))
            {
                options[key] = "true";
                index++;
            }
            else
            {
                options[key] = args[index + 1];
                index += 2;
            }
        }

        return new ParsedCommand
        {
            CommandSegments = commandSegments,
            Options = options,
            Positionals = positionals,
        };
    }

    public static string[] Tokenize(string input)
    {
        var tokens = new List<string>();
        var current = new StringBuilder();
        var inQuotes = false;

        foreach (var ch in input)
        {
            if (ch == '"')
            {
                inQuotes = !inQuotes;
                continue;
            }

            if (char.IsWhiteSpace(ch) && !inQuotes)
            {
                if (current.Length > 0)
                {
                    tokens.Add(current.ToString());
                    current.Clear();
                }

                continue;
            }

            current.Append(ch);
        }

        if (inQuotes)
        {
            throw new ArgumentException("Unterminated quoted string.");
        }

        if (current.Length > 0)
        {
            tokens.Add(current.ToString());
        }

        return [.. tokens];
    }
}
