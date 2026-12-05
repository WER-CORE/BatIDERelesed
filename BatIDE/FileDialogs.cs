using Avalonia.Controls;
using Avalonia.Platform.Storage;
using System.Configuration;

namespace BatIDE;

internal static class FileDialogs
{
    private static readonly FilePickerFileType BatchFiles = new("Bat Files")
    {
        Patterns = ["*.bat"]
    };

    public static async Task<string?> SelectProjectAsync(Window owner, bool create)
    {
        IStorageFile? file;

        if (create)
        {
            file = await owner.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Save As",
                DefaultExtension = "bat",
                FileTypeChoices = [BatchFiles],
                ShowOverwritePrompt = true
            });
        }
        else
        {
            var files = await owner.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Open",
                FileTypeFilter = [BatchFiles]
            });
            file = files.FirstOrDefault();
        }

        using (file)
        {
            if (file is null)
            {
                return null;
            }

            var path = file.TryGetLocalPath() ?? throw new IOException("Please select a local batch file.");
            if (create)
            {
                File.WriteAllText(path, string.Empty);
            }

            Settings1.Default.path = path;
            Settings1.Default.name = Path.GetFileName(path);
            Settings1.Default.Save();
            return path;
        }
    }

    public static bool IsFileError(Exception error)
    {
        return error is IOException or UnauthorizedAccessException or ConfigurationErrorsException;
    }
}
