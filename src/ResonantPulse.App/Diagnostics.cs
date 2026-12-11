namespace ResonantPulse.App;

internal static class Diagnostics
{
    public static string LogPath { get; } = Path.Combine(Storage.LocalWorkspace.DefaultRoot(), "Logs", "app.log");

    public static void Write(string message, Exception? exception = null)
    {
        var entry = $"{DateTimeOffset.UtcNow:O} {message}{Environment.NewLine}{exception}";
        System.Diagnostics.Debug.WriteLine(entry);
        Console.Error.WriteLine(entry);
        try
        {
            // Local diagnostics only. Never uploaded automatically.
            LogFile.Append(LogPath, entry);
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}
