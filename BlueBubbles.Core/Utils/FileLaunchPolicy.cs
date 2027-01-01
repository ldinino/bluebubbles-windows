using System.Runtime.InteropServices;

namespace BlueBubbles.Core.Utils;

/// <summary>Decides what Windows may be asked to do with a file, going by its extension.</summary>
public static class FileLaunchPolicy
{
    // Listed so the answer does not depend on the machine's registry, and because AssocIsDangerous
    // does not flag .search-ms. AssocIsDangerous covers the types not listed here.
    private static readonly HashSet<string> NeverLaunched = new(StringComparer.OrdinalIgnoreCase)
    {
        ".bat", ".exe", ".hta", ".iso", ".js", ".library-ms", ".lnk", ".msi", ".ps1",
        ".search-ms", ".settingcontent-ms", ".url", ".vbs", ".vhdx",
    };

    private static readonly HashSet<string> VideoExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".3g2", ".3gp", ".avi", ".m4v", ".mkv", ".mov", ".mp4", ".mpeg", ".mpg", ".webm", ".wmv",
    };

    /// <summary>True for a file that is never launched, only shown in its folder.</summary>
    public static bool IsDangerous(string path)
    {
        var extension = ExtensionOf(path);
        return extension.Length > 0
               && (NeverLaunched.Contains(extension) || AssocIsDangerous(extension));
    }

    public static bool IsVideoFile(string path) => VideoExtensions.Contains(ExtensionOf(path));

    // GetFullPath drops trailing dots and spaces, as Windows does when it opens the file.
    private static string ExtensionOf(string path) => Path.GetExtension(Path.GetFullPath(path));

    [DllImport("shlwapi.dll", CharSet = CharSet.Unicode)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool AssocIsDangerous(string pszAssoc);
}
