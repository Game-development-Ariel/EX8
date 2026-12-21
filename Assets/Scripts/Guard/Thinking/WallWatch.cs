using UnityEngine;

/// <summary>
/// What the guards hear and see of the hero's work on the wall of his cell. Moving stones makes noise: a guard who is close hears it
/// after a moment and runs to the cell, and when the hero works for long the noise carries and a far guard comes to look.
/// A guard who sees the work, or a hole that is not covered, understands at once. The blanket covers a hole, and stopping in time stops the noise.
/// </summary>
public class WallWatch : MonoBehaviour
{
    // The height of the eyes of a guard and of the hero, in meters.
    private const float EyeHeight = 1.5f;

    [SerializeField] private GuardTeam team;
    [SerializeField] private HiddenWay way;
    [SerializeField] private HomeCell cell;

    [Tooltip("The walls and the door, which stop a look")]
    [SerializeField] private LayerMask walls;

    [Header("Hearing, in meters and seconds")]
    [Tooltip("A guard this close hears the stones")]
    [SerializeField] private float hearsWithin = 6.5f;

    [Tooltip("Seconds of noise, with a guard close, until he runs to the cell. This is the hero's time to stop")]
    [SerializeField] private float secondsToHear = 2f;

    [Tooltip("A guard this far away can still hear work that goes on for long")]
    [SerializeField] private float carriesWithin = 22f;

    [Tooltip("Seconds of work without a stop until the noise carries that far")]
    [SerializeField] private float secondsToCarry = 3.5f;

    [Tooltip("Seconds until a far guard comes to look again")]
    [SerializeField] private float secondsBetweenCalls = 14f;

    [Tooltip("The noise is forgotten at this part of the speed it was made")]
    [SerializeField] private float fadePart = 0.5f;

    [Header("Seeing")]
    [Tooltip("Seconds from the moment a guard sees the work, or a hole, until he understands")]
    [SerializeField] private float secondsToUnderstand = 0.35f;

    [Tooltip("In the same room and this close, in meters, noise is as good as seeing")]
    [SerializeField] private float sameRoomDistance = 7f;

    [Header("Doubt")]
    [Tooltip("Seconds that a guard remembers a noise from the cell. A second one in this time makes him lift the blanket")]
    [SerializeField] private float doubtSeconds = 90f;

    [SerializeField] private float secondsOfLookingIn = 2f;

    [Tooltip("A guard who found nothing stays by the door and listens for this long, in seconds")]
    [SerializeField] private float secondsOfListening = 10f;

    [Header("What the hero thinks")]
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

    [Header("Warnings")]
    [Tooltip("After this many seconds of work the hero understands that the noise carries far")]
    [SerializeField] private float secondsToWarn = 2f;

    private float noise;
    private float secondsToNextCall;
    private float secondsOfDoubt;
    private float secondsWitnessed;
    private GuardBrain runner;

    /// <summary>How close a guard is to hearing him, from 0 to 1. The edges of the screen and the heartbeat show it.</summary>
    public float Suspicion { get; private set; }

    /// <summary>True when he worked for so long that the noise is heard far away.</summary>
    public bool NoiseCarries => noise > secondsToWarn;

    /// <summary>True when a guard walks somewhere close enough to hear long work.</summary>
    public bool SomebodyWalksNear
    {
        get
        {
            foreach (GuardBrain guard in team.Guards)
            {
                if (guard.Motor.IsWalking && Vector3.Distance(guard.transform.position, team.HeroPlace) < carriesWithin)
                {
                    return true;
                }
            }
            return false;
        }
    }

    private void Update()
    {
        if (Time.deltaTime <= 0f)
        {
            return;
        }
        secondsOfDoubt -= Time.deltaTime;
        secondsToNextCall -= Time.deltaTime;
        if (runner != null && !runner.HasErrand)
        {
            runner = null;
        }
        Watch();
        Listen();
    }

    // ---------------------------------------------------------------- seeing

    private void Watch()
    {
        GuardBrain witness = null;
        foreach (GuardBrain guard in team.Guards)
        {
            if (!guard.IsChasing && !guard.IsAsleep && Understands(guard))
            {
                witness = guard;
            }
        }
        secondsWitnessed = witness != null ? secondsWitnessed + Time.deltaTime : 0f;
        if (secondsWitnessed >= secondsToUnderstand)
        {
            secondsWitnessed = 0f;
            string cause = way.IsBeingWorked ? causeWork : causeSign;
            team.Tell(witness, cause + tooLate, shortThoughtSeconds);
            team.Blame(witness, cause);
            witness.Chase(true);
        }
    }

    private bool Understands(GuardBrain guard)
    {
        if (way.LeavesSign && guard.Eyes.SeesPlace(way.SignPlace))
        {
            return true;
        }
        Vector3 eyes = guard.transform.position + Vector3.up * EyeHeight;
        Vector3 hero = team.HeroPlace + Vector3.up * EyeHeight;
        return way.IsBeingWorked && cell.HeroIsInside && Vector3.Distance(eyes, hero) < sameRoomDistance && !Physics.Linecast(eyes, hero, walls);
    }

    // ---------------------------------------------------------------- hearing

    private void Listen()
    {
        bool isNoisy = way.IsBeingWorked;
        noise = Mathf.Max(0f, noise + (isNoisy ? Time.deltaTime : -Time.deltaTime * fadePart));
        GuardBrain close = isNoisy ? ClosestGuardWithin(hearsWithin) : null;
        Suspicion = Mathf.Clamp01(Suspicion + (close != null ? Time.deltaTime / secondsToHear : -Time.deltaTime * fadePart));
        if (Suspicion >= 1f)
        {
            Suspicion = 0f;
            if (runner == null)
            {
                RunToTheCell(close);
            }
            return;
        }
        GuardBrain far = isNoisy && noise > secondsToCarry && secondsToNextCall <= 0f ? ClosestGuardWithin(carriesWithin) : null;
        if (far != null && far.IsFree)
        {
            secondsToNextCall = secondsBetweenCalls;
            far.Search(way.SignPlace, false, false);
        }
    }

    private GuardBrain ClosestGuardWithin(float distance)
    {
        GuardBrain closest = null;
        foreach (GuardBrain guard in team.Guards)
        {
            float away = Vector3.Distance(guard.transform.position, way.SignPlace);
            if (away < distance && !guard.IsResting && !guard.IsChasing)
            {
                distance = away;
                closest = guard;
            }
        }
        return closest;
    }

    /// <summary>He heard the stones. He runs in, and catches whoever did not stop and did not hide the hole until he came.</summary>
    private void RunToTheCell(GuardBrain guard)
    {
        runner = guard;
        bool heardBefore = secondsOfDoubt > 0f;
        secondsOfDoubt = doubtSeconds;
        team.Tell(guard, thoughtWhenHeard, shortThoughtSeconds);
        guard.Send(new GuardErrand
        {
            Tile = team.InsideTheCell,
            LooksAt = way.SignPlace,
            Seconds = secondsOfLookingIn,
            Runs = true,
            Done = () => LookAtTheWall(guard, heardBefore),
        });
    }

    private void LookAtTheWall(GuardBrain guard, bool heardBefore)
    {
        if (way.IsBeingWorked)
        {
            team.Catch(guard, reasonWork);
        }
        else if (way.LeavesSign)
        {
            team.Catch(guard, reasonHole);
        }
        else if (heardBefore && way.IsCovered)
        {
            way.LiftBlanket();
            team.Catch(guard, reasonBlanket);
        }
        else
        {
            team.Tell(guard, thoughtWhenNothingFound, thoughtSeconds);
            guard.Send(new GuardErrand
            {
                Tile = team.OutsideTheCell,
                LooksAt = way.SignPlace,
                Seconds = secondsOfListening,
                Done = () => team.Tell(guard, thoughtWhenHeLeft, shortThoughtSeconds),
            });
        }
    }
}
