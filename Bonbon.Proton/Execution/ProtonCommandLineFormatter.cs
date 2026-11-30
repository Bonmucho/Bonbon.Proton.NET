namespace Bonbon.Proton.Execution;

internal static class ProtonCommandLineFormatter
{
    public static string Format(string executablePath, IReadOnlyList<string> arguments)
    {
        if (arguments.Count == 0)
        {
            return Quote(executablePath);
        }

        var builder = new System.Text.StringBuilder(Quote(executablePath));

        foreach (var argument in arguments)
        {
            builder.Append(' ').Append(Quote(argument));
        }

        return builder.ToString();
    }

    private static string Quote(string value)
    {
        if (value.Length == 0)
        {
            return "\"\"";
        }

        var requiresQuoting = value.Any(character => char.IsWhiteSpace(character) || character == '"');

        return requiresQuoting ? $"\"{value.Replace("\"", "\\\"", StringComparison.Ordinal)}\"" : value;
    }
}
