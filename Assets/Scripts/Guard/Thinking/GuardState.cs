/// <summary>
/// What a guard is busy with right now: his routine, searching, an errand, or running after the hero.
/// Each of them is a small class of its own, and GuardBrain holds the one that is on. A new behavior is a new class.
/// </summary>
public abstract class GuardState
{
    protected readonly GuardBrain Guard;

    protected GuardState(GuardBrain guard)
    {
        Guard = guard;
    }

    /// <summary>A small part of it, this many seconds long.</summary>
    public abstract void Tick(float seconds);
}
