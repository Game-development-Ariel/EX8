using UnityEngine;

/// <summary>
/// Collects what the sound of a level follows: how close the danger is, if somebody runs after him, a prayer, a verse, the blows,
/// the journal, his hope and the power. The music, the heart and the hum of the cameras read it and don't know the game.
/// It uses the real time, because the time of the game stands while he reads and while a verse is in the air.
/// </summary>
public class HeroEars : MonoBehaviour
{
    [SerializeField] private DangerMeter danger;

    [Tooltip("The guards who think. Empty in a level with fixed routes, where nobody runs after him")]
    [SerializeField] private GuardTeam team;

    [Tooltip("The hero's hands. Holding the key in a quiet place is a prayer")]
    [SerializeField] private Interactor hands;
    [SerializeField] private VerseSight verses;
    [SerializeField] private JournalView journal;
    [SerializeField] private Hope hope;

    [Header("Events")]
    [SerializeField] private GameEvent playerCaught;
    [SerializeField] private GameEvent powerOut;
    [SerializeField] private GameEvent powerBack;
    [SerializeField] private GameEvent levelWon;

    [Tooltip("Seconds after a catch in which only the blows are heard")]
    [SerializeField] private float secondsOfBlows = 3.4f;

    private float blowsLeft;
    private bool powerIsOut;
    private bool dayIsOver;

    public HeardMoment Now { get; private set; }

    /// <summary>What his heart feels, from 0 to 1. It rises fast and calms down slowly.</summary>
    public float Fear { get; private set; }

    /// <summary>1 while somebody runs after him. After it, it falls slowly to 0.</summary>
    public float Chase { get; private set; }

    private void OnEnable()
    {
        playerCaught.Subscribe(StartBlows);
        powerOut.Subscribe(LosePower);
        powerBack.Subscribe(GetPowerBack);
        levelWon.Subscribe(EndDay);
    }

    private void OnDisable()
    {
        playerCaught.Unsubscribe(StartBlows);
        powerOut.Unsubscribe(LosePower);
        powerBack.Unsubscribe(GetPowerBack);
        levelWon.Unsubscribe(EndDay);
    }

    private void StartBlows()
    {
        blowsLeft = secondsOfBlows;
    }

    private void LosePower()
    {
        powerIsOut = true;
    }

    private void GetPowerBack()
    {
        powerIsOut = false;
    }

    private void EndDay()
    {
        dayIsOver = true;
    }

    private void Update()
    {
        // The pause window stops every sound, so nothing moves on under it.
        if (AudioListener.pause)
        {
            return;
        }
        float seconds = Time.unscaledDeltaTime;
        blowsLeft = Mathf.Max(0f, blowsLeft - seconds);
        HeardMoment moment = Listen();
        Now = moment;
        Fear = HeartRules.NextFear(Fear, moment.HasVerse || moment.IsBeaten ? 0f : moment.Danger, seconds);
        Chase = MusicMix.NextChase(moment.IsChased && !moment.IsBeaten, Chase, seconds);
    }

    private HeardMoment Listen()
    {
        return new HeardMoment
        {
            Danger = danger.Danger,
            IsChased = SomeoneRunsAfterHim(),
            IsPraying = hands.IsWorking && hands.Current.TryGetComponent(out QuietPlace _),
            HasVerse = verses.IsShowing,
            IsBeaten = blowsLeft > 0f,
            IsReading = journal.IsOpen,
            IsInDespair = HopeStates.Of(hope.Current) == HopeState.Despair,
            PowerIsOut = powerIsOut,
            DayIsOver = dayIsOver,
        };
    }

    private bool SomeoneRunsAfterHim()
    {
        if (team == null)
        {
            return false;
        }
        foreach (GuardBrain guard in team.Guards)
        {
            if (guard.IsChasing)
            {
                return true;
            }
        }
        return team.IsLookingForHim;
    }
}
