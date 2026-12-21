using System;
using UnityEngine;

/// <summary>
/// A guard who thinks. It holds what he is busy with (a GuardState), notices what his eyes and ears tell him, and moves him from one
/// to the other: from his routine to a search when something is wrong, and to a chase when he is sure.
/// How worried he is changes what he wants to do. It rises when something is wrong and calms down slowly.
/// What his body does with it is in GuardPoses.
/// </summary>
[RequireComponent(typeof(GuardMotor))]
[RequireComponent(typeof(ThinkingEyes))]
public class GuardBrain : MonoBehaviour
{
    // From this much of sitting down (0 stands, 1 sits) he counts as sitting: his light is off and he sees less far.
    private const float CountsAsSeated = 0.5f;

    // A longer frame than this, in seconds, is lived in a few parts, so he doesn't jump.
    private const float LongestMoment = 0.05f;

    [SerializeField] private GuardPlan plan;

    [Tooltip("Which character of the plan he is. 0 is the first")]
    [SerializeField] private int characterNumber;

    [SerializeField] private GuardTeam team;

    [Tooltip("Raised when the opening is over. The guard stands still until then")]
    [SerializeField] private GameEvent startWalking;

    [Tooltip("When the hero is caught whoever ran after him goes back to his day, and everyone is a little more worried")]
    [SerializeField] private GameEvent playerCaught;

    [Tooltip("Raised when the hero can move again after a catch. Until then the guards stand still")]
    [SerializeField] private GameEvent heroRecovered;

    private readonly GuardErrands errands = new GuardErrands();
    private GuardState state;
    private RoutineState routine;
    private bool isAwake;
    private float secondsLeftStanding;
    // Which way he turns while he stands. Null when he just stands.
    private float? turnsTo;

    public GuardPlan Plan => plan;
    public GuardTeam Team => team;
    public GuardMap Map => team.Map;
    public GuardMotor Motor { get; private set; }
    public ThinkingEyes Eyes { get; private set; }

    /// <summary>His number in the plan. It makes two guards move a little differently.</summary>
    public int Number => characterNumber;
    public GuardCharacter Character => plan.characters[characterNumber];

    /// <summary>The seconds he has lived, with the time before the day began.</summary>
    public float Clock { get; private set; }

    /// <summary>How worried he is, from 0 (calm) to 1.</summary>
    public float Worry { get; private set; }

    /// <summary>How far he is into sitting or lying down, from 0 (stands) to 1.</summary>
    public float Sitting { get; private set; }

    /// <summary>True when he sits or lies down. His flashlight is off, and he still sees, but not far.</summary>
    public bool IsResting => Sitting > CountsAsSeated;

    /// <summary>True when he sleeps: he sees and hears nothing. Only a loud noise wakes him.</summary>
    public bool IsAsleep => IsResting && Activity != null && Activity.pose == GuardPose.Sleep;

    public bool IsChasing => state is ChaseState;

    /// <summary>True when something was wrong and he goes to look.</summary>
    public bool IsSearching => state is SearchState;

    /// <summary>True in his ordinary day.</summary>
    public bool IsInRoutine => state == routine;

    /// <summary>True while he runs: after the hero, or to a place he was sent to.</summary>
    public bool IsRunning => IsChasing || (state is ErrandState errand && errand.Runs);

    /// <summary>True for a short time when he stands and does nothing: the sign that something is about to change.</summary>
    public bool IsStanding => secondsLeftStanding > 0f;

    /// <summary>True when he was sent somewhere and has not finished.</summary>
    public bool HasErrand => errands.Current != null;

    /// <summary>True when the hero is the reason he was sent.</summary>
    public bool IsBusyWithHero => HasErrand && errands.Current.isAboutHero;

    /// <summary>True when he can be sent after the hero: he is awake and in his ordinary day.</summary>
    public bool IsFree => IsInRoutine && !HasErrand && !IsAsleep;

    /// <summary>What he does in his ordinary day now, or null.</summary>
    public GuardActivity Activity => routine.Activity;

    /// <summary>True when he does it now, and not only on his way to it.</summary>
    public bool IsAtActivity => IsInRoutine && routine.IsThere;

    /// <summary>True when he stands and listens.</summary>
    public bool IsListening => IsInRoutine && routine.IsListening;

    /// <summary>His talks with the other guards.</summary>
    public GuardTalk Talk => routine.Talk;

    /// <summary>How far he is from the hero, in meters along the floor.</summary>
    public float DistanceToHero
    {
        get
        {
            Vector3 toHero = team.HeroPlace - transform.position;
            toHero.y = 0f;
            return toHero.magnitude;
        }
    }

    private bool HasSeatNow => IsAtActivity && Activity.HasSeat && !IsStanding;

    private void Awake()
    {
        Motor = GetComponent<GuardMotor>();
        Eyes = GetComponent<ThinkingEyes>();
        routine = new RoutineState(this);
        state = routine;
    }

    private void OnEnable()
    {
        startWalking.Subscribe(WakeUp);
        playerCaught.Subscribe(CalmAfterCatch);
        heroRecovered.Subscribe(WakeUp);
    }

    private void OnDisable()
    {
        startWalking.Unsubscribe(WakeUp);
        playerCaught.Unsubscribe(CalmAfterCatch);
        heroRecovered.Unsubscribe(WakeUp);
    }

    private void WakeUp()
    {
        isAwake = true;
    }

    // Until the hero opens his eyes again the guards stay as they are. A guard who had nothing to do with the hero goes on with it after that.
    private void CalmAfterCatch()
    {
        isAwake = false;
        BeWorriedAtLeast(plan.worryAfterCatch);
        if (IsBusyWithHero)
        {
            errands.Next();
            BackToRoutine();
        }
        else if (IsChasing || IsSearching)
        {
            BackToRoutine();
        }
    }

    private void Update()
    {
        // A catch in the middle of the frame stops him too.
        for (float left = Time.deltaTime; left > 0f && isAwake; left -= LongestMoment)
        {
            Live(Mathf.Min(left, LongestMoment), true);
        }
    }

    /// <summary>He lives this many seconds. notices is false for the time before the day, when there is nobody to see.</summary>
    public void Live(float seconds, bool notices)
    {
        Clock += seconds;
        Motor.Relax(seconds);
        Worry = Mathf.MoveTowards(Worry, 0f, seconds / plan.secondsToCalmDown);
        Sitting = Mathf.Lerp(Sitting, HasSeatNow ? 1f : 0f, plan.sitDownRate * seconds);
        Eyes.LookLike(this);
        if (notices)
        {
            Notice();
        }
        if (IsStanding)
        {
            Stand(seconds);
            return;
        }
        if (IsInRoutine && HasErrand)
        {
            state = new ErrandState(this, errands.Current);
        }
        state.Tick(seconds);
    }

    private void Stand(float seconds)
    {
        secondsLeftStanding -= seconds;
        if (turnsTo.HasValue)
        {
            Motor.TurnBody(turnsTo.Value, plan.quickTurnRate, seconds);
        }
        if (!IsStanding)
        {
            turnsTo = null;
        }
    }

    /// <summary>What his eyes and ears tell him in this moment.</summary>
    private void Notice()
    {
        if (IsChasing || IsAsleep)
        {
            return;
        }
        if (Eyes.Exposure >= 1f)
        {
            team.HeroWasSeen(this);
        }
        else if (!IsInRoutine)
        {
            return;
        }
        else if (Eyes.SeesHero && Eyes.Exposure > plan.comesToLookAt)
        {
            Search(team.HeroPlace, true, false);
        }
        else if (team.HeroIsHeardBy(this))
        {
            GoLook(team.HeroPlace, plan.worryFromSteps, false, false);
        }
    }

    // ---------------------------------------------------------------- what others tell him to do

    /// <summary>
    /// Something was wrong at this place. He stops for a moment, and goes to look. A guard who runs after the hero doesn't listen,
    /// and a guard who was sent somewhere leaves it only when he is worried enough to run.
    /// </summary>
    public void Search(Vector3 place, bool sawSomeone, bool runs)
    {
        GoLook(place, sawSomeone ? plan.worryFromShadow : plan.worryFromNoise, sawSomeone, runs);
    }

    private void GoLook(Vector3 place, float worry, bool sawSomeone, bool runs)
    {
        if (IsChasing || (HasErrand && !runs))
        {
            return;
        }
        BeWorried(worry);
        Talk.Stop();
        // Somebody he half saw before is not forgotten because of a new noise.
        bool stillLooksForSomeone = state is SearchState search && search.SawSomeone;
        state = new SearchState(this, place, sawSomeone || stillLooksForSomeone, runs);
        float seconds = runs ? plan.stopBeforeRun : plan.stopBeforeSearch.Random();
        StandAndTurn(seconds + (IsResting ? plan.getUpToSearchSeconds : 0f), GuardSight.FacingOf(place - transform.position));
    }

    /// <summary>
    /// He saw the hero outside: he is surprised for a moment, and then he runs after him. A guard who knows where the hero is
    /// (the cell was empty, or he saw the hole) runs at once, and until he has him.
    /// </summary>
    public void Chase(bool knowsWhereHeIs)
    {
        state = new ChaseState(this, knowsWhereHeIs);
        StandFor(knowsWhereHeIs ? 0f : plan.surprisedSeconds);
    }

    /// <summary>Sends him to do something. He gets up first. If the hero interrupts him, he goes back to it later. done can be null.</summary>
    public void Send(GuardErrand errand, Action done)
    {
        if (!errands.Add(errand, done))
        {
            return;
        }
        Talk.Stop();
        if (IsChasing)
        {
            return; // He does it when the chase is over.
        }
        Motor.Stop();
        state = new ErrandState(this, errand);
        StandFor(plan.getUpSeconds + (IsResting ? plan.getUpFromSeatSeconds : 0f));
    }

    /// <summary>True while this is what he was sent to do.</summary>
    public bool IsSentTo(GuardErrand errand)
    {
        return errands.Current == errand;
    }

    /// <summary>Adds to his worry. It stays between 0 and 1.</summary>
    public void BeWorried(float more)
    {
        Worry = Mathf.Clamp01(Worry + more);
    }

    /// <summary>Raises his worry until it is at least this much.</summary>
    public void BeWorriedAtLeast(float worry)
    {
        Worry = Mathf.Max(Worry, worry);
    }

    // ---------------------------------------------------------------- what his states ask for

    /// <summary>He goes back to his ordinary day, or to what he was sent to do before.</summary>
    public void BackToRoutine()
    {
        routine.Leave();
        Motor.Stop();
        state = routine;
    }

    /// <summary>What he was sent to do is done. First he is free again, because what happens next may send him somewhere else.</summary>
    public void FinishErrand()
    {
        Action done = errands.Next();
        BackToRoutine();
        done?.Invoke();
    }

    /// <summary>Finds a way to a tile and starts on it. variety is how different it can be from the shortest way.</summary>
    public void GoTo(Vector2Int tile, float variety)
    {
        Vector2Int here = Map.Nearest(Map.TileAt(transform.position));
        Motor.SetWay(GuardPaths.Find(Map, here, tile, variety, UnityEngine.Random.Range(0, int.MaxValue)));
    }

    /// <summary>He stands for a moment. Then he goes on with what he did.</summary>
    public void StandFor(float seconds)
    {
        secondsLeftStanding = seconds;
        turnsTo = null;
    }

    /// <summary>He stands for a moment and turns to face this way, in degrees around the up axis.</summary>
    public void StandAndTurn(float seconds, float facing)
    {
        StandFor(seconds);
        turnsTo = facing;
    }

    /// <summary>A slow move from side to side: how far to each side, and how fast, in radians of the wave in a second. ahead starts it in another place.</summary>
    public float Wave(float size, float speed, float ahead = 0f)
    {
        return size * Mathf.Sin(Clock * speed + ahead);
    }
}
