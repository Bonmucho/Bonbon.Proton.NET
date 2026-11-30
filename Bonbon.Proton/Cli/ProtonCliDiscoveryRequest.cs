using JetBrains.Annotations;

namespace Bonbon.Proton.Cli;

/// <summary>
/// Describes where a Proton command line interface executable is searched for.
/// </summary>
/// <remarks>
/// The lookup order is: <see cref="ExplicitPath"/>, <see cref="EnvironmentPathVariable"/>,
/// <see cref="SearchDirectories"/>, <see cref="PathDirectories"/> and finally the application directory.
/// The first entry wins. A configured path that does not exist is reported as an error instead of being skipped,
/// because an explicit configuration must not silently fall back to a different executable.
/// </remarks>
[PublicAPI]
public sealed record ProtonCliDiscoveryRequest
{
    /// <summary>
    /// Gets the file name of the executable without any platform specific extension, for example <c>proton-drive</c>.
    /// </summary>
    /// <value>The file name of the executable.</value>
    public required string ExecutableName { get; init; }

    /// <summary>
    /// Gets the path configured explicitly by the consumer.
    /// </summary>
    /// <value>The explicit path, or <see langword="null"/> when the consumer did not configure one.</value>
    public string? ExplicitPath { get; init; }

    /// <summary>
    /// Gets the path configured through an environment variable.
    /// </summary>
    /// <value>The path from the environment variable, or <see langword="null"/> when the variable is not set.</value>
    public string? EnvironmentPathVariable { get; init; }

    /// <summary>
    /// Gets the name of the environment variable that provided <see cref="EnvironmentPathVariable"/>.
    /// </summary>
    /// <value>The environment variable name, or <see langword="null"/> when no variable is used.</value>
    public string? EnvironmentVariableName { get; init; }

    /// <summary>
    /// Gets additional directories that are searched before the <c>PATH</c> directories.
    /// </summary>
    /// <value>The additional search directories.</value>
    public IReadOnlyList<string> SearchDirectories { get; init; } = [];

    /// <summary>
    /// Gets the directories of the <c>PATH</c> environment variable.
    /// </summary>
    /// <value>The directories of the <c>PATH</c> environment variable.</value>
    public IReadOnlyList<string> PathDirectories { get; init; } = [];

    /// <summary>
    /// Gets a value indicating whether the directory of the current application is searched last.
    /// </summary>
    /// <value><see langword="true"/> when the application directory is searched; otherwise, <see langword="false"/>.</value>
    public bool IncludeApplicationDirectory { get; init; } = true;
}
