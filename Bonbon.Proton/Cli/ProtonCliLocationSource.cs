using JetBrains.Annotations;

namespace Bonbon.Proton.Cli;

/// <summary>
/// Describes how the executable of a Proton command line interface was discovered.
/// </summary>
[PublicAPI]
public enum ProtonCliLocationSource
{
    /// <summary>The executable was configured explicitly by the consumer.</summary>
    ExplicitPath,

    /// <summary>The executable was configured through an environment variable.</summary>
    EnvironmentVariable,

    /// <summary>The executable was found in one of the configured search directories.</summary>
    SearchDirectory,

    /// <summary>The executable was found in one of the directories of the <c>PATH</c> environment variable.</summary>
    PathEnvironmentVariable,

    /// <summary>The executable was found next to the entry assembly of the current application.</summary>
    ApplicationDirectory,
}
