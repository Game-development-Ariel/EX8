using UnityEngine;

/// <summary>
/// The rules of a level, like TutorialRound for the tutorial: being caught costs hope, and the level is won when its
/// tasks are done and the hero is back on his mattress, a few quiet seconds after the last thing that happened. The last level is won the moment its tasks are done:
/// the last task is the way out, and there is no going back to the mattress.
/// </summary>
public class LevelRound : MonoBehaviour
{
    [SerializeField] private Hope hope;
    [SerializeField] private LevelTasks tasks;
    [SerializeField] private Mattress mattress;

    [Header("Events")]
    [SerializeField] private GameEvent playerCaught;
    [SerializeField] private GameEvent levelWon;

    [Tooltip("Raised when he was caught too many times in one day. The level then starts again")]
    [SerializeField] private GameEvent dayLost;

    [Tooltip("How much hope is lost every time the hero is caught. The design: 5 on the easy level, 10 on the medium, 20 on the hard")]
    [SerializeField] private int hopeLostWhenCaught = 10;

    [Tooltip("The first words of why the hope went down after a catch, shown next to the hope bar")]
    [SerializeField] private string reasonWhenCaught = "caught";

    [Tooltip("Knows who caught him, and how")]
    [SerializeField] private LastCatch lastCatch;

    [Tooltip("With this catch the day is lost and starts again from its beginning. 0 means a catch never ends the day by itself")]
    [SerializeField] private int catchesThatLoseTheDay;

    [Tooltip("Written between the number of catches and the number that loses the day, like the word in \"2 of 4\"")]
    [SerializeField] private string wordBetweenNumbers = " of ";

    [Tooltip("Written before the reason of the catch")]
    [SerializeField] private string beforeTheReason = ": ";

    [Tooltip("True when the level ends only on the mattress. False for the last level, which ends at the way out")]
    [SerializeField] private bool endsOnMattress = true;

    [Tooltip("Seconds after a catch in which another catch is not counted: two guards who see him together catch him once")]
    [SerializeField] private float secondsOneCatchLasts = 3f;

    [Tooltip("Seconds of quiet before the day ends, after the last task was done or after a catch, so the last thought can be read")]
    [SerializeField] private float quietSecondsBeforeTheEnd = 4f;

    private bool isWon;
    private bool wasCaught;
    private bool waitsToPayForCatch;
    private float lastCatchTime;
    private float lastEventTime;

    /// <summary>True when the tasks are done and all that is left is to get back to the mattress.</summary>
    public bool OnlyTheWayBackIsLeft => !isWon && endsOnMattress && tasks.AllDone;

    /// <summary>How many times he was caught today.</summary>
    public int Catches { get; private set; }

    /// <summary>True when the day was lost because of the catches, and not because the hope ran out.</summary>
    public bool WasCaughtTooOften => catchesThatLoseTheDay > 0 && Catches >= catchesThatLoseTheDay;

    private void OnEnable()
    {
        playerCaught.Subscribe(OnCaught);
        tasks.Changed += OnTasksChanged;
    }

    private void OnDisable()
    {
        playerCaught.Unsubscribe(OnCaught);
        tasks.Changed -= OnTasksChanged;
    }

    private void OnTasksChanged()
    {
        lastEventTime = Time.time;
    }

    private void OnCaught()
    {
        lastEventTime = Time.time;
        if (isWon || (wasCaught && Time.time < lastCatchTime + secondsOneCatchLasts))
        {
            return;
        }
        wasCaught = true;
        lastCatchTime = Time.time;
        // The price is paid in the next frame, after everyone who listens to the catch has heard it.
        // If the hope runs out because of it, the lost day then comes after the catch and not in the middle of it.
        waitsToPayForCatch = true;
    }

    private void PayForCatch()
    {
        Catches++;
        if (WasCaughtTooOften)
        {
            // The day is over, so there is no hope to take: the level starts again with the hope of a new day.
            dayLost.Raise();
            return;
        }
        hope.Lose(hopeLostWhenCaught, WhyCaught());
    }

    /// <summary>For example "caught 2 of 4: a guard saw me".</summary>
    private string WhyCaught()
    {
        string why = reasonWhenCaught;
        if (catchesThatLoseTheDay > 0)
        {
            why += " " + Catches + wordBetweenNumbers + catchesThatLoseTheDay;
        }
        return lastCatch.Reason.Length > 0 ? why + beforeTheReason + lastCatch.Reason : why;
    }

    private void Update()
    {
        if (waitsToPayForCatch)
        {
            waitsToPayForCatch = false;
            PayForCatch();
            return;
        }
        bool isAtTheEnd = tasks.AllDone && (mattress.HeroIsOnIt || !endsOnMattress);
        if (!isAtTheEnd)
        {
            // The quiet seconds are counted from the moment everything is done and he is home.
            lastEventTime = Time.time;
        }
        // The last level ends at the way out, at once: nobody may catch him between the last task and the end.
        bool wasQuiet = !endsOnMattress || Time.time >= lastEventTime + quietSecondsBeforeTheEnd;
        if (!isWon && isAtTheEnd && wasQuiet)
        {
            isWon = true;
            levelWon.Raise();
        }
    }
}
