using JetBrains.Annotations;

namespace Bonbon.Proton.Cli;

/// <summary>
/// Represents a located Proton command line interface executable.
/// </summary>
[PublicAPI]
public sealed record ProtonCliLocation
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ProtonCliLocation"/> class.
    /// </summary>
    /// <param name="filePath">The absolute path of the executable.</param>
    /// <param name="source">The discovery mechanism that produced this location.</param>
    public ProtonCliLocation(string filePath, ProtonCliLocationSource source)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        FilePath = filePath;
        Source = source;
    }

    /// <summary>
    /// Gets the absolute path of the executable.
    /// </summary>
    /// <value>The absolute path of the executable.</value>
    public string FilePath { get; }

    /// <summary>
    /// Gets the discovery mechanism that produced this location.
    /// </summary>
    /// <value>The discovery mechanism that produced this location.</value>
    public ProtonCliLocationSource Source { get; }

    /// <inheritdoc />
    public override string ToString()
    {
        return FilePath;
    }
}
