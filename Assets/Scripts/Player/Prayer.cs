using UnityEngine;

/// <summary>
/// The hero prays in a quiet place, and his hope goes up. The design limits it with rules, so hope stays precious:
/// he prays only where it is quiet (no guard close by), he has to wait between prayers, and a verse grows weaker
/// when it is repeated: the first prayer of a level gives everything, the second half, and the third nothing.
/// A prayer that a guard cut in the middle gives half of its worth.
/// A prayer that touches him brings a verse, which is seen inside the world (VerseSight).
/// </summary>
public class Prayer : MonoBehaviour
{
    // The part of its worth that is left of a prayer that was cut.
    private const int CutPrayerDivider = 2;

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
    [SerializeField] private string thoughtWhenWornOut = "The words no longer touch. I need something new.";
    [SerializeField] private string thoughtWhenCut = "A guard is coming, and the prayer was cut.";

    [Tooltip("The short reason of the change of the hope")]
    [SerializeField] private string reason = "a prayer";

    [Tooltip("Seconds a thought about praying stays on the screen")]
    [SerializeField] private float thoughtSeconds = 7f;

    // All the prayers of the level, for the wait between them.
    private int prayersSaid;
    // The prayers since he last learned a new verse, for how much a prayer still gives.
    private int prayersWithTheseWords;
    private float lastPrayerTime;

    /// <summary>True while it is too early for another prayer.</summary>
    public bool HasToWait => PrayerRules.SecondsToWait(Time.time, lastPrayerTime, secondsBetweenPrayers, prayersSaid) > 0f;

    /// <summary>True when the hope is as high as it can be here, and a prayer has nothing to add.</summary>
    public bool IsNotNeeded => hope.IsAtTheTop;

    /// <summary>
    /// He found new words. The design: "the words no longer touch. Something new is needed". The next prayer
    /// gives everything again, like the first one. The wait between prayers stays.
    /// </summary>
    public void FindNewWords()
    {
        prayersWithTheseWords = 0;
    }

    /// <summary>He finished holding the key in a quiet place. When he may pray is decided by QuietPlace.</summary>
    public void Pray()
    {
        int gain = Say();
        if (gain == 0)
        {
            thoughts.Show(thoughtWhenWornOut, thoughtSeconds);
            return;
        }
        verses.ShowNext();
        hope.Add(gain, reason);
        prayed.Raise();
    }

    /// <summary>A guard came close in the middle of the prayer. It counts like any other, and gives half.</summary>
    public void CutShort()
    {
        hope.Add(Say() / CutPrayerDivider, reason);
        thoughts.Show(thoughtWhenCut, thoughtSeconds);
    }

    /// <summary>Counts one more prayer, and returns what it is worth.</summary>
    private int Say()
    {
        int gain = PrayerRules.Gain(prayersWithTheseWords, fullGain);
        prayersSaid++;
        prayersWithTheseWords++;
        lastPrayerTime = Time.time;
        return gain;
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
