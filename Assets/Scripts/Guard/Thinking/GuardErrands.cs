using System;

/// <summary>
/// What one guard was sent to do, and what he will do after it. An errand about the hero comes before any other one,
/// so a guard who is on his way to repair the power goes to search the cell first, and repairs the power later.
/// An errand stays here until it is done, also when he runs after the hero in the middle of it.
/// </summary>
public class GuardErrands
{
    private Action whenDone;
    private GuardErrand later;
    private Action whenLaterDone;

    /// <summary>What he has to do now, or null.</summary>
    public GuardErrand Current { get; private set; }

    /// <summary>Adds an errand. Returns true when it is the one to do now. done is what happens when he finished it, and can be null.</summary>
    public bool Add(GuardErrand errand, Action done)
    {
        if (Current != null && Current.isAboutHero && !errand.isAboutHero)
        {
            later = errand;
            whenLaterDone = done;
            return false;
        }
        if (Current != null && !Current.isAboutHero)
        {
            later = Current;
            whenLaterDone = whenDone;
        }
        Current = errand;
        whenDone = done;
        return true;
    }

    /// <summary>The current errand is over, done or not. The one that waited is next. Returns what should happen when it was done, or null.</summary>
    public Action Next()
    {
        Action done = whenDone;
        Current = later;
        whenDone = whenLaterDone;
        later = null;
        whenLaterDone = null;
        return done;
    }
}
