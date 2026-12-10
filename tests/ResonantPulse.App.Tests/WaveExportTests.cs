using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ResonantPulse.App.Tests;

[TestClass]
public sealed class WaveExportTests
{
    private static string NewFolder()
    {
        var folder = Path.Combine(Path.GetTempPath(), "ResonantPulse-AppTests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        return folder;
    }

    [TestMethod]
    public void AManifestIsAskedAboutOnlyWhenTheSaveDialogDidNotAskAboutTheWav()
    {
        var folder = NewFolder();
        try
        {
            var wave = Path.Combine(folder, "take.wav");
            var manifest = WaveExport.ManifestPath(wave);
            Assert.AreEqual(wave + ".manifest.json", manifest);

            Assert.IsFalse(WaveExport.ReplacesManifestUnasked(wave), "Nothing is replaced when there is no manifest.");

            File.WriteAllText(manifest, "{}");
            Assert.IsTrue(WaveExport.ReplacesManifestUnasked(wave), "A manifest beside a WAV that is not there is replaced unasked.");

            File.WriteAllBytes(wave, []);
            Assert.IsTrue(WaveExport.ReplacesManifestUnasked(wave), "The dialog makes an empty file for a new name and asks nothing.");

            File.WriteAllBytes(wave, [1, 2, 3]);
            Assert.IsFalse(WaveExport.ReplacesManifestUnasked(wave), "A WAV that holds something was confirmed in the dialog, and the manifest belongs to it.");
        }
        finally { Directory.Delete(folder, true); }
    }

    [TestMethod]
    public void DecliningRemovesOnlyTheEmptyFileTheDialogMade()
    {
        var folder = NewFolder();
        try
        {
            var opened = DateTime.UtcNow.AddSeconds(-1);

            var placeholder = Path.Combine(folder, "new.wav");
            File.WriteAllBytes(placeholder, []);
            WaveExport.RemovePlaceholder(placeholder, opened);
            Assert.IsFalse(File.Exists(placeholder), "The empty file that the dialog made stayed behind.");

            var older = Path.Combine(folder, "older.wav");
            File.WriteAllBytes(older, []);
            WaveExport.RemovePlaceholder(older, DateTime.UtcNow.AddHours(1));
            Assert.IsTrue(File.Exists(older), "An empty file that was there before the dialog was opened was removed.");

            var filled = Path.Combine(folder, "filled.wav");
            File.WriteAllBytes(filled, [1]);
            WaveExport.RemovePlaceholder(filled, opened);
            Assert.IsTrue(File.Exists(filled), "A WAV that holds something was removed.");

            WaveExport.RemovePlaceholder(Path.Combine(folder, "absent.wav"), opened);
        }
        finally { Directory.Delete(folder, true); }
    }
}
