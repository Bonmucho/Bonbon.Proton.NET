using JetBrains.Annotations;

namespace Bonbon.Proton;

/// <summary>
/// The exception that is thrown when the executable of a command line interface cannot be started.
/// </summary>
[PublicAPI]
public sealed class ProtonProcessStartException : ProtonCliException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ProtonProcessStartException"/> class.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="commandLine">The command line that could not be started.</param>
    public ProtonProcessStartException(string message, string commandLine)
        : base(message)
    {
        CommandLine = commandLine;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ProtonProcessStartException"/> class.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="commandLine">The command line that could not be started.</param>
    /// <param name="innerException">The exception that caused this error.</param>
    public ProtonProcessStartException(string message, string commandLine, Exception? innerException)
        : base(message, innerException)
    {
        CommandLine = commandLine;
    }

    /// <summary>
    /// Gets the command line that could not be started.
    /// </summary>
    /// <value>The affected command line.</value>
    public string CommandLine { get; }
}
