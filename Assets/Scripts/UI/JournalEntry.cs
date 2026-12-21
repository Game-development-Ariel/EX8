using UnityEngine;
using UnityEngine.UI;

/// <summary>One line in the journal: a small box that gets a mark when the task is done, the task, and under it how to do it.</summary>
public class JournalEntry : MonoBehaviour
{
    [SerializeField] private Text title;
    [SerializeField] private Text hint;

    [Tooltip("The mark in the box of a task that is done")]
    [SerializeField] private GameObject doneMark;

    [Tooltip("The line over the words of a task that is done")]
    [SerializeField] private RectTransform strike;

    [Header("The ink")]
    [SerializeField] private Color nowColor = new Color(0.1f, 0.06f, 0.02f);
    [SerializeField] private Color laterColor = new Color(0.3f, 0.2f, 0.11f);
    [SerializeField] private Color doneColor = new Color(0.42f, 0.31f, 0.2f);

    public void Show(string words, string explanation, bool isDone, bool isNow)
    {
        gameObject.SetActive(true);
        title.text = words;
        title.color = isDone ? doneColor : isNow ? nowColor : laterColor;
        hint.text = explanation;
        doneMark.SetActive(isDone);
        strike.gameObject.SetActive(isDone);
        // The line is as long as the words, and never longer than the page.
        strike.sizeDelta = new Vector2(Mathf.Min(title.preferredWidth, title.rectTransform.rect.width), strike.sizeDelta.y);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
