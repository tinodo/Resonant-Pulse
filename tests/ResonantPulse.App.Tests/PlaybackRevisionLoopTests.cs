using Microsoft.VisualStudio.TestTools.UnitTesting;
using ResonantPulse.App.Audio;
using ResonantPulse.App.Localization;
using ResonantPulse.Core;

namespace ResonantPulse.App.Tests;

[TestClass]
public sealed class PlaybackRevisionLoopTests
{
    private static PulseDocument WithLanes(params double[] cycles) => new()
    {
        Settings = new() { CountInBars = 0 },
        Lanes = cycles.Select(cycle => new RhythmLane { Pulses = 1, CycleQuarters = cycle }).ToList()
    };

    [TestMethod]
    public void LanesThatComeBackTogetherWithinTheLimitCanLoop()
    {
        Assert.IsTrue(PlaybackRevision.CanLoop(new PulseDocument()));
        Assert.IsTrue(PlaybackRevision.CanLoop(WithLanes(3, 5, 7)), "105 bars");
        Assert.IsTrue(PlaybackRevision.CanLoop(WithLanes(4, 4096)), "1024 bars");
    }

    [TestMethod]
    public void LanesThatOnlyComeBackTogetherAfterMoreThan4096BarsCannotLoopAndStartRefusesThem()
    {
        var tooLong = WithLanes(3, 5, 7, 11, 13);
        Assert.IsFalse(PlaybackRevision.CanLoop(tooLong), "15015 bars");
        var refusal = Assert.ThrowsExactly<ArgumentException>(() => PlaybackRevision.EnsureCanLoop(tooLong));
        Assert.AreEqual(Text.Get("CycleLimit"), refusal.Message);
        // Start builds the revision, and says the same.
        var start = Assert.ThrowsExactly<ArgumentException>(() => new PlaybackRevision(tooLong, 8000));
        Assert.AreEqual(Text.Get("CycleLimit"), start.Message);
        PlaybackRevision.EnsureCanLoop(WithLanes(3, 5, 7));
    }

    [TestMethod]
    public void TheGapPatternCountsTowardsTheLimitToo()
    {
        var document = WithLanes(3, 5, 7);
        document.Settings.AudibleBars = 26;
        document.Settings.SilentBars = 27;
        Assert.IsFalse(PlaybackRevision.CanLoop(document), "53 bars with the 105 of the lanes: 5565 bars");
        document.Settings.AudibleBars = 2;
        document.Settings.SilentBars = 3;
        Assert.IsTrue(PlaybackRevision.CanLoop(document), "5 bars with the 105 of the lanes: still 105 bars");
    }

    [TestMethod]
    public void AProgramAlwaysLoopsBecauseItsSectionsCarryTheLength()
    {
        var document = WithLanes(3, 5, 7, 11, 13);
        document.Program = [new ProgramStep()];
        Assert.IsTrue(PlaybackRevision.CanLoop(document));
    }

    [TestMethod]
    public void TheCountInPlanAndTheBodyPlanEndUpWhereTheyBelong()
    {
        var revision = new PlaybackRevision(new PulseDocument(), 8000);
        Assert.IsTrue(revision.Initial.CountInFrames > 0, "The first plan starts with the count-in.");
        Assert.AreEqual(0L, revision.Body.CountInFrames, "The looping plan has none.");
        Assert.AreEqual(revision.Body.TotalFrames + revision.Initial.CountInFrames, revision.Initial.TotalFrames);
    }
}
