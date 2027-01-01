using BlueBubbles.Core.Services;

namespace BlueBubbles.Core.Utils;

/// <summary>
/// The Zone.Identifier stream Windows uses to tell that a file came from the internet. SmartScreen,
/// Office Protected View and the shell act on it.
/// </summary>
public static class MarkOfTheWeb
{
    private const string Stream = ":Zone.Identifier";

    /// <summary>Marks <paramref name="path"/> as internet-zone content. A file that already has a
    /// mark keeps it.</summary>
    public static void Apply(string path)
    {
        if (string.IsNullOrEmpty(path)) return;
        try
        {
            if (!File.Exists(path + Stream))
                File.WriteAllText(path + Stream, "[ZoneTransfer]\r\nZoneId=3\r\n");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // A file system without streams, or a read-only file.
            AppLog.Warn(LogCategory.App, $"Could not mark a file as downloaded: {ex.GetType().Name}");
        }
    }
}
