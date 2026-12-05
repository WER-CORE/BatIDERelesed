using System.Diagnostics;
using System.Runtime.Versioning;

namespace BatIDE;

internal static class BatchFileRunner
{
    private const string BatchFileVariable = "BATIDE_BATCH_FILE";

    public static ProcessStartInfo CreateStartInfo(string path)
    {
        if (OperatingSystem.IsWindows())
        {
            return new ProcessStartInfo(path) { UseShellExecute = true };
        }

        if (!OperatingSystem.IsLinux() && !OperatingSystem.IsMacOS())
        {
            throw new InvalidOperationException("Batch files can be run on Windows, Linux, or macOS.");
        }

        var filename = Path.GetFileName(path);
        if (filename.IndexOfAny(['"', '<', '>', '|', ':', '\\', '?', '*']) >= 0 || filename.Any(character => character < ' '))
        {
            throw new InvalidOperationException("Rename the batch file to use a Windows-compatible filename.");
        }

        var wine = FindWine() ?? throw new InvalidOperationException(
            "Wine was not found. Install Wine or add the directory containing wine or wine64 to PATH.");

        var startInfo = new ProcessStartInfo(wine)
        {
            UseShellExecute = false,
            WorkingDirectory = Path.GetDirectoryName(path)!,
            ArgumentList = { "wineconsole.exe", "cmd.exe", "/d", "/v:off", "/s", "/c", $"%{BatchFileVariable}%" }
        };

        // Put the quoted filename in an environment variable so cmd doesn't expand % characters in it.
        startInfo.Environment[BatchFileVariable] = $"\".\\{filename}\"";
        return startInfo;
    }

    [UnsupportedOSPlatform("windows")]
    private static string? FindWine()
    {
        var path = Environment.GetEnvironmentVariable("PATH") ?? "";
        var directories = path.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
            .Concat(DefaultWineDirectories())
            .Where(Path.IsPathFullyQualified);

        foreach (var directory in directories)
        {
            foreach (var name in new[] { "wine", "wine64" })
            {
                var candidate = Path.Combine(directory, name);
                if (IsExecutable(candidate))
                {
                    return candidate;
                }
            }
        }

        return null;
    }

    private static IEnumerable<string> DefaultWineDirectories()
    {
        yield return "/usr/local/bin";
        yield return "/usr/bin";

        if (OperatingSystem.IsMacOS())
        {
            yield return "/opt/homebrew/bin";
            yield return "/opt/local/bin";

            var userApplications = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Applications");
            foreach (var channel in new[] { "Stable", "Devel", "Staging" })
            {
                var bundle = $"Wine {channel}.app/Contents/Resources/wine/bin";
                yield return Path.Combine("/Applications", bundle);
                yield return Path.Combine(userApplications, bundle);
            }
        }
        else
        {
            yield return "/opt/wine-stable/bin";
            yield return "/opt/wine-devel/bin";
            yield return "/opt/wine-staging/bin";
        }
    }

    [UnsupportedOSPlatform("windows")]
    private static bool IsExecutable(string path)
    {
        const UnixFileMode execute = UnixFileMode.UserExecute | UnixFileMode.GroupExecute | UnixFileMode.OtherExecute;
        if (!File.Exists(path))
        {
            return false;
        }

        try
        {
            return (File.GetUnixFileMode(path) & execute) != 0;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }
}
