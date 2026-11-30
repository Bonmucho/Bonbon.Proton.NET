using JetBrains.Annotations;

namespace Bonbon.Proton.Drive;

/// <summary>
/// Configures how the Proton Drive command line interface is located and invoked.
/// </summary>
/// <remarks>
/// All settings have portable defaults. No machine specific path, credential or token is baked into the assembly.
/// </remarks>
[PublicAPI]
public sealed record ProtonDriveOptions
{
    /// <summary>
    /// The default file name of the Proton Drive command line interface.
    /// </summary>
    public const string DefaultExecutableName = "proton-drive";

    /// <summary>
    /// The default name of the environment variable that overrides the executable path.
    /// </summary>
    public const string DefaultExecutablePathVariable = "PROTON_DRIVE_CLI_PATH";

    /// <summary>
    /// The default name of the environment variable that provides the <c>PATH</c> directories.
    /// </summary>
    public const string DefaultPathVariable = "PATH";

    /// <summary>
    /// Gets the file name of the executable without any platform specific extension.
    /// </summary>
    /// <value>The file name of the executable.</value>
    public string ExecutableName { get; init; } = DefaultExecutableName;

    /// <summary>
    /// Gets the explicit path of the executable.
    /// </summary>
    /// <value>The explicit executable path, or <see langword="null"/> to rely on discovery.</value>
    public string? ExecutablePath { get; init; }

    /// <summary>
    /// Gets the name of the environment variable that overrides the executable path.
    /// </summary>
    /// <remarks>
    /// Set this property to <see langword="null"/> to disable the environment variable lookup.
    /// </remarks>
    /// <value>The environment variable name, or <see langword="null"/> when the lookup is disabled.</value>
    public string? ExecutablePathVariable { get; init; } = DefaultExecutablePathVariable;

    /// <summary>
    /// Gets additional directories that are searched before the <c>PATH</c> directories.
    /// </summary>
    /// <remarks>
    /// Tilde prefixes and environment variables such as <c>%LOCALAPPDATA%</c> or <c>$HOME</c> are expanded.
    /// </remarks>
    /// <value>The additional search directories.</value>
    public IReadOnlyList<string> SearchDirectories { get; init; } = [];

    /// <summary>
    /// Gets the directories that are searched after <see cref="SearchDirectories"/>.
    /// </summary>
    /// <remarks>
    /// When this property is <see langword="null"/>, the directories of <see cref="PathVariableName"/> are used.
    /// Set it to an empty list to skip the <c>PATH</c> lookup entirely.
    /// </remarks>
    /// <value>The <c>PATH</c> directories, or <see langword="null"/> to read them from the environment.</value>
    public IReadOnlyList<string>? PathDirectories { get; init; }

    /// <summary>
    /// Gets the name of the environment variable that provides the <c>PATH</c> directories.
    /// </summary>
    /// <value>The environment variable name of the <c>PATH</c> directories.</value>
    public string PathVariableName { get; init; } = DefaultPathVariable;

    /// <summary>
    /// Gets a value indicating whether the application directory is searched last.
    /// </summary>
    /// <value><see langword="true"/> when the application directory is searched; otherwise, <see langword="false"/>.</value>
    public bool IncludeApplicationDirectory { get; init; } = true;

    /// <summary>
    /// Gets the working directory of the executed process.
    /// </summary>
    /// <value>The working directory, or <see langword="null"/> to use the current working directory.</value>
    public string? WorkingDirectory { get; init; }

    /// <summary>
    /// Gets environment variables that are applied to every executed process.
    /// </summary>
    /// <value>The environment variable overrides. A value of <see langword="null"/> removes the variable.</value>
    public IReadOnlyDictionary<string, string?>? EnvironmentVariables { get; init; }

    /// <summary>
    /// Gets the maximum duration of a single command.
    /// </summary>
    /// <value>The timeout, or <see langword="null"/> to run without a timeout.</value>
    public TimeSpan? CommandTimeout { get; init; }

    /// <summary>
    /// Gets a value indicating whether the verbose flag is passed to the executable.
    /// </summary>
    /// <remarks>
    /// The executable writes verbose diagnostics to the standard output. Commands whose output is parsed as JSON
    /// therefore never receive the flag, because the diagnostics would corrupt the payload.
    /// </remarks>
    /// <value><see langword="true"/> when verbose diagnostics are requested; otherwise, <see langword="false"/>.</value>
    public bool Verbose { get; init; }

    /// <summary>
    /// Gets a callback that receives every line written to the standard output.
    /// </summary>
    /// <remarks>
    /// Transfer commands report their progress through this callback. The callback may run on a background thread.
    /// </remarks>
    /// <value>The callback, or <see langword="null"/> when the output is only captured.</value>
    public Action<string>? StandardOutputLineHandler { get; init; }

    /// <summary>
    /// Gets a callback that receives every line written to the standard error.
    /// </summary>
    /// <value>The callback, or <see langword="null"/> when the output is only captured.</value>
    public Action<string>? StandardErrorLineHandler { get; init; }
}
