using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The line of text at the bottom of the screen: the hero's thoughts. It shows a text for a few seconds and fades out.
/// A new thought replaces the one that is showing.
/// A thought with Hebrew letters (a verse) is shown in the Hebrew font, and turned for the screen by HebrewLine.
/// </summary>
public class ThoughtLine : MonoBehaviour
{
    [SerializeField] private Text text;

    [Tooltip("Seconds the text takes to fade out at the end")]
    [SerializeField] private float fadeSeconds = 0.8f;

    [Tooltip("The font of a thought with Hebrew letters (a verse). Empty: every thought keeps the font of the Text")]
    [SerializeField] private Font hebrewFont;

    [Tooltip("The box around the text. It fades in and out with it. Empty when there is only text")]
    [SerializeField] private CanvasGroup box;

    private float secondsLeft;

    // The font the builder gave the Text. English thoughts go back to it after a verse.
    private Font normalFont;

    private void Awake()
    {
        SetAlpha(0f);
    }

    /// <summary>The text is not needed any more, and fades out.</summary>
    public void Clear()
    {
        secondsLeft = Mathf.Min(secondsLeft, fadeSeconds);
    }

    public void Show(string thought, float seconds)
    {
        if (normalFont == null)
        {
            normalFont = text.font;
        }
        bool isHebrew = hebrewFont != null && HebrewLine.HasHebrew(thought);
        text.font = isHebrew ? hebrewFont : normalFont;
        // The old Text draws letters from left to right, so a Hebrew line is given to it backwards.
        text.text = HebrewLine.ForScreen(thought);
        secondsLeft = seconds;
    }

    private void Update()
    {
        if (box != null)
        {
            // A box also comes in softly.
            secondsLeft -= Time.deltaTime;
            box.alpha = Mathf.MoveTowards(box.alpha, secondsLeft > 0f ? 1f : 0f, Time.unscaledDeltaTime / fadeSeconds);
            return;
        }
        if (secondsLeft <= 0f)
        {
            return;
        }
        secondsLeft -= Time.deltaTime;
        // In the last fadeSeconds the alpha goes down from 1 to 0. Before that it is clamped to 1.
        SetAlpha(Mathf.Clamp01(secondsLeft / fadeSeconds));
    }

    private void SetAlpha(float alpha)
    {
        if (box != null)
        {
            box.alpha = alpha;
            return;
        }
        Color color = text.color;
        color.a = alpha;
        text.color = color;
    }
}
