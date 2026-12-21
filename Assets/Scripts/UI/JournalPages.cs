using UnityEngine;

/// <summary>
/// Puts the lines of the journal on its two pages, one under the other. A line is as high as its words.
/// When a line has no more room on a page, it goes to the next one.
/// </summary>
public class JournalPages : MonoBehaviour
{
    [Tooltip("The left side of every page, in pixels from the middle of the book")]
    [SerializeField] private float[] pages = new float[0];

    [Tooltip("The top of the first line and the end of the page, in pixels from the middle of the book")]
    [SerializeField] private float top;
    [SerializeField] private float bottom;

    [Tooltip("The space between one line and the next, in pixels")]
    [SerializeField] private float space;

    /// <summary>Puts the lines that are shown in their places.</summary>
    public void Lay(JournalEntry[] entries)
    {
        int page = 0;
        float y = top;
        foreach (JournalEntry entry in entries)
        {
            if (!entry.gameObject.activeSelf)
            {
                continue;
            }
            float height = entry.Fit();
            bool isFirstOnPage = Mathf.Approximately(y, top);
            if (y - height < bottom && !isFirstOnPage && page < pages.Length - 1)
            {
                page++;
                y = top;
            }
            ((RectTransform)entry.transform).anchoredPosition = new Vector2(pages[page], y);
            y -= height + space;
        }
    }
}
