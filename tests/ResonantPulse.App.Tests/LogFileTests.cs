using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ResonantPulse.App.Tests;

[TestClass]
public sealed class LogFileTests
{
    [TestMethod]
    public void TheLogIsCappedByMovingTheFullFileAside()
    {
        var folder = Path.Combine(Path.GetTempPath(), "ResonantPulse-AppTests-" + Guid.NewGuid().ToString("N"));
        try
        {
            var path = Path.Combine(folder, "Logs", "app.log");
            const long limit = 1000;
            for (var entry = 0; entry < 25; entry++)
                LogFile.Append(path, $"entry {entry:D2} " + new string('x', 90), limit);

            var current = File.ReadAllText(path);
            var older = File.ReadAllText(path + ".1");
            Assert.AreEqual(2, Directory.GetFiles(Path.GetDirectoryName(path)!).Length, "The log is one file and the one before it.");
            Assert.IsTrue(new FileInfo(path).Length < limit + 200, "A file past the limit takes no more entries.");
            Assert.IsTrue(current.Contains("entry 24"), "The newest entry is in the log.");
            Assert.IsFalse(current.Contains("entry 19"), "The entries that were there when the file filled up moved aside.");
            Assert.IsTrue(older.Contains("entry 19"), "The entries before the last move are in the older file.");
            Assert.IsFalse((older + current).Contains("entry 09"), "The oldest entries are given up, so the log cannot grow without end.");
        }
        finally { if (Directory.Exists(folder)) Directory.Delete(folder, true); }
    }

    [TestMethod]
    public void ASmallLogJustGrows()
    {
        var folder = Path.Combine(Path.GetTempPath(), "ResonantPulse-AppTests-" + Guid.NewGuid().ToString("N"));
        try
        {
            var path = Path.Combine(folder, "app.log");
            LogFile.Append(path, "first");
            LogFile.Append(path, "second");
            CollectionAssert.AreEqual(new[] { "first", "second" }, File.ReadAllLines(path));
            Assert.IsFalse(File.Exists(path + ".1"));
        }
        finally { if (Directory.Exists(folder)) Directory.Delete(folder, true); }
    }
}
