using UnityEngine;

/// <summary>
/// The hero prays in a quiet place, and his hope goes up. The design limits it with rules, so hope stays precious:
/// he prays only where it is quiet (no guard close by), he has to wait between prayers, and a verse grows weaker
/// when it is repeated: the first prayer of a level gives everything, the second half, and the third nothing.
/// Each level brings its own verses, said in order.
/// </summary>
public class Prayer : MonoBehaviour
{
    [SerializeField] private Hope hope;
    [SerializeField] private ThoughtLine thoughts;

    [Tooltip("The guards of the level. A place is quiet only when all of them are far")]
    [SerializeField] private Transform[] guards;

    [Tooltip("The verses of this level, in the order they are said")]
    [TextArea]
    [SerializeField] private string[] verses;

    [Tooltip("The hope the first prayer gives. 20 in the design")]
    [SerializeField] private int fullGain = 20;

    [Tooltip("Seconds he has to wait between prayers. The design: a minute on day 23, and longer in every level")]
    [SerializeField] private float secondsBetweenPrayers = 60f;

    [Tooltip("A guard closer than this, in meters, means the place is not quiet. The design: five tiles")]
    [SerializeField] private float quietDistance = 7.5f;

    [Tooltip("Raised after a prayer that gave hope. The sound listens to it")]
    [SerializeField] private GameEvent prayed;

    [Header("What he thinks")]
    [SerializeField] private string thoughtWhenNotQuiet = "Not now. Someone is close.";
    [SerializeField] private string thoughtWhenTooSoon = "The words don't come yet. Later.";
    [SerializeField] private string thoughtWhenWornOut = "The words no longer reach me. I need something new.";
    [SerializeField] private string thoughtWhenFull = "I am as steady as I can be here. I will keep the words for a harder hour.";

    [Tooltip("The short reason shown next to the hope bar when the hope changes")]
    [SerializeField] private string reason = "a prayer";

    [SerializeField] private float thoughtSeconds = 6f;
    [SerializeField] private float verseSeconds = 9f;

    // All the prayers of the level, for the wait between them and for the order of the verses.
    private int prayersSaid;
    // The prayers since he last learned a new verse, for how much a prayer still gives.
    private int prayersWithTheseWords;
    // The verse he found in the tunnel. Empty until then.
    private string learnedVerse = "";
    private float lastPrayerTime;

    /// <summary>
    /// He found new words. The design: "the words no longer touch. Something new is needed". The next prayer says them,
    /// and it gives everything again, like the first one. The wait between prayers stays.
    /// </summary>
    public void Learn(string verse)
    {
        learnedVerse = verse;
        prayersWithTheseWords = 0;
    }

    /// <summary>Called by a quiet place when the hero finished holding the key there.</summary>
    public void Pray()
    {
        if (!IsQuiet())
        {
            thoughts.Show(thoughtWhenNotQuiet, thoughtSeconds);
            return;
        }
        if (PrayerRules.SecondsToWait(Time.time, lastPrayerTime, secondsBetweenPrayers, prayersSaid) > 0f)
        {
            thoughts.Show(thoughtWhenTooSoon, thoughtSeconds);
            return;
        }
        int gain = PrayerRules.Gain(prayersWithTheseWords, fullGain);
        if (gain == 0 || (verses.Length == 0 && learnedVerse.Length == 0))
        {
            thoughts.Show(thoughtWhenWornOut, thoughtSeconds);
            return;
        }
        if (hope.IsAtTheTop)
        {
            thoughts.Show(thoughtWhenFull, thoughtSeconds);
            return;
        }
        string verse = NextVerse();
        prayersSaid++;
        prayersWithTheseWords++;
        lastPrayerTime = Time.time;
        thoughts.Show(verse, verseSeconds);
        hope.Add(gain, reason);
        prayed.Raise();
    }

    /// <summary>The verse he found in the tunnel, if he found one. If not, the next of the level, and after the last one the last again.</summary>
    private string NextVerse()
    {
        return learnedVerse.Length > 0 ? learnedVerse : verses[Mathf.Min(prayersSaid, verses.Length - 1)];
    }

    private bool IsQuiet()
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
