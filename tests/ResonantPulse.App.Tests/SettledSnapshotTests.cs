using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ResonantPulse.App.Tests;

[TestClass]
public sealed class SettledSnapshotTests
{
    [TestMethod]
    public async Task TheCopyIsTakenAfterTheFieldTheTempoAndTheQueuedEditsHaveLanded()
    {
        var state = 0;
        var copy = await SettledSnapshot.TakeAsync(
            () => state = 1,
            // Read after the field was committed: committing can start a tempo change of its own.
            () => Task.Run(async () => { await Task.Delay(20); state = state * 10 + 2; }),
            async _ => { await Task.Delay(20); state = state * 10 + 3; },
            () => state, CancellationToken.None);
        Assert.AreEqual(123, copy);
    }

    [TestMethod]
    public async Task AnEditThatIsStillQueuedKeepsTheCopyWaiting()
    {
        var applied = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var taken = false;
        var pending = SettledSnapshot.TakeAsync(() => { }, () => Task.CompletedTask, _ => applied.Task,
            () => { taken = true; return 1; }, CancellationToken.None);
        await Task.Delay(100);
        Assert.IsFalse(taken, "The copy was taken while an edit was still queued.");
        Assert.IsFalse(pending.IsCompleted);
        applied.SetResult();
        Assert.AreEqual(1, await pending.WaitAsync(TimeSpan.FromSeconds(10)));
        Assert.IsTrue(taken);
    }

    [TestMethod]
    public async Task ACancelledWaitTakesNoCopy()
    {
        var taken = false;
        using var cancel = new CancellationTokenSource();
        var never = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var pending = SettledSnapshot.TakeAsync(() => { }, () => never.Task, _ => Task.CompletedTask,
            () => { taken = true; return 0; }, cancel.Token);
        await cancel.CancelAsync();
        await Assert.ThrowsAsync<OperationCanceledException>(() => pending);
        Assert.IsFalse(taken);

        // Already cancelled: not even the field is committed.
        var committed = false;
        await Assert.ThrowsAsync<OperationCanceledException>(() => SettledSnapshot.SettleAsync(
            () => committed = true, () => Task.CompletedTask, _ => Task.CompletedTask, cancel.Token));
        Assert.IsFalse(committed);
    }
}
