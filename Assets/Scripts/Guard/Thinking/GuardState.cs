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

    /// <summary>True when something that he sees or hears may take him away from this.</summary>
    public virtual bool CanBeDisturbed => false;

    /// <summary>What his body does now.</summary>
    public virtual GuardPose Pose => GuardPose.Stand;

    /// <summary>One frame of it.</summary>
    public abstract void Tick();
}
