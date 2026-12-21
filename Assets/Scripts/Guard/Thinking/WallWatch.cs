using System.Linq;
using UnityEngine;

/// <summary>
/// What the guards hear and see of the hero's work on the wall of his cell. Moving stones makes noise: a guard who is close hears it
/// after a moment and runs to the cell, and when the hero works for long the noise carries and a far guard comes to look,
/// also a guard who rests.
/// A guard who sees the work, or a hole that is not covered, understands at once. The blanket covers a hole, and stopping in time stops the noise.
/// </summary>
public class WallWatch : MonoBehaviour
{
    [SerializeField] private GuardTeam team;
    [SerializeField] private HiddenWay way;
    [SerializeField] private HomeCell cell;
    [SerializeField] private NoiseAlarm alarm;

    [Header("Hearing, in meters and seconds")]
    [Tooltip("A guard this close hears the stones")]
    [SerializeField] private float hearsWithin = 6.5f;

    [Tooltip("Seconds of noise, with a guard close, until he runs to the cell. This is the hero's time to stop")]
    [SerializeField] private float secondsToHear = 2f;

    [Tooltip("Seconds of work without a stop until the noise carries far")]
    [SerializeField] private float secondsToCarry = 3.5f;

    [Tooltip("After this many seconds of work the hero understands that the noise carries far")]
    [SerializeField] private float secondsToWarn = 2f;

    [Tooltip("The noise is forgotten at this part of the speed it was made")]
    [SerializeField] private float fadePart = 0.5f;

    [Header("Seeing")]
    [Tooltip("Seconds from the moment a guard sees the work, or a hole, until he understands")]
    [SerializeField] private float secondsToUnderstand = 0.35f;

    [Tooltip("In the same room and this close, in meters, noise is as good as seeing")]
    [SerializeField] private float sameRoomDistance = 7f;

    [Header("What the hero thinks. {0} is the name of the guard")]
    [SerializeField] private string thoughtWhenHeard = "{0} heard me and is running here! Stop!";
    [SerializeField] private string thoughtWhenNothingFound = "{0} found nothing, but he suspects. He stays by the cell and listens.";
    [SerializeField] private string thoughtWhenHeLeft = "{0} left.";
    [SerializeField] private string causeWork = "{0} understood what I am doing at the wall. ";
    [SerializeField] private string causeSign = "{0} saw that somebody moved the stones in the wall. ";
    [SerializeField] private string tooLate = "Stopping won't help any more!";

    [Tooltip("Seconds a long message stays on the screen")]
    [SerializeField] private float thoughtSeconds = 7f;

    [Tooltip("Seconds a short message stays on the screen")]
    [SerializeField] private float shortThoughtSeconds = 5f;

    [Header("Why he was caught")]
    [SerializeField] private string reasonWork = "{0} came in and found me moving stones.";
    [SerializeField] private string reasonHole = "{0} came in and saw an opening in the wall.";
    [SerializeField] private string reasonBlanket = "{0} already heard noise from here before. He lifted the blanket.";

    private float noise;
    private float[] secondsWitnessed;

    /// <summary>How close a guard is to hearing him, from 0 to 1. The edges of the screen and the heartbeat show it.</summary>
    public float Suspicion { get; private set; }

    /// <summary>True when he worked for so long that the noise is heard far away.</summary>
    public bool NoiseCarries => noise > secondsToWarn;

    /// <summary>True when a guard walks somewhere close enough to hear long work.</summary>
    public bool SomebodyWalksNear => alarm.SomebodyWalksNear(team.HeroPlace);

    private void Awake()
    {
        secondsWitnessed = new float[team.Guards.Count];
    }

    private void Update()
    {
        if (Time.deltaTime <= 0f)
        {
            return;
        }
        Watch();
        Listen();
    }

    // ---------------------------------------------------------------- seeing

    private void Watch()
    {
        for (int i = 0; i < team.Guards.Count; i++)
        {
            GuardBrain guard = team.Guards[i];
            if (guard.IsChasing || guard.IsAsleep)
            {
                continue;
            }
            bool seesWork = SeesTheWork(guard);
            bool seesSign = way.LeavesSign && guard.Eyes.SeesPlace(way.SignPlace);
            secondsWitnessed[i] = seesWork || seesSign ? secondsWitnessed[i] + Time.deltaTime : 0f;
            if (secondsWitnessed[i] >= secondsToUnderstand)
            {
                secondsWitnessed[i] = 0f;
                string cause = seesWork ? causeWork : causeSign;
                team.Tell(guard, cause + tooLate, shortThoughtSeconds);
                team.Blame(guard, cause);
                guard.Chase(true);
            }
        }
    }

    /// <summary>
    /// True when he sees the hero busy with the wall. Stones that move in the same room are as good as seeing them,
    /// and right behind him he notices also quiet hands on the blanket.
    /// </summary>
    private bool SeesTheWork(GuardBrain guard)
    {
        if (!cell.HeroIsInside || !(way.IsBeingWorked || way.IsBlanketMoved))
        {
            return false;
        }
        float noticedWithin = way.IsBeingWorked ? sameRoomDistance : guard.Plan.hearsStepsWithin;
        return guard.Eyes.SeesHero || (guard.DistanceToHero < noticedWithin && team.NothingBetween(guard));
    }

    // ---------------------------------------------------------------- hearing

    private void Listen()
    {
        bool isNoisy = way.IsBeingWorked;
        noise = Mathf.Max(0f, noise + (isNoisy ? Time.deltaTime : -Time.deltaTime * fadePart));
        GuardBrain close = isNoisy ? team.Guards.FirstOrDefault(guard => guard.DistanceToHero < hearsWithin && !guard.IsResting) : null;
        Suspicion = Mathf.Clamp01(Suspicion + (close != null ? Time.deltaTime / secondsToHear : -Time.deltaTime * fadePart));
        if (Suspicion >= 1f)
        {
            Suspicion = 0f;
            RunToTheCell(close);
            return;
        }
        if (isNoisy && noise > secondsToCarry)
        {
            alarm.CallSomebody(team.HeroPlace);
        }
    }

    /// <summary>He heard the stones. He runs in, and catches whoever did not stop and did not hide the hole until he came.</summary>
    private void RunToTheCell(GuardBrain guard)
    {
        if (alarm.Run(guard, guard.Plan.lookForTheNoise, () => LookAtTheWall(guard)))
        {
            team.Tell(guard, thoughtWhenHeard, shortThoughtSeconds);
        }
    }

    private void LookAtTheWall(GuardBrain guard)
    {
        if (way.IsBeingWorked)
        {
            team.Catch(guard, reasonWork);
        }
        else if (way.LeavesSign)
        {
            team.Catch(guard, reasonHole);
        }
        else if (alarm.HeardBefore && way.IsCovered)
        {
            way.LiftBlanket();
            team.Catch(guard, reasonBlanket);
        }
        else
        {
            team.Tell(guard, thoughtWhenNothingFound, thoughtSeconds);
            guard.Send(alarm.HeardBefore ? guard.Plan.listenLonger : guard.Plan.listenByTheCell, () => team.Tell(guard, thoughtWhenHeLeft, shortThoughtSeconds));
        }
    }
}
