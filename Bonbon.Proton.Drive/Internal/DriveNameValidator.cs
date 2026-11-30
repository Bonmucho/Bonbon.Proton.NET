namespace Bonbon.Proton.Drive.Internal;

internal static class DriveNameValidator
{
    public static void ValidateNodeName(string name, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("A node name must not be empty.", parameterName);
        }

        if (name.Contains('/'))
        {
            throw new ArgumentException("A node name must not contain a forward slash.", parameterName);
        }

        if (name.Contains('\0'))
        {
            throw new ArgumentException("A node name must not contain a null character.", parameterName);
        }
    }
}
