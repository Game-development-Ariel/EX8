using UnityEngine;

/// <summary>
/// Two guards who meet on their way stop and talk for a while. Then both of them don't talk again for a long time.
/// While they talk they look at each other, and not at the hero.
/// </summary>
public class GuardTalk
{
    private readonly GuardBrain guard;
    private GuardBrain friend;
    private float secondsLeft;
    private float secondsOfQuiet;

    public GuardTalk(GuardBrain guard)
    {
        this.guard = guard;
        secondsOfQuiet = guard.Plan.secondsToFirstTalk.Random();
    }

    /// <summary>True while he talks with another guard.</summary>
    public bool IsOn => secondsLeft > 0f;

    /// <summary>Something happened: he stops in the middle of a word.</summary>
    public void Stop()
    {
        secondsLeft = 0f;
    }

    /// <summary>One moment of the talk: he stands and turns to the other guard.</summary>
    public void Tick(float seconds)
    {
        secondsLeft -= seconds;
        Vector3 toFriend = friend.transform.position - guard.transform.position;
        guard.Motor.TurnBody(GuardSight.FacingOf(toFriend), guard.Plan.quickTurnRate, seconds);
    }

    /// <summary>Called while he walks. Returns true when he meets a guard he can talk to now, and then both of them talk.</summary>
    public bool Meets(float seconds)
    {
        secondsOfQuiet -= seconds;
        if (secondsOfQuiet >= 0f)
        {
            return false;
        }
        foreach (GuardBrain other in guard.Team.Guards)
        {
            if (other != guard && other.IsInRoutine && other.Talk.IsReadyFor(guard))
            {
                float length = guard.Plan.talkSeconds.Random();
                Begin(other, length);
                other.Talk.Begin(guard, length);
                return true;
            }
        }
        return false;
    }

    private bool IsReadyFor(GuardBrain other)
    {
        return secondsOfQuiet < guard.Plan.talksIfReadyWithin
            && Vector3.Distance(guard.transform.position, other.transform.position) < guard.Plan.talkDistance
            && guard.Team.NothingBetween(guard.transform.position, other.transform.position);
    }

    private void Begin(GuardBrain other, float length)
    {
        friend = other;
        secondsLeft = length;
        secondsOfQuiet = guard.Plan.secondsBetweenTalks.Random();
    }
}
