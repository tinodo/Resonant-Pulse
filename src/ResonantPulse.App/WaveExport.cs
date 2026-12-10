namespace ResonantPulse.App;

/// <summary>
/// What the Library page decides about saving the project as a WAV, apart from the window. A WAV is written together with
/// <c>name.wav.manifest.json</c>, the file that records how it was made (Core's <c>WaveExporter</c> installs the pair together).
/// </summary>
internal static class WaveExport
{
    internal static string ManifestPath(string wavePath) => wavePath + ".manifest.json";

    /// <summary>
    /// True when exporting the WAV at <paramref name="wavePath"/> would replace a manifest that nobody was asked about. The save dialog
    /// asks about the WAV only, and only when it already holds something (it makes a new, empty file for a new name and asks nothing),
    /// so a manifest that stays behind a WAV that was deleted, or that sits beside a new name, is asked about by the page.
    /// </summary>
    internal static bool ReplacesManifestUnasked(string wavePath)
    {
        if (!File.Exists(ManifestPath(wavePath))) return false;
        var wave = new FileInfo(wavePath);
        return !wave.Exists || wave.Length == 0;
    }

    /// <summary>
    /// Removes the empty file that the save dialog made for a new name when the export does not go on (the question about the manifest
    /// was declined), so that declining costs nothing. A file that was there before the dialog was opened at
    /// <paramref name="dialogOpenedUtc"/>, or that holds anything, is left alone. A file that cannot be removed is the caller's to report
    /// (<see cref="IOException"/> or <see cref="UnauthorizedAccessException"/>).
    /// </summary>
    internal static void RemovePlaceholder(string wavePath, DateTime dialogOpenedUtc)
    {
        var wave = new FileInfo(wavePath);
        if (wave.Exists && wave.Length == 0 && wave.CreationTimeUtc >= dialogOpenedUtc) wave.Delete();
    }
}
