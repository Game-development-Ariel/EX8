using UnityEngine;

/// <summary>His hope in the box of his body: how much, what it does to him, and for a few seconds how much it just changed.</summary>
public class HopeStatus : MonoBehaviour
{
    private const string Minus = "\u2212";

    [SerializeField] private Hope hope;

    [Tooltip("The verses in the stone: next to one of them the hope doesn't fall")]
    [SerializeField] private VerseWall verses;
    [SerializeField] private StatusBar bar;
    [SerializeField] private Color barColor = Color.yellow;

    [Header("The words")]
    [SerializeField] private string title = "Hope";
    [SerializeField] private string faith = "Faith";
    [SerializeField] private string holdingOn = "Holding on";
    [SerializeField] private string broken = "Broken: walks and digs slowly";
    [SerializeField] private string despair = "Despair: almost crawling";
    [SerializeField] private string heldByVerse = " \u00b7 the verse holds me";

    [Header("A change")]
    [Tooltip("Seconds a change stays on the screen")]
    [SerializeField] private float newsSeconds = 4f;
    [SerializeField] private Color colorWhenUp = Color.green;
    [SerializeField] private Color colorWhenDown = Color.red;

    private int change;
    private float newsLeft;

    private void OnEnable()
    {
        hope.ChangedBecause += OnChanged;
    }

    private void OnDisable()
    {
        hope.ChangedBecause -= OnChanged;
    }

    private void OnChanged(int amount, string reason)
    {
        change = amount;
        newsLeft = newsSeconds;
    }

    private void Update()
    {
        newsLeft -= Time.deltaTime;
        string words = State() + (verses.HoldsHim ? heldByVerse : "");
        bar.Show(StatusWords.Line(title, News() + words), hope.Part, barColor);
    }

    private string News()
    {
        if (newsLeft <= 0f)
        {
            return "";
        }
        return change > 0
            ? StatusWords.News(Hope.WithSign(change), colorWhenUp)
            : StatusWords.News(Minus + Mathf.Abs(change), colorWhenDown);
    }

    private string State()
    {
        switch (HopeStates.Of(hope.Current))
        {
            case HopeState.Faith:
                return faith;
            case HopeState.HoldingOn:
                return holdingOn;
            case HopeState.Broken:
                return broken;
            default:
                return despair;
        }
    }
}
