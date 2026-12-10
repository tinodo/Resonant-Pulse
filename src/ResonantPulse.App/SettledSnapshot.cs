namespace ResonantPulse.App;

/// <summary>
/// A copy of the project for a Save or an export is taken only once everything the person did has landed in it. A field commits when it
/// loses the focus and a tempo is stepped a little later, so a command pressed straight after typing would otherwise copy the project
/// without the value that was just typed. In order: the field that still has the focus is committed (and what that sets going has
/// begun), the tempo that is being stepped has arrived, every edit that was asked for has been applied, and only then is the copy taken.
/// </summary>
internal static class SettledSnapshot
{
    /// <summary>
    /// Returns when every change asked for before the call has been applied. <paramref name="commitFocusedField"/> completes once the
    /// commit of the field has had its turn (focus events are delivered through the dispatcher), and <paramref name="tempoSettled"/> is
    /// read only after that, because the commit can start a tempo change of its own. A cancelled wait ends with
    /// <see cref="OperationCanceledException"/> and takes nothing.
    /// </summary>
    internal static async Task SettleAsync(Func<Task> commitFocusedField, Func<Task> tempoSettled,
        Func<CancellationToken, Task> editsApplied, CancellationToken cancel)
    {
        cancel.ThrowIfCancellationRequested();
        await commitFocusedField().WaitAsync(cancel);
        await tempoSettled().WaitAsync(cancel);
        await editsApplied(cancel);
        cancel.ThrowIfCancellationRequested();
    }

    /// <summary>Settles as <see cref="SettleAsync"/>, then takes the copy, with nothing awaited in between.</summary>
    internal static async Task<T> TakeAsync<T>(Func<Task> commitFocusedField, Func<Task> tempoSettled,
        Func<CancellationToken, Task> editsApplied, Func<T> copy, CancellationToken cancel)
    {
        await SettleAsync(commitFocusedField, tempoSettled, editsApplied, cancel);
        return copy();
    }
}
