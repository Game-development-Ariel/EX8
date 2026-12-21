using UnityEngine;
using UnityEngine.UI;

/// <summary>One line in the box of his body: a word, what it means now, and a bar under it that slides to its length.</summary>
public class StatusBar : MonoBehaviour
{
    [SerializeField] private Text line;

    [Tooltip("An Image of type Filled")]
    [SerializeField] private Image fill;

    [Tooltip("Seconds until the bar gets to its new length")]
    [SerializeField] private float slideSeconds = 0.4f;

    private float from;
    private float to;
    private float slid = 1f;

    /// <summary>Shows the words above the bar, and how long the bar is, from 0 to 1.</summary>
    public void Show(string words, float part, Color color)
    {
        // The text is set only when it changed, so it is not drawn again every frame.
        if (line.text != words)
        {
            line.text = words;
        }
        fill.color = color;
        if (!Mathf.Approximately(part, to))
        {
            from = fill.fillAmount;
            to = part;
            slid = 0f;
        }
        slid = Mathf.MoveTowards(slid, 1f, Time.deltaTime / slideSeconds);
        fill.fillAmount = Mathf.Lerp(from, to, slid);
    }
}
