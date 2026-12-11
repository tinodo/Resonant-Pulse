namespace ResonantPulse.App;

/// <summary>
/// The diagnostics log is a text file that only ever grows, so it is capped: once it holds the limit, the next entry begins a new file and
/// the full one stays beside it as <c>app.log.1</c> (the one before that is replaced). The log never holds more than about twice the limit.
/// </summary>
internal static class LogFile
{
    internal const long DefaultLimitBytes = 1024 * 1024;

    private static readonly object Gate = new();

    /// <summary>
    /// Adds <paramref name="entry"/> as a line of the log at <paramref name="path"/>. The caller decides what to do with an error of the
    /// file system: the log must never be the reason the app stops.
    /// </summary>
    internal static void Append(string path, string entry, long limitBytes = DefaultLimitBytes)
    {
        lock (Gate)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            var current = new FileInfo(path);
            if (current.Exists && current.Length >= limitBytes) File.Move(path, path + ".1", overwrite: true);
            File.AppendAllText(path, entry + Environment.NewLine);
        }
    }
}
