using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The guard's ordinary day. He chooses something to do, walks there, stays for a while and chooses again.
/// A guard with a habit does the same things in the same order, so the player can learn him.
/// On the way he sometimes stops to listen, or looks back.
/// </summary>
public class RoutineState : GuardState
{
    // How he moves his light while he is busy: how far to each side in degrees, and how many times in a second.
    private const float SearchSweep = 46f;
    private const float SearchSweepsPerSecond = 0.2f;
    private const float ListenSweep = 65f;
    private const float ListenSweepsPerSecond = 0.1f;
    private const float WalkSweep = 16f;
    private const float WalkSweepsPerSecond = 0.14f;
    // A look back is a turn of this much, in degrees, to one side or the other.
    private const float LookBackTurn = 150f;
    private const float EvenChance = 0.5f;

    private readonly Dictionary<GuardActivity, float> lastTimes = new Dictionary<GuardActivity, float>();
    private GuardActivity activity;
    private int habitStep = -1;
    private bool isThere;
    private float secondsLeft;
    private float secondsToNextStop;
    private float pace = 1f;

    public RoutineState(GuardBrain guard) : base(guard)
    {
        secondsToNextStop = Between(guard.Plan.secondsBetweenStops);
    }

    public override bool CanBeDisturbed => true;

    public override GuardPose Pose => isThere ? activity.pose : GuardPose.Stand;

    /// <summary>What he is doing or going to do. Null right after something disturbed him.</summary>
    public GuardActivity Activity => activity;

    /// <summary>Something took him away. When he is back he chooses again.</summary>
    public void Leave()
    {
        activity = null;
        isThere = false;
    }

    public override void Tick()
    {
        if (activity == null)
        {
            Choose();
        }
        if (isThere)
        {
            Stay();
        }
        else
        {
            GoThere();
        }
    }

    private void Stay()
    {
        Guard.Motor.TurnBody(Quaternion.Euler(0f, activity.facing, 0f) * Vector3.forward);
        if (activity.pose == GuardPose.Search)
        {
            Guard.Motor.Look(SearchSweep * Waves.Sine(Time.time * SearchSweepsPerSecond));
        }
        else if (activity.pose == GuardPose.Listen)
        {
            Guard.Motor.Look(ListenSweep * Waves.Sine(Time.time * ListenSweepsPerSecond));
        }
        secondsLeft -= Time.deltaTime;
        if (secondsLeft <= 0f)
        {
            lastTimes[activity] = Time.time;
            Choose();
        }
    }

    private void GoThere()
    {
        GuardPlan plan = Guard.Plan;
        secondsToNextStop -= Time.deltaTime * Guard.Character.stopsOften;
        if (secondsToNextStop <= 0f)
        {
            secondsToNextStop = Between(plan.secondsBetweenStops);
            StopOnTheWay();
            return;
        }
        Guard.Motor.Look(WalkSweep * Waves.Sine(Time.time * WalkSweepsPerSecond));
        float speed = Guard.Character.speed * pace * (1f + plan.worryHurries * Guard.Worry);
        if (Guard.Motor.Walk(speed))
        {
            isThere = true;
            secondsLeft = Between(activity.seconds);
        }
    }

    private void StopOnTheWay()
    {
        Vector3 ahead = Guard.transform.forward;
        bool looksBack = !HasHabit && Random.value < Guard.Plan.looksBackOften;
        float side = Random.value < EvenChance ? 1f : -1f;
        Vector3 toLook = looksBack ? Quaternion.Euler(0f, side * LookBackTurn, 0f) * ahead : ahead;
        Guard.StopFor(Between(Guard.Plan.listenSeconds), toLook);
    }

    private bool HasHabit => Guard.Character.habit.Count > 0;

    private void Choose()
    {
        isThere = false;
        pace = Between(Guard.Plan.pace);
        bool keepsHabit = HasHabit && Guard.Worry < Guard.Plan.worryThatBreaksHabit;
        activity = keepsHabit ? NextOfHabit() : MostWished();
        Guard.GoTo(activity.tile, keepsHabit ? 0f : Guard.Plan.wayVariety);
    }

    private GuardActivity NextOfHabit()
    {
        // % wraps around: after the last thing he does the first one again.
        habitStep = (habitStep + 1) % Guard.Character.habit.Count;
        return Guard.Plan.Activity(Guard.Character.habit[habitStep]);
    }

    private GuardActivity MostWished()
    {
        GuardPlan plan = Guard.Plan;
        GuardActivity best = null;
        float biggest = float.MinValue;
        foreach (GuardActivity option in plan.activities)
        {
            if (option == activity || Guard.Team.IsTaken(option, Guard))
            {
                continue;
            }
            float since = lastTimes.TryGetValue(option, out float last) ? Time.time - last : plan.secondsToMissActivity;
            float distance = Vector3.Distance(Guard.transform.position, Guard.Map.PlaceOf(option.tile));
            float wish = GuardChoice.Wish(Guard.Character.LikingOf(option.name), option.IsRest, Guard.Worry, since,
                plan.secondsToMissActivity, distance, plan.farDistance, Between(plan.luck));
            if (wish > biggest)
            {
                biggest = wish;
                best = option;
            }
        }
        return best;
    }

    private static float Between(Vector2 range)
    {
        return Random.Range(range.x, range.y);
    }
}
