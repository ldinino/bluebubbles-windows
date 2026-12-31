using BlueBubbles.Core.Services;
using BlueBubbles.Core.Utils;
using global::Windows.Storage;
using global::Windows.System;

namespace BlueBubbles.Windows.Helpers;

/// <summary>The one place a file is handed to Windows to open.</summary>
internal static class ExternalFileOpener
{
    /// <summary>Opens the file in its default app, or shows it in its folder when its type must not
    /// be launched.</summary>
    public static async Task OpenAsync(string path)
    {
        try
        {
            if (FileLaunchPolicy.IsDangerous(path))
            {
                await ShowInFolderAsync(path);
                return;
            }

            var file = await StorageFile.GetFileFromPathAsync(Path.GetFullPath(path));
            await Launcher.LaunchFileAsync(file);
        }
        catch (Exception ex)
        {
            AppLog.Warn(LogCategory.Ui, $"Could not open a file: {ex.GetType().Name}");
        }
    }

    public static async Task ShowInFolderAsync(string path)
    {
        try
        {
            var fullPath = Path.GetFullPath(path);
            var options = new FolderLauncherOptions();
            options.ItemsToSelect.Add(await StorageFile.GetFileFromPathAsync(fullPath));
            await Launcher.LaunchFolderPathAsync(Path.GetDirectoryName(fullPath), options);
        }
        catch (Exception ex)
        {
            AppLog.Warn(LogCategory.Ui, $"Could not show a file in its folder: {ex.GetType().Name}");
        }
    }
}
