using UnityEngine;

/// <summary>The guard was sent to do something in one place. He goes there, does it, and goes back to his routine.</summary>
public class ErrandState : GuardState
{
    private const float Sweep = 17f;
    private const float SweepsPerSecond = 0.24f;

    private readonly GuardErrand errand;
    private float secondsLeft;

    public ErrandState(GuardBrain guard, GuardErrand errand) : base(guard)
    {
        this.errand = errand;
        secondsLeft = errand.Seconds;
        guard.GoTo(errand.Tile, 0f);
    }

    public override void Tick()
    {
        if (!Guard.Motor.Walk(errand.Runs ? Guard.Plan.runSpeed : Guard.Plan.errandSpeed))
        {
            return;
        }
        Guard.Motor.TurnBody(errand.LooksAt - Guard.transform.position);
        Guard.Motor.Look(Sweep * Waves.Sine(Time.time * SweepsPerSecond));
        secondsLeft -= Time.deltaTime;
        if (secondsLeft <= 0f)
        {
            // First back to the routine: what happens next may send him somewhere else.
            Guard.BackToRoutine();
            errand.Done?.Invoke();
        }
    }
}
