using JetBrains.Annotations;

namespace Bonbon.Proton.Execution;

/// <summary>
/// Describes a single invocation of a Proton command line interface executable.
/// </summary>
[PublicAPI]
public sealed record ProtonProcessInvocation
{
    /// <summary>
    /// Gets the executable path together with all arguments as a single, human readable command line.
    /// </summary>
    /// <value>The formatted command line.</value>
    public string CommandLine => ProtonCommandLineFormatter.Format(ExecutablePath, Arguments);

    /// <summary>
    /// Gets the absolute path of the executable.
    /// </summary>
    /// <value>The absolute path of the executable.</value>
    public required string ExecutablePath { get; init; }

    /// <summary>
    /// Gets the arguments that are passed to the executable without any quoting.
    /// </summary>
    /// <value>The arguments of the invocation.</value>
    public IReadOnlyList<string> Arguments { get; init; } = [];

    /// <summary>
    /// Gets the working directory of the process.
    /// </summary>
    /// <value>The working directory, or <see langword="null"/> to use the current working directory.</value>
    public string? WorkingDirectory { get; init; }

    /// <summary>
    /// Gets environment variables that are applied to the process.
    /// </summary>
    /// <value>
    /// The environment variable overrides. A value of <see langword="null"/> removes the variable.
    /// </value>
    public IReadOnlyDictionary<string, string?>? EnvironmentVariables { get; init; }

    /// <summary>
    /// Gets the text that is written to the standard input of the process.
    /// </summary>
    /// <value>The standard input text, or <see langword="null"/> to close the standard input immediately.</value>
    public string? StandardInput { get; init; }

    /// <summary>
    /// Gets a value indicating whether the process inherits the standard input of the current process.
    /// </summary>
    /// <remarks>
    /// Interactive commands such as <c>auth login</c> require an inherited standard input. All other commands
    /// should run with a closed standard input so that the executable can never block while waiting for a prompt.
    /// </remarks>
    /// <value><see langword="true"/> when the standard input is inherited; otherwise, <see langword="false"/>.</value>
    public bool InheritStandardInput { get; init; }

    /// <summary>
    /// Gets the maximum duration of the invocation.
    /// </summary>
    /// <value>The timeout, or <see langword="null"/> to run without a timeout.</value>
    public TimeSpan? Timeout { get; init; }

    /// <summary>
    /// Gets a callback that is invoked for every line written to the standard output.
    /// </summary>
    /// <value>The callback, or <see langword="null"/> when the standard output is only captured.</value>
    public Action<string>? StandardOutputLineHandler { get; init; }

    /// <summary>
    /// Gets a callback that is invoked for every line written to the standard error.
    /// </summary>
    /// <value>The callback, or <see langword="null"/> when the standard error is only captured.</value>
    public Action<string>? StandardErrorLineHandler { get; init; }
}
