using UnityEngine;

/// <summary>
/// A guard who thinks. It holds what he is busy with (a GuardState), notices what his eyes and ears tell him, and moves him from one
/// to the other: from his routine to a search when something is wrong, and to a chase when he is sure.
/// How worried he is changes what he wants to do. It rises when something is wrong and calms down slowly.
/// </summary>
[RequireComponent(typeof(GuardMotor))]
[RequireComponent(typeof(GuardVision))]
public class GuardBrain : MonoBehaviour
{
    [SerializeField] private GuardPlan plan;

    [Tooltip("Which character of the plan he is. 0 is the first")]
    [SerializeField] private int characterNumber;

    [SerializeField] private GuardTeam team;

    [Tooltip("His body, to sit down")]
    [SerializeField] private GuardBody body;

    [Tooltip("His light. It is off while he sleeps")]
    [SerializeField] private GameObject flashlight;

    [Tooltip("Raised when the opening is over. The guard stands still until then")]
    [SerializeField] private GameEvent startWalking;

    [Tooltip("When the hero is caught everyone goes back to his place, a little more worried")]
    [SerializeField] private GameEvent playerCaught;

    [Tooltip("Raised when the hero can move again after a catch. Until then the guards stand still")]
    [SerializeField] private GameEvent heroRecovered;

    private GuardState state;
    private RoutineState routine;
    private bool isAwake;
    private float secondsLeftStanding;
    private Vector3 looksAtWhileStanding;

    public GuardPlan Plan => plan;
    public GuardCharacter Character => plan.characters[characterNumber];
    public GuardTeam Team => team;
    public GuardMap Map => team.Map;
    public GuardMotor Motor { get; private set; }
    public GuardVision Eyes { get; private set; }

    /// <summary>How worried he is, from 0 (calm) to 1.</summary>
    public float Worry { get; private set; }

    public bool IsAsleep => state.Pose == GuardPose.Sleep;
    public bool IsResting => state.Pose == GuardPose.Sit || IsAsleep;
    public bool IsChasing => state is ChaseState;

    /// <summary>True when he was sent somewhere and is not back yet.</summary>
    public bool HasErrand => state is ErrandState;

    /// <summary>True when he can be sent somewhere: he is awake and in his ordinary day.</summary>
    public bool IsFree => state == routine && !IsAsleep;

    /// <summary>What he does in his ordinary day now, or null.</summary>
    public GuardActivity Activity => routine.Activity;

    private void Awake()
    {
        Motor = GetComponent<GuardMotor>();
        Eyes = GetComponent<GuardVision>();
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

    // Until the hero opens his eyes again the guards stand where they are.
    private void CalmAfterCatch()
    {
        isAwake = false;
        secondsLeftStanding = 0f;
        BackToRoutine();
        BeWorried(plan.worryAfterCatch - Worry);
    }

    private void Update()
    {
        if (!isAwake || Time.deltaTime <= 0f)
        {
            return;
        }
        Worry = Mathf.MoveTowards(Worry, 0f, Time.deltaTime / plan.secondsToCalmDown);
        Notice();
        if (secondsLeftStanding > 0f)
        {
            // A short stop: the sign that something is about to change.
            secondsLeftStanding -= Time.deltaTime;
            Motor.TurnBody(looksAtWhileStanding);
        }
        else
        {
            state.Tick();
        }
        body.Sit(IsResting);
        Eyes.enabled = !IsAsleep;
        flashlight.SetActive(!IsAsleep);
    }

    /// <summary>What his eyes and ears tell him in this frame.</summary>
    private void Notice()
    {
        if (IsChasing || IsAsleep)
        {
            return;
        }
        if (Eyes.Exposure >= 1f)
        {
            team.HeroWasSeen(this);
            return;
        }
        if (!state.CanBeDisturbed)
        {
            return;
        }
        if (Eyes.Exposure > plan.comesToLookAt)
        {
            Search(team.HeroPlace, true, false);
        }
        else if (team.HeroIsHeardBy(this))
        {
            Search(team.HeroPlace, false, false);
        }
    }

    // ---------------------------------------------------------------- what others tell him to do

    /// <summary>Something was wrong at this place. He stops for a moment, and goes to look.</summary>
    public void Search(Vector3 place, bool sawSomeone, bool runs)
    {
        routine.Leave();
        BeWorried(plan.worryFromSign);
        state = new SearchState(this, place, sawSomeone, runs);
        StopFor(Random.Range(plan.stopBeforeSearch.x, plan.stopBeforeSearch.y), place - transform.position);
    }

    /// <summary>He saw the hero outside, or knows that he is outside. From here he runs.</summary>
    public void Chase(bool knowsWhereHeIs)
    {
        routine.Leave();
        BeWorried(1f);
        state = new ChaseState(this, knowsWhereHeIs);
        StopFor(plan.surprisedSeconds, team.HeroPlace - transform.position);
    }

    public void Send(GuardErrand errand)
    {
        routine.Leave();
        secondsLeftStanding = 0f;
        state = new ErrandState(this, errand);
    }

    public void BackToRoutine()
    {
        routine.Leave();
        Motor.Stop();
        state = routine;
    }

    /// <summary>Adds to his worry. It stays between 0 and 1.</summary>
    public void BeWorried(float more)
    {
        Worry = Mathf.Clamp01(Worry + Mathf.Max(0f, more));
    }

    // ---------------------------------------------------------------- what his states ask for

    /// <summary>Finds a way to a tile and starts on it. variety is how different it can be from the shortest way.</summary>
    public void GoTo(Vector2Int tile, float variety)
    {
        Vector2Int here = Map.Nearest(Map.TileAt(transform.position));
        Motor.SetWay(GuardPaths.Find(Map, here, tile, variety, Random.Range(0, int.MaxValue)));
    }

    /// <summary>He stands for a moment and turns to a direction. Then he goes on with what he did.</summary>
    public void StopFor(float seconds, Vector3 direction)
    {
        secondsLeftStanding = seconds;
        looksAtWhileStanding = direction;
    }
}
