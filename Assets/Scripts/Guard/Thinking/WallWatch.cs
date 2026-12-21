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
    [SerializeField] private ThoughtLine thoughts;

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

    [Header("What the hero thinks")]
    [SerializeField] private string thoughtWhenHeard = "He heard me. Stop, and hide it!";
    [SerializeField] private string thoughtWhenNothingFound = "He found nothing. But he stays by the door, listening.";
    [SerializeField] private float thoughtSeconds = 6f;

    [Header("Why he was caught")]
    [SerializeField] private string reasonWork = "he found me moving the stones";
    [SerializeField] private string reasonHole = "he saw the hole in the wall";
    [SerializeField] private string reasonBlanket = "he heard it before, and lifted the blanket";

    private float noise;
    private float secondsToNextCall;
    private float secondsOfDoubt;
    private float[] secondsWitnessed;
    private int noisesHeard;
    private GuardBrain runner;

    /// <summary>How close a guard is to hearing him, from 0 to 1. The edges of the screen and the heartbeat show it.</summary>
    public float Suspicion { get; private set; }

    /// <summary>True while a guard who heard the hero runs to the cell.</summary>
    public bool IsSomebodyRunning => runner != null;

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
        secondsOfDoubt -= Time.deltaTime;
        if (secondsOfDoubt < 0f)
        {
            noisesHeard = 0;
        }
        secondsToNextCall -= Time.deltaTime;
        if (runner != null && !runner.IsSentTo(runner.Plan.lookForTheNoise))
        {
            runner = null;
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
            secondsWitnessed[i] = SeesTheWork(guard) ? secondsWitnessed[i] + Time.deltaTime : 0f;
            if (secondsWitnessed[i] >= secondsToUnderstand)
            {
                secondsWitnessed[i] = 0f;
                guard.Chase(true);
            }
        }
    }

    /// <summary>
    /// True when he sees the hole, or the hero busy with it. Stones that move in the same room are as good as seeing them,
    /// and right behind him he notices also quiet hands on the blanket.
    /// </summary>
    private bool SeesTheWork(GuardBrain guard)
    {
        if (way.LeavesSign && guard.Eyes.SeesPlace(way.SignPlace))
        {
            return true;
        }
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
            if (runner == null)
            {
                RunToTheCell(close);
            }
            return;
        }
        if (isNoisy && noise > secondsToCarry && secondsToNextCall < 0f)
        {
            CallSomebody();
        }
    }

    /// <summary>The noise goes on for long, so somebody hears it from far away. A guard who is worried runs.</summary>
    private void CallSomebody()
    {
        GuardBrain far = team.Guards.FirstOrDefault(guard => guard.DistanceToHero < carriesWithin);
        if (far != null)
        {
            secondsToNextCall = secondsBetweenCalls;
            far.Search(team.HeroPlace, false, far.Worry > far.Plan.worryThatMakesHimRun);
        }
    }

    /// <summary>He heard the stones. He runs in, and catches whoever did not stop and did not hide the hole until he came.</summary>
    private void RunToTheCell(GuardBrain guard)
    {
        if (guard.IsChasing || team.IsSearchedBy(guard))
        {
            return;
        }
        runner = guard;
        noisesHeard++;
        secondsOfDoubt = doubtSeconds;
        thoughts.Show(thoughtWhenHeard, thoughtSeconds);
        guard.BeWorriedAtLeast(1f);
        guard.Send(guard.Plan.lookForTheNoise, () => LookAtTheWall(guard));
    }

    private void LookAtTheWall(GuardBrain guard)
    {
        bool heardBefore = noisesHeard > 1;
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
            thoughts.Show(thoughtWhenNothingFound, thoughtSeconds);
            guard.Send(heardBefore ? guard.Plan.listenLonger : guard.Plan.listenByTheCell, null);
        }
    }
}
