using UnityEngine;

/// <summary>
/// Every so often a guard comes to see that the hero is in his cell. An empty cell sends him to run after the hero, and an open shaft
/// is found. On day 140 the checks start only after something was wrong, and on the last night they start by themselves.
/// </summary>
public class CellRounds : MonoBehaviour
{
    [SerializeField] private GuardTeam team;
    [SerializeField] private GameEvent heroAwake;
    [SerializeField] private GameEvent playerCaught;

    [Tooltip("The guards in the order they are sent: the first one who is free goes")]
    [SerializeField] private GuardBrain[] goesFirst = new GuardBrain[0];

    [Tooltip("True when the checks start with the day")]
    [SerializeField] private bool startsWithTheDay;

    [SerializeField] private float secondsToFirstCheck = 75f;
    [SerializeField] private float secondsBetweenChecks = 75f;

    [Tooltip("This many seconds before a check the keys are heard. 0 for no warning")]
    [SerializeField] private float keysBeforeCheck;

    [Tooltip("Raised when the keys are heard")]
    [SerializeField] private GameEvent cellCheckComing;

    [SerializeField] private string thoughtWhenComing = "A guard is on his way to the cell. I have to be there before him.";

    private bool heardKeys;
    private bool wasChecking;

    /// <summary>True from the moment the guards check the cell again and again.</summary>
    public bool HaveStarted { get; private set; }

    public float SecondsToNextCheck { get; private set; }

    /// <summary>True when the next check is close enough to hear the keys.</summary>
    public bool KeysAreHeard => HaveStarted && !team.IsCheckingTheCell && SecondsToNextCheck < keysBeforeCheck;

    /// <summary>True when the time to the next check is known, and not only the sound of the keys.</summary>
    public bool TimeIsKnown => HaveStarted && keysBeforeCheck <= 0f;

    private void Awake()
    {
        SecondsToNextCheck = secondsToFirstCheck;
    }

    private void OnEnable()
    {
        heroAwake.Subscribe(StartTheDay);
        playerCaught.Subscribe(StartAgain);
    }

    private void OnDisable()
    {
        heroAwake.Unsubscribe(StartTheDay);
        playerCaught.Unsubscribe(StartAgain);
    }

    private void StartTheDay()
    {
        if (startsWithTheDay)
        {
            Begin();
        }
    }

    /// <summary>He was caught outside: from now on they check, and the next check is a whole round away.</summary>
    private void StartAgain()
    {
        Begin();
        Wait();
    }

    /// <summary>From now on a guard comes again and again.</summary>
    public void Begin()
    {
        HaveStarted = true;
    }

    /// <summary>The next check is no later than this many seconds from now.</summary>
    public void ComeWithin(float seconds)
    {
        SecondsToNextCheck = Mathf.Min(SecondsToNextCheck, seconds);
    }

    /// <summary>The next check is no sooner than this many seconds from now.</summary>
    public void NotBefore(float seconds)
    {
        SecondsToNextCheck = Mathf.Max(SecondsToNextCheck, seconds);
    }

    private void Update()
    {
        if (!HaveStarted)
        {
            return;
        }
        if (team.IsCheckingTheCell)
        {
            wasChecking = true;
            return;
        }
        if (wasChecking)
        {
            Wait();
        }
        SecondsToNextCheck -= Time.deltaTime;
        if (KeysAreHeard && !heardKeys)
        {
            heardKeys = true;
            cellCheckComing.Raise();
        }
        if (SecondsToNextCheck <= 0f)
        {
            GuardBrain guard = System.Array.Find(goesFirst, other => !other.HasErrand && !other.IsChasing);
            if (guard != null)
            {
                team.LookIntoTheCell(guard, thoughtWhenComing);
            }
        }
    }

    private void Wait()
    {
        wasChecking = false;
        heardKeys = false;
        SecondsToNextCheck = secondsBetweenChecks;
    }
}
