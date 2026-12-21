using UnityEngine;

/// <summary>
/// Time itself takes hope away: every minute in the tunnel costs a few points (the design: more in every level).
/// It starts when the hero wakes up and stops when the level ends. This is why waiting forever is not safe,
/// and why the player has to choose between another careful minute and going out now.
/// </summary>
public class HopeDrain : MonoBehaviour
{
    [SerializeField] private Hope hope;

    [Tooltip("How much hope a whole minute costs")]
    [SerializeField] private float hopeLostPerMinute = 3f;

    [SerializeField] private GameEvent heroAwake;
    [SerializeField] private GameEvent levelWon;

    [Tooltip("Raised when the hope ran out for the second time and the day is lost. Can be empty")]
    [SerializeField] private GameEvent dayLost;

    [Tooltip("The hero's hunger: while he is hungry the hope falls faster. Empty in a level without hunger")]
    [SerializeField] private Hunger hunger;

    [Tooltip("The verses in the stone: next to one of them the hope doesn't fall")]
    [SerializeField] private VerseWall verses;

    private bool isRunning;

    // The hope is a whole number, so the part of a point that passed is kept here until it is a whole point.
    private float partOfPoint;

    private void OnEnable()
    {
        heroAwake.Subscribe(Begin);
        levelWon.Subscribe(Stop);
        if (dayLost != null)
        {
            dayLost.Subscribe(Stop);
        }
    }

    private void OnDisable()
    {
        heroAwake.Unsubscribe(Begin);
        levelWon.Unsubscribe(Stop);
        if (dayLost != null)
        {
            dayLost.Unsubscribe(Stop);
        }
    }

    private void Begin()
    {
        isRunning = true;
    }

    private void Stop()
    {
        isRunning = false;
    }

    private void Update()
    {
        if (!isRunning || (verses != null && verses.HoldsHim))
        {
            return;
        }
        float times = hunger != null ? hunger.HopeDrainTimes : 1f;
        partOfPoint += times * hopeLostPerMinute * Time.deltaTime / Waves.SecondsPerMinute;
        if (partOfPoint >= 1f)
        {
            partOfPoint -= 1f;
            hope.Lose(1);
        }
    }
}
