using UnityEngine;

/// <summary>The guard was sent to do something in one place. He goes there, does it, and goes on to what he has to do next.</summary>
public class ErrandState : GuardState
{
    // How he looks around there: how far to each side in degrees, and how fast (radians of the wave in a second).
    private const float LookAround = 17f;
    private const float LookSpeed = 1.5f;

    private readonly GuardErrand errand;
    private float secondsLeft;
    private bool hasWay;

    public ErrandState(GuardBrain guard, GuardErrand errand) : base(guard)
    {
        this.errand = errand;
        secondsLeft = errand.seconds;
    }

    /// <summary>True while he runs there. His steps are louder.</summary>
    public bool Runs => errand.runs;

    public override void Tick(float seconds)
    {
        if (!hasWay)
        {
            // Only now, and not when he was sent: he may have been far from here since then.
            Guard.GoTo(errand.tile, 0f);
            hasWay = true;
        }
        if (!Guard.Motor.Walk(errand.runs ? Guard.Plan.errandRunSpeed : Guard.Plan.errandSpeed, seconds))
        {
            return;
        }
        Guard.Motor.TurnBody(errand.facing, Guard.Plan.quickTurnRate, seconds);
        Guard.Motor.Look(Guard.Wave(LookAround, LookSpeed));
        secondsLeft -= seconds;
        if (secondsLeft <= 0f)
        {
            Guard.FinishErrand();
        }
    }
}
