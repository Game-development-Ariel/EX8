using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The guard's ordinary day. He chooses something to do, walks there, stays for a while and chooses again.
/// A guard with a habit does the same things in the same order, so the player can learn him.
/// On the way he sometimes stops to listen, looks back, changes his mind, or walks a little faster or slower.
/// </summary>
public class RoutineState : GuardState
{
    // How he moves his light: how far to each side in degrees, and how fast (radians of the wave in a second).
    private const float SearchSweep = 45.8f;
    private const float SearchSpeed = 1.3f;
    private const float ListenSweep = 68.8f;
    private const float ListenSpeed = 0.6f;
    private const float WalkSweep = 16f;
    private const float WalkSpeed = 0.9f;
    private const float EvenChance = 0.5f;

    private readonly Dictionary<GuardActivity, float> lastTimes = new Dictionary<GuardActivity, float>();
    private int habitStep = -1;
    private float secondsLeft;
    private float secondsToNextStop;
    private float pace = 1f;
    private bool stoppedToListen;

    public RoutineState(GuardBrain guard) : base(guard)
    {
        secondsToNextStop = guard.Plan.secondsToFirstStop.Random();
        Talk = new GuardTalk(guard);
    }

    /// <summary>What he is doing or going to do. Null when he has to choose.</summary>
    public GuardActivity Activity { get; private set; }

    /// <summary>True when he is at the place of his activity, and not on the way to it.</summary>
    public bool IsThere { get; private set; }

    /// <summary>His talks with the other guards.</summary>
    public GuardTalk Talk { get; }

    /// <summary>True when he stands to hear: he tilts his head.</summary>
    public bool IsListening => (stoppedToListen && Guard.IsStanding) || (IsThere && Activity.pose == GuardPose.Listen);

    private bool HasHabit => Guard.Character.habit.Count > 0;

    /// <summary>Something took him away. When he is back he chooses again.</summary>
    public void Leave()
    {
        Activity = null;
        IsThere = false;
        stoppedToListen = false;
    }

    public override void Tick(float seconds)
    {
        stoppedToListen = false;
        if (Talk.IsOn)
        {
            Talk.Tick(seconds);
            return;
        }
        if (Activity == null)
        {
            Choose();
        }
        if (IsThere)
        {
            Stay(seconds);
        }
        else
        {
            GoThere(seconds);
        }
    }

    private void Stay(float seconds)
    {
        secondsLeft -= seconds;
        Guard.Motor.TurnBody(Activity.facing, Guard.Plan.calmTurnRate, seconds);
        if (Activity.pose == GuardPose.Search)
        {
            Guard.Motor.Look(Guard.Wave(SearchSweep, SearchSpeed));
        }
        else if (Activity.pose == GuardPose.Listen)
        {
            Guard.Motor.Look(Guard.Wave(ListenSweep, ListenSpeed));
        }
        if (secondsLeft <= 0f)
        {
            lastTimes[Activity] = Guard.Clock;
            Choose();
        }
    }

    private void GoThere(float seconds)
    {
        GuardPlan plan = Guard.Plan;
        if (Talk.Meets(seconds))
        {
            return;
        }
        secondsToNextStop -= seconds * Guard.Character.stopsOften;
        if (secondsToNextStop < 0f)
        {
            secondsToNextStop = plan.secondsBetweenStops.Random();
            if (StopsOnTheWay())
            {
                return;
            }
        }
        Guard.Motor.Look(Guard.Wave(WalkSweep, WalkSpeed, Guard.Number));
        float speed = Guard.Character.speed * pace * (1f + plan.worryHurries * Guard.Worry);
        if (Guard.Motor.Walk(speed, seconds))
        {
            IsThere = true;
            secondsLeft = Activity.seconds.Random();
        }
    }

    /// <summary>What comes into his mind on the way. Returns true when it stops him. A guard with a habit never looks back and never changes his mind.</summary>
    private bool StopsOnTheWay()
    {
        GuardPlan plan = Guard.Plan;
        float luck = Random.value;
        if (luck < plan.listensOften)
        {
            stoppedToListen = true;
            Guard.StandFor(plan.listenSeconds.Random());
            return true;
        }
        luck -= plan.listensOften;
        if (luck < plan.looksBackOften && !HasHabit)
        {
            float side = Random.value < EvenChance ? 1f : -1f;
            Guard.StandAndTurn(plan.lookBackSeconds.Random(), Guard.transform.eulerAngles.y + side * plan.lookBackTurn.Random());
            return true;
        }
        luck -= plan.looksBackOften;
        if (luck < plan.changesMindOften && !HasHabit)
        {
            Guard.StandFor(plan.changeMindSeconds);
            Choose();
            return true;
        }
        pace = plan.newPace.Random();
        return false;
    }

    private void Choose()
    {
        GuardPlan plan = Guard.Plan;
        bool keepsHabit = HasHabit && Guard.Worry < plan.worryThatBreaksHabit;
        IsThere = false;
        pace = (keepsHabit ? plan.habitPace : plan.pace).Random();
        Activity = keepsHabit ? NextOfHabit() : MostWished();
        Guard.GoTo(Activity.tile, keepsHabit ? 0f : plan.wayVariety);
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
            if (option == Activity || Guard.Team.IsTaken(option, Guard))
            {
                continue;
            }
            float since = lastTimes.TryGetValue(option, out float last) ? Guard.Clock - last : plan.secondsToMissActivity;
            float distance = Vector3.Distance(Guard.transform.position, Guard.Map.PlaceOf(option.tile));
            float wish = GuardChoice.Wish(Guard.Character.LikingOf(option.name), option.IsRest, Guard.Worry, since,
                plan.secondsToMissActivity, distance, plan.farDistance, plan.luck.Random());
            if (wish > biggest)
            {
                biggest = wish;
                best = option;
            }
        }
        return best;
    }
}
