using UnityEngine;

/// <summary>
/// The hero prays in a quiet place, and his hope goes up. The design limits it with rules, so hope stays precious:
/// he prays only where it is quiet (no guard close by), he has to wait between prayers, and a verse grows weaker
/// when it is repeated: the first prayer of a level gives everything, the second half, and the third nothing.
/// A prayer that touches him brings a verse, which is seen inside the world (VerseSight).
/// </summary>
public class Prayer : MonoBehaviour
{
    [SerializeField] private Hope hope;
    [SerializeField] private ThoughtLine thoughts;

    [Tooltip("Shows a verse in the world after a prayer")]
    [SerializeField] private VerseSight verses;

    [Tooltip("The guards of the level. A place is quiet only when all of them are far")]
    [SerializeField] private Transform[] guards;

    [Tooltip("The hope the first prayer gives. 20 in the design")]
    [SerializeField] private int fullGain = 20;

    [Tooltip("Seconds he has to wait between prayers. The design: a minute on day 23, and longer in every level")]
    [SerializeField] private float secondsBetweenPrayers = 60f;

    [Tooltip("A guard closer than this, in meters, means the place is not quiet. The design: five tiles")]
    [SerializeField] private float quietDistance = 7.5f;

    [Tooltip("Raised after a prayer that gave hope. The sound listens to it")]
    [SerializeField] private GameEvent prayed;

    [Header("What he thinks")]
    [SerializeField] private string thoughtWhenTooSoon = "The words don't come yet. Later.";
    [SerializeField] private string thoughtWhenWornOut = "The words no longer reach me. I need something new.";
    [SerializeField] private string thoughtWhenFull = "I am as steady as I can be here. I will keep the words for a harder hour.";

    [Tooltip("The short reason shown next to the hope bar when the hope changes")]
    [SerializeField] private string reason = "a prayer";

    [Tooltip("Seconds a thought about praying stays on the screen")]
    [SerializeField] private float thoughtSeconds = 6f;

    // All the prayers of the level, for the wait between them.
    private int prayersSaid;
    // The prayers since he last learned a new verse, for how much a prayer still gives.
    private int prayersWithTheseWords;
    private float lastPrayerTime;

    /// <summary>
    /// He found new words. The design: "the words no longer touch. Something new is needed". The next prayer
    /// gives everything again, like the first one. The wait between prayers stays.
    /// </summary>
    public void FindNewWords()
    {
        prayersWithTheseWords = 0;
    }

    /// <summary>Called by a quiet place when the hero finished holding the key there. The place is locked while it isn't quiet.</summary>
    public void Pray()
    {
        if (PrayerRules.SecondsToWait(Time.time, lastPrayerTime, secondsBetweenPrayers, prayersSaid) > 0f)
        {
            thoughts.Show(thoughtWhenTooSoon, thoughtSeconds);
            return;
        }
        int gain = PrayerRules.Gain(prayersWithTheseWords, fullGain);
        if (gain == 0)
        {
            thoughts.Show(thoughtWhenWornOut, thoughtSeconds);
            return;
        }
        if (hope.IsAtTheTop)
        {
            thoughts.Show(thoughtWhenFull, thoughtSeconds);
            return;
        }
        prayersSaid++;
        prayersWithTheseWords++;
        lastPrayerTime = Time.time;
        verses.ShowNext();
        hope.Add(gain, reason);
        prayed.Raise();
    }

    /// <summary>True when no guard is close to the hero, so he can pray.</summary>
    public bool IsQuiet()
    {
        foreach (Transform guard in guards)
        {
            if (Vector3.Distance(guard.position, transform.position) < quietDistance)
            {
                return false;
            }
        }
        return true;
    }
}
