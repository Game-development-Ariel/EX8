using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>One line in the journal: a small box that gets a mark when the task is done, the task, and under it why he does it.</summary>
public class JournalEntry : MonoBehaviour
{
    [SerializeField] private Text title;
    [SerializeField] private Text why;
    [SerializeField] private CanvasGroup ink;

    [Header("The box")]
    [SerializeField] private Image box;
    [SerializeField] private Sprite boxOfTask;

    [Tooltip("The box of a task that is not a must")]
    [SerializeField] private Sprite boxOfOptionalTask;

    [Tooltip("The mark that comes instead of the box when the task is done")]
    [SerializeField] private GameObject doneMark;

    [Tooltip("The lines over the words of a task that is done, one for every line of its words")]
    [SerializeField] private RectTransform[] strikes = new RectTransform[0];

    [Header("The ink")]
    [SerializeField] private Color normalColor = Color.black;
    [SerializeField] private Color doneColor = Color.gray;

    [Tooltip("How much of the ink is seen in a task that can't be done yet, from 0 to 1")]
    [Range(0f, 1f)]
    [SerializeField] private float laterInk = 0.62f;

    // The strike goes this part of the letters' height under the middle of the line, through the small letters.
    private const float StrikeUnderMiddle = 0.08f;

    private bool isDone;

    /// <summary>Writes a task: with the reason while it can be done, crossed out when it is done, and pale when it is for later.</summary>
    public void Show(string words, string reason, bool done, bool isOpen, bool isOptional)
    {
        gameObject.SetActive(true);
        isDone = done;
        title.text = words;
        title.color = done ? doneColor : normalColor;
        title.fontStyle = done ? FontStyle.Normal : FontStyle.Bold;
        why.text = reason;
        why.gameObject.SetActive(reason != "");
        box.sprite = isOptional ? boxOfOptionalTask : boxOfTask;
        box.gameObject.SetActive(!done);
        doneMark.SetActive(done);
        ink.alpha = done || isOpen ? 1f : laterInk;
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    /// <summary>Makes the line as high as its words, puts the reason under the title, and returns the height.</summary>
    public float Fit()
    {
        float titleHeight = title.preferredHeight;
        title.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, titleHeight);
        float whyHeight = why.gameObject.activeSelf ? why.preferredHeight : 0f;
        why.rectTransform.anchoredPosition = new Vector2(why.rectTransform.anchoredPosition.x, -titleHeight);
        why.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, whyHeight);
        CrossOut(titleHeight);
        return titleHeight + whyHeight;
    }

    private void CrossOut(float height)
    {
        // The generator knows where every line of the words ends. It measures in pixels of the real screen.
        TextGenerator generator = title.cachedTextGenerator;
        generator.Populate(title.text, title.GetGenerationSettings(title.rectTransform.rect.size));
        IList<UILineInfo> lines = generator.lines;
        IList<UICharInfo> letters = generator.characters;
        for (int i = 0; i < strikes.Length; i++)
        {
            bool isUsed = isDone && i < lines.Count;
            strikes[i].gameObject.SetActive(isUsed);
            if (!isUsed)
            {
                continue;
            }
            int last = i + 1 < lines.Count ? lines[i + 1].startCharIdx - 1 : generator.characterCount - 1;
            UICharInfo first = letters[lines[i].startCharIdx];
            float width = (letters[last].cursorPos.x + letters[last].charWidth - first.cursorPos.x) / title.pixelsPerUnit;
            float lineHeight = height / lines.Count;
            float middle = -(i * lineHeight + lineHeight / (1f + 1f)) - title.fontSize * StrikeUnderMiddle;
            strikes[i].anchoredPosition = new Vector2(title.rectTransform.anchoredPosition.x, middle);
            strikes[i].SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
        }
    }
}
