using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Writes down what the player does in a stage, and saves it to the cloud: when he wakes up (a new try), when he is caught,
/// when the day is lost, when the stage is won, when he leaves, and every minute, so also a player who gives up leaves a record.
/// It only listens to the events of the game. The game plays the same without it.
/// </summary>
public class StageRecorder : MonoBehaviour
{
    [Tooltip("The place of the stage in the game, counted from 0: the tutorial")]
    [SerializeField] private int stageNumber;

    [Header("Events it listens to")]
    [SerializeField] private GameEvent heroAwake;
    [SerializeField] private GameEvent playerCaught;
    [SerializeField] private GameEvent levelWon;

    [Tooltip("Empty in the tutorial, which can't be lost")]
    [SerializeField] private GameEvent dayLost;

    [Tooltip("Seconds after a catch in which another catch is not counted, as in the rules of the level")]
    [SerializeField] private float secondsOneCatchLasts = 3f;

    [Tooltip("Seconds between one save and the next when nothing happens")]
    [SerializeField] private float secondsBetweenSaves = 60f;

    private PlayerSession session;
    private StageRecord record;
    private bool isRunning;
    private float trySeconds;
    private float lastCatchTime = float.NegativeInfinity;
    private float lastSaveTime;

    private void Awake()
    {
        session = PlayerSession.Current;
    }

    private void OnEnable()
    {
        heroAwake.Subscribe(BeginTry);
        playerCaught.Subscribe(OnCaught);
        levelWon.Subscribe(OnWon);
        if (dayLost != null)
        {
            dayLost.Subscribe(OnDayLost);
        }
    }

    // It also runs when the scene closes: the player went back to the menu or started again in the middle of a try.
    private void OnDisable()
    {
        heroAwake.Unsubscribe(BeginTry);
        playerCaught.Unsubscribe(OnCaught);
        levelWon.Unsubscribe(OnWon);
        if (dayLost != null)
        {
            dayLost.Unsubscribe(OnDayLost);
        }
        if (isRunning)
        {
            EndTry();
        }
    }

    private void Update()
    {
        if (!isRunning)
        {
            return;
        }
        // The game's clock stands still in the pause window, so only real playing is counted.
        trySeconds += Time.deltaTime;
        record.secondsPlayed += Time.deltaTime;
        if (Time.time >= lastSaveTime + secondsBetweenSaves)
        {
            Save();
        }
    }

    private void BeginTry()
    {
        // Taken here and not in Awake: in the tutorial's scene the player signs in only after this script woke up.
        record = session.Save.Stage(SceneManager.GetActiveScene().name);
        record.tries++;
        trySeconds = 0f;
        isRunning = true;
        Save();
    }

    private void OnCaught()
    {
        if (isRunning && Time.time >= lastCatchTime + secondsOneCatchLasts)
        {
            lastCatchTime = Time.time;
            record.catches++;
            Save();
        }
    }

    private void OnDayLost()
    {
        if (isRunning)
        {
            record.daysLost++;
            EndTry();
        }
    }

    private void OnWon()
    {
        if (isRunning)
        {
            record.AddWin(trySeconds);
            session.Save.FinishStage(stageNumber);
            EndTry();
        }
    }

    private void EndTry()
    {
        isRunning = false;
        Save();
    }

    private void Save()
    {
        lastSaveTime = Time.time;
        // The game goes on and does not wait for the cloud.
        _ = session.SaveProgress();
    }
}
