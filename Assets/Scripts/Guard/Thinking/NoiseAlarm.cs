using System;
using UnityEngine;

/// <summary>
/// What the guards do together about noise that the hero makes, in his cell and in his tunnel. Somebody far away is called to look,
/// and a guard who surely heard him runs to the place. Only one runs at a time. The guards remember a noise for a while, wherever it
/// came from: after a second one they search better and stay for longer.
/// </summary>
public class NoiseAlarm : MonoBehaviour
{
    [SerializeField] private GuardTeam team;

    [Header("Noise that goes far, in meters and seconds")]
    [Tooltip("A guard this far away can hear work that goes on for long. Also a guard who sleeps")]
    [SerializeField] private float carriesWithin = 22f;

    [Tooltip("Seconds until a far guard comes to look again")]
    [SerializeField] private float secondsBetweenCalls = 14f;

    [Header("Doubt")]
    [Tooltip("Seconds that the guards remember a noise")]
    [SerializeField] private float doubtSeconds = 90f;

    private GuardBrain runner;
    private GuardErrand reason;
    private float secondsToNextCall;
    private float secondsOfDoubt;
    private int noisesHeard;

    /// <summary>True while a guard who heard the hero runs to the place.</summary>
    public bool IsSomebodyRunning => runner != null && runner.IsSentTo(reason);

    /// <summary>True when this is not the first noise that they remember.</summary>
    public bool HeardBefore => noisesHeard > 1;

    private void Update()
    {
        secondsToNextCall -= Time.deltaTime;
        secondsOfDoubt -= Time.deltaTime;
        if (secondsOfDoubt < 0f)
        {
            noisesHeard = 0;
        }
    }

    /// <summary>True when a guard walks somewhere close enough to hear long work at this place.</summary>
    public bool SomebodyWalksNear(Vector3 place)
    {
        foreach (GuardBrain guard in team.Guards)
        {
            if (guard.Motor.IsWalking && IsClose(guard, place))
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>Work goes on for long at this place, so somebody far away comes to look, also a guard who rests. A worried guard runs.</summary>
    public void CallSomebody(Vector3 place)
    {
        if (secondsToNextCall >= 0f)
        {
            return;
        }
        foreach (GuardBrain guard in team.Guards)
        {
            if (IsClose(guard, place))
            {
                secondsToNextCall = secondsBetweenCalls;
                guard.Search(place, false, guard.Worry > guard.Plan.worryThatMakesHimRun);
                return;
            }
        }
    }

    /// <summary>This guard surely heard the hero, and runs to look. Returns false when somebody already runs, or when he runs after the hero himself.</summary>
    public bool Run(GuardBrain guard, GuardErrand errand, Action done)
    {
        if (IsSomebodyRunning || guard.IsChasing || team.IsSearchedBy(guard))
        {
            return false;
        }
        runner = guard;
        reason = errand;
        noisesHeard++;
        secondsOfDoubt = doubtSeconds;
        guard.BeWorriedAtLeast(1f);
        guard.Send(errand, done);
        return true;
    }

    private bool IsClose(GuardBrain guard, Vector3 place)
    {
        return Vector3.Distance(guard.transform.position, place) < carriesWithin;
    }
}
