using JetBrains.Annotations;

namespace Bonbon.Proton;

/// <summary>
/// The exception that is thrown when the output of a command line interface cannot be parsed.
/// </summary>
[PublicAPI]
public sealed class ProtonOutputParseException : ProtonCliException
{
    private const int MaxOutputLength = 4096;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProtonOutputParseException"/> class.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="commandLine">The command line that produced the unparsable output.</param>
    /// <param name="output">The output that could not be parsed.</param>
    /// <param name="innerException">The exception that caused this error.</param>
    public ProtonOutputParseException(string message, string commandLine, string output, Exception? innerException = null)
        : base(message, innerException)
    {
        CommandLine = commandLine;
        Output = output;
    }

    /// <summary>
    /// Gets a truncated version of <see cref="Output"/> that is safe to embed in a log message.
    /// </summary>
    /// <value>The truncated output.</value>
    public string TruncatedOutput => Output.Length <= MaxOutputLength ? Output : Output[..MaxOutputLength];

    /// <summary>
    /// Gets the command line that produced the unparsable output.
    /// </summary>
    /// <value>The affected command line.</value>
    public string CommandLine { get; }

    /// <summary>
    /// Gets the output that could not be parsed.
    /// </summary>
    /// <value>The unparsable output.</value>
    public string Output { get; }
}
