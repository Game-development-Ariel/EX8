using UnityEngine;

/// <summary>
/// A task that is done when he took one thing: bread, water, a spade. When a guard takes it from him, the task has to be done again.
/// While he carries the thing, the journal says so.
/// </summary>
public class TakeTask : LevelTask
{
    [Tooltip("The thing to take")]
    [SerializeField] private Pickup thing;

    [SerializeField] private Carrier carrier;

    [Tooltip("Written after the title in the journal while the thing is on him")]
    [SerializeField] private string noteWhileCarried = " (on me, to bring to the cell)";

    public override bool IsDone => !thing.IsInItsPlace;

    public override string Note => carrier.Has(thing) ? noteWhileCarried : "";
}
