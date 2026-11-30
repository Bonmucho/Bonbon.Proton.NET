using JetBrains.Annotations;

namespace Bonbon.Proton;

/// <summary>
/// Base exception for every failure reported by a Proton command line interface wrapper.
/// </summary>
[PublicAPI]
public class ProtonCliException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ProtonCliException"/> class.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public ProtonCliException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ProtonCliException"/> class.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception that caused this error.</param>
    public ProtonCliException(string message, Exception? innerException)
        : base(message, innerException)
    {
    }
}
