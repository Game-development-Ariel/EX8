using System.Collections;
using UnityEngine;

/// <summary>
/// The breaking point of day 140, a fixed moment of the story. When the hero takes the bulb in the guards' room he hears
/// the guards say that at home they forgot him. The hope falls to 15: the view closes and he can
/// hardly walk. When he reaches his mattress the journal opens on a page of those who were here before him, and the hope
/// is set to 40. The hope is set and not added, so every player goes through the same moment.
/// </summary>
public class BreakingPoint : MonoBehaviour
{
    [Tooltip("The thing whose taking starts the moment: the bulb of the broken lamp")]
    [SerializeField] private Interactable startsWhenUsed;

    [SerializeField] private Hope hope;
    [SerializeField] private Mattress mattress;
    [SerializeField] private ThoughtLine thoughts;

    [Header("The breaking")]
    [Tooltip("What the guards say, line after line")]
    [TextArea]
    [SerializeField]
    private string[] guardsLines =
    {
        "A voice behind the wall:\n\"At his home they don't talk about him any more.\"",
        "\"Nobody is coming for you.\"",
    };

    [Tooltip("Seconds from taking the bulb until they speak")]
    [SerializeField] private float secondsBeforeTheySpeak = 2f;

    [Tooltip("Seconds each of the guards' words, and the hero's thought after them, stays on the screen")]
    [SerializeField] private float secondsForEachLine = 5f;

    [Tooltip("The hope after the guards' words. 15 in the design: despair")]
    [SerializeField] private int hopeWhenBroken = 15;

    [Tooltip("The short reason shown next to the hope bar when the hope changes")]
    [SerializeField] private string reasonWhenBroken = "they say I am forgotten";

    [TextArea]
    [SerializeField] private string thoughtWhenBroken = "Just get to the mattress.";

    [Tooltip("While they talk and laugh nobody goes to check the cell for this long, in seconds, so a broken man can reach it")]
    [SerializeField] private float guardsAreBusyFor = 45f;
    [SerializeField] private CellRounds rounds;

    [Header("The page")]
    [TextArea]
    [SerializeField]
    private string page =
        "Two pages of the journal, stuck together:\n\"They told me that too. It is their tool, not the truth.\nAt home they do not forget.\"";

    [Tooltip("Seconds the page of the journal stays on the screen. It is longer than a thought, so it needs more time to read")]
    [SerializeField] private float pageSeconds = 12f;

    [Tooltip("The hope after reading the page. 40 in the design")]
    [SerializeField] private int hopeAfterPage = 40;

    [Tooltip("The short reason shown next to the hope bar when the hope changes")]
    [SerializeField] private string reasonAfterPage = "a page from those before me";

    // True from the guards' words until the page is read.
    private bool isBroken;
    // The moment happens once in a day, also if the bulb is lost in a catch and taken again.
    private bool hasHappened;

    /// <summary>True from the moment he took the bulb until the page is read.</summary>
    public bool IsGoingOn { get; private set; }

    private void OnEnable()
    {
        startsWhenUsed.Used += Break;
    }

    private void OnDisable()
    {
        startsWhenUsed.Used -= Break;
    }

    private void Break()
    {
        if (hasHappened)
        {
            return;
        }
        hasHappened = true;
        IsGoingOn = true;
        rounds.NotBefore(guardsAreBusyFor);
        StartCoroutine(HearTheGuards());
    }

    private IEnumerator HearTheGuards()
    {
        yield return new WaitForSeconds(secondsBeforeTheySpeak);
        foreach (string line in guardsLines)
        {
            thoughts.Show(line, secondsForEachLine);
            yield return new WaitForSeconds(secondsForEachLine);
        }
        hope.SetTo(Mathf.Min(hope.Current, hopeWhenBroken), reasonWhenBroken);
        thoughts.Show(thoughtWhenBroken, secondsForEachLine);
        isBroken = true;
    }

    private void Update()
    {
        if (isBroken && mattress.HeroIsOnIt)
        {
            isBroken = false;
            IsGoingOn = false;
            thoughts.Show(page, pageSeconds);
            hope.SetTo(Mathf.Max(hope.Current, hopeAfterPage), reasonAfterPage);
        }
    }
}
