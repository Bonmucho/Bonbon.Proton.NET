using JetBrains.Annotations;

namespace Bonbon.Proton;

/// <summary>
/// The exception that is thrown when the executable of a Proton command line interface cannot be found.
/// </summary>
[PublicAPI]
public sealed class ProtonCliNotFoundException : ProtonCliException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ProtonCliNotFoundException"/> class.
    /// </summary>
    /// <param name="executableName">The file name of the executable that was searched for.</param>
    /// <param name="attemptedPaths">All paths that were probed.</param>
    public ProtonCliNotFoundException(string executableName, IReadOnlyList<string> attemptedPaths)
        : base(BuildMessage(executableName, attemptedPaths))
    {
        ExecutableName = executableName;
        AttemptedPaths = attemptedPaths;
    }

    /// <summary>
    /// Gets the file name of the executable that was searched for.
    /// </summary>
    /// <value>The file name of the executable.</value>
    public string ExecutableName { get; }

    /// <summary>
    /// Gets all paths that were probed.
    /// </summary>
    /// <value>The probed paths.</value>
    public IReadOnlyList<string> AttemptedPaths { get; }

    private static string BuildMessage(string executableName, IReadOnlyList<string> attemptedPaths)
    {
        if (attemptedPaths.Count == 0)
        {
            return $"The executable '{executableName}' could not be found. Configure the path explicitly or add it to the PATH environment variable.";
        }

        return $"The executable '{executableName}' could not be found. Probed paths: {string.Join(", ", attemptedPaths)}.";
    }
}
