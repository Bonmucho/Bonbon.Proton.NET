using System.Text;
using JetBrains.Annotations;

namespace Bonbon.Proton.Drive.FileSystem;

/// <summary>
/// Represents a POSIX style remote path of Proton Drive.
/// </summary>
/// <remarks>
/// Proton Drive always uses POSIX paths, regardless of the host operating system.
/// Use this type to build paths, because it escapes node names that contain a forward slash.
/// </remarks>
[PublicAPI]
public sealed record ProtonRemotePath
{
    /// <summary>
    /// Gets the top level section that lists all available sections.
    /// </summary>
    /// <value>The virtual root of Proton Drive.</value>
    public static ProtonRemotePath Root { get; } = new("/");

    /// <summary>
    /// Gets the section that contains the files of the current user.
    /// </summary>
    /// <value>The <c>/my-files</c> section.</value>
    public static ProtonRemotePath MyFiles { get; } = new("/my-files");

    /// <summary>
    /// Gets the section that contains the devices of the current user.
    /// </summary>
    /// <value>The <c>/devices</c> section.</value>
    public static ProtonRemotePath Devices { get; } = new("/devices");

    /// <summary>
    /// Gets the section that contains the nodes the current user shares with others.
    /// </summary>
    /// <value>The <c>/shared-by-me</c> section.</value>
    public static ProtonRemotePath SharedByMe { get; } = new("/shared-by-me");

    /// <summary>
    /// Gets the section that contains the nodes others share with the current user.
    /// </summary>
    /// <value>The <c>/shared-with-me</c> section.</value>
    public static ProtonRemotePath SharedWithMe { get; } = new("/shared-with-me");

    /// <summary>
    /// Gets the section that contains the trashed nodes of the current user.
    /// </summary>
    /// <value>The <c>/trash</c> section.</value>
    public static ProtonRemotePath Trash { get; } = new("/trash");

    /// <summary>
    /// Gets a value indicating whether this instance addresses the virtual root.
    /// </summary>
    /// <value><see langword="true"/> when the path is <c>/</c>; otherwise, <see langword="false"/>.</value>
    public bool IsRoot => Value == "/";

    /// <summary>
    /// Gets the POSIX style path that is passed to the command line interface.
    /// </summary>
    /// <value>The escaped remote path.</value>
    public string Value { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ProtonRemotePath"/> class.
    /// </summary>
    /// <param name="value">The absolute POSIX style remote path, for example <c>/my-files/report.txt</c>.</param>
    /// <exception cref="ArgumentException">The path is empty, relative or contains invalid characters.</exception>
    public ProtonRemotePath(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);

        if (value[0] != '/')
        {
            throw new ArgumentException("A remote path must start with '/'.", nameof(value));
        }

        if (value.Contains('\0'))
        {
            throw new ArgumentException("A remote path must not contain a null character.", nameof(value));
        }

        Value = value;
    }

    /// <summary>
    /// Appends the specified node names to this path.
    /// </summary>
    /// <param name="names">The node names to append. Forward slashes are escaped.</param>
    /// <returns>The combined remote path.</returns>
    /// <exception cref="ArgumentException">One of the names is empty or contains invalid characters.</exception>
    public ProtonRemotePath Combine(params ReadOnlySpan<string> names)
    {
        if (names.IsEmpty)
        {
            return this;
        }

        var builder = new StringBuilder(Value);

        foreach (var name in names)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);

            if (name.Contains('\0'))
            {
                throw new ArgumentException("A node name must not contain a null character.", nameof(names));
            }

            if (builder[^1] != '/')
            {
                builder.Append('/');
            }

            builder.Append(name.AsSpan().IndexOf('/') >= 0 ? name.Replace("/", "\\/", StringComparison.Ordinal) : name);
        }

        return new ProtonRemotePath(builder.ToString());
    }

    /// <inheritdoc />
    public override string ToString()
    {
        return Value;
    }
}
