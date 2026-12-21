using UnityEngine;

/// <summary>
/// One task of a level, like a heading in the hero's journal ("Don't starve", "We need light").
/// It holds the words, what the hero thinks and how much hope he gets when it is done, and where it is in the tunnel.
/// When it is done is decided by the scripts that inherit from it: something was used, things were hidden under the
/// mattress, or enough meters were dug.
/// </summary>
public abstract class LevelTask : MonoBehaviour
{
    [Tooltip("The heading in the journal, shown in the list of tasks")]
    [SerializeField] private string title;

    [Tooltip("How to do the task, shown under it in the list while it is the next one. Can be empty")]
    [SerializeField] private string hint;

    [Tooltip("The hero's thought when the task is done")]
    [TextArea]
    [SerializeField] private string thoughtWhenDone;

    [Tooltip("How much hope the task gives when it is done")]
    [SerializeField] private int hopeWhenDone;

    [Tooltip("Why the hope went up, shown next to the hope bar")]
    [SerializeField] private string hopeReason;

    [Tooltip("A task that is not needed to finish the level. It only gives hope")]
    [SerializeField] private bool isOptional;

    [Tooltip("Where the task is in the tunnel. The marker on the screen points at it. Empty for no marker")]
    [SerializeField] private Transform place;

    [Tooltip("Raised once when the task is done, for whoever waits for it (the lamp is built when its parts are home). Can be empty")]
    [SerializeField] private GameEvent raisedWhenDone;

    public string Title => title;
    public string Hint => hint;
    public string ThoughtWhenDone => thoughtWhenDone;
    public virtual int HopeWhenDone => hopeWhenDone;
    public string HopeReason => hopeReason;
    public bool IsOptional => isOptional;
    public GameEvent RaisedWhenDone => raisedWhenDone;

    /// <summary>Where the hero should go for this task now.</summary>
    public virtual Transform Place => place;

    /// <summary>True from the moment the player did what the task asks. A task that is done stays done.</summary>
    public abstract bool IsDone { get; }

    /// <summary>A short note after the title while the task is not done, like "1 of 3". Empty for most tasks.</summary>
    public virtual string Progress => "";
}
