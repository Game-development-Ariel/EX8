using UnityEngine;
using UnityEngine.UI;

/// <summary>A dark box that is always as large as the words in it. A long text gets more lines, and the box never gets wider than its limit.</summary>
public class WordsBox : MonoBehaviour
{
    [SerializeField] private Text words;
    [SerializeField] private RectTransform box;

    [Tooltip("The space around the words, in pixels of the reference screen: left and right together, and top and bottom together")]
    [SerializeField] private Vector2 space;

    [Tooltip("The most width of the words, in pixels of the reference screen")]
    [SerializeField] private float widest = 1680f;

    private string shown;

    private void LateUpdate()
    {
        if (words.text == shown)
        {
            return;
        }
        shown = words.text;
        float width = Mathf.Min(widest, Mathf.Ceil(words.preferredWidth));
        // The height of the text depends on its width, so the width is set first.
        box.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width + space.x);
        box.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, words.preferredHeight + space.y);
    }
}
