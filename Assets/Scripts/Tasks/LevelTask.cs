using UnityEngine;

/// <summary>
/// One task of a level, like a heading in the hero's journal ("Don't starve", "We need light").
/// It holds the words, what the hero thinks and how much hope he gets when it is done, and where it is in the tunnel.
/// When it is done is decided by the scripts that inherit from it: something was used, things were hidden under the
/// mattress, or enough meters were dug. It can wait for other tasks: until they are done it is closed.
/// </summary>
public abstract class LevelTask : MonoBehaviour
{
    [Tooltip("The heading in the journal, shown in the list of tasks")]
    [SerializeField] private string title;

    [Tooltip("Why he does it, or how. Shown under it in the journal while the task is open. Can be empty")]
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

    [Tooltip("The tasks that come first. Until all of them are done this one can't be done. Empty for a task that is open from the start")]
    [SerializeField] private LevelTask[] after = new LevelTask[0];

    [Tooltip("Raised once when the task is done, for whoever waits for it (the lamp is built when its parts are home). Can be empty")]
    [SerializeField] private GameEvent raisedWhenDone;

    public string Title => title;
    public string Hint => hint;
    public virtual string ThoughtWhenDone => thoughtWhenDone;
    public virtual int HopeWhenDone => hopeWhenDone;
    public string HopeReason => hopeReason;
    public bool IsOptional => isOptional;
    public GameEvent RaisedWhenDone => raisedWhenDone;

    /// <summary>Where the hero should go for this task now.</summary>
    public virtual Transform Place => place;

    /// <summary>True when the player did what the task asks. A thing that a guard took back makes its task undone again.</summary>
    public abstract bool IsDone { get; }

    /// <summary>True while he can do it: it is not done yet, and everything that comes before it is.</summary>
    public bool IsOpen
    {
        get
        {
            foreach (LevelTask first in after)
            {
                if (!first.IsDone)
                {
                    return false;
                }
            }
            return !IsDone;
        }
    }

    /// <summary>A note after the title in the journal, also when the task is done, like "it is on me". Empty for most tasks.</summary>
    public virtual string Note => "";

    /// <summary>A short note after the title while the task is not done, like "1 of 3". Empty for most tasks.</summary>
    public virtual string Progress => "";
}
