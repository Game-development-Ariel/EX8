using UnityEngine;

/// <summary>
/// What the guards do about the hero's tunnel. Digging carries far, so a guard comes to see what the noise is. A guard who is close
/// and surely heard him, or saw his light, runs to the sandbags: whoever still works or still has a light when he is there is taken.
/// When it is dark and quiet he finds nothing, and stays there to listen.
/// </summary>
public class TunnelWatch : MonoBehaviour
{
    [SerializeField] private GuardTeam team;
    [SerializeField] private GuardHearing hearing;
    [SerializeField] private DigSite digSite;
    [SerializeField] private ThoughtLine thoughts;

    [Tooltip("Where he stands to look at the sandbags, and where he stays to listen, as (column, row)")]
    [SerializeField] private Vector2Int lookingTile;
    [SerializeField] private Vector2Int listeningTile;

    [Header("The noise, in meters and seconds")]
    [Tooltip("A guard this far away can hear the digging and come to look")]
    [SerializeField] private float carriesWithin = 22f;

    [Tooltip("Seconds until the noise brings a guard again")]
    [SerializeField] private float secondsBetweenCalls = 14f;

    [Header("A guard who surely heard him")]
    [Tooltip("Seconds he looks at the sandbags until he acts")]
    [SerializeField] private float secondsOfLooking = 2f;

    [Tooltip("Seconds he stays to listen the first time, and the next times")]
    [SerializeField] private float firstListening = 10f;
    [SerializeField] private float nextListening = 20f;

    [Tooltip("Seconds that a guard remembers the noise")]
    [SerializeField] private float doubtSeconds = 90f;

    [Header("What the hero thinks")]
    [SerializeField] private string thoughtWhenHeard = "He heard something from the tunnel, and he is running here. Stop, and light out!";
    [SerializeField] private string thoughtWhenNothingFound = "He found nothing. But he stays by the sandbags, listening.";
    [SerializeField] private float thoughtSeconds = 7f;

    [Tooltip("Why he was caught")]
    [SerializeField] private string reason = "he came to look, and I did not stop";

    private GuardBrain runner;
    private float secondsToNextCall;
    private float secondsOfDoubt;

    private void OnEnable()
    {
        hearing.Heard += RunToTheTunnel;
    }

    private void OnDisable()
    {
        hearing.Heard -= RunToTheTunnel;
    }

    private void Update()
    {
        secondsToNextCall -= Time.deltaTime;
        secondsOfDoubt -= Time.deltaTime;
        if (runner != null && !runner.HasErrand)
        {
            runner = null;
        }
        if (digSite.IsNoisy && secondsToNextCall <= 0f)
        {
            CallAFarGuard();
        }
    }

    private void CallAFarGuard()
    {
        foreach (GuardBrain guard in team.Guards)
        {
            if (guard.IsFree && Vector3.Distance(guard.transform.position, hearing.Mouth) < carriesWithin)
            {
                secondsToNextCall = secondsBetweenCalls;
                guard.Search(hearing.Mouth, false, false);
                return;
            }
        }
    }

    private void RunToTheTunnel(Transform who)
    {
        GuardBrain guard = who.GetComponent<GuardBrain>();
        if (runner != null || guard.IsChasing || guard.IsAsleep || team.IsLookingForHim)
        {
            return;
        }
        runner = guard;
        bool heardBefore = secondsOfDoubt > 0f;
        secondsOfDoubt = doubtSeconds;
        guard.BeWorried(1f);
        thoughts.Show(thoughtWhenHeard, thoughtSeconds);
        guard.Send(new GuardErrand
        {
            Tile = lookingTile,
            LooksAt = hearing.Mouth,
            Seconds = secondsOfLooking,
            Runs = true,
            Done = () => LookAtTheTunnel(guard, heardBefore),
        });
    }

    private void LookAtTheTunnel(GuardBrain guard, bool heardBefore)
    {
        if (hearing.GivesHimAway)
        {
            team.Catch(guard, reason);
            return;
        }
        thoughts.Show(thoughtWhenNothingFound, thoughtSeconds);
        guard.Send(new GuardErrand { Tile = listeningTile, LooksAt = hearing.Mouth, Seconds = heardBefore ? nextListening : firstListening });
    }
}
