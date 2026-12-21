using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Shows the frozen days on the HUD: the black screen with the day's title, the hero's thoughts,
/// the reason for a change of hope next to the hope bar, and what the action key does today.
/// It only listens to the FrozenDays script. The days themselves know nothing about the HUD.
/// </summary>
public class FrozenDaysView : MonoBehaviour
{
    [SerializeField] private FrozenDays days;

    [Header("The black screen between days")]
    [SerializeField] private Image black;
    [SerializeField] private Text title;
    [SerializeField] private Text subtitle;

    [Tooltip("Seconds the black takes to close, and to open again")]
    [SerializeField] private float fadeSeconds = 0.8f;

    [Tooltip("Seconds the title stays on the black screen. Together with the two fades it should be a little less than the days' title time")]
    [SerializeField] private float titleSeconds = 1.4f;

    [Header("During a day")]
    [SerializeField] private ThoughtLine thoughts;

    [Tooltip("Seconds a thought of the hero stays on the screen")]
    [SerializeField] private float thoughtSeconds = 6f;

    [Tooltip("The small line next to the hope bar that says why the hope changed")]
    [SerializeField] private ThoughtLine reason;

    [Tooltip("Seconds the reason stays next to the hope bar")]
    [SerializeField] private float reasonSeconds = 4f;

    [Tooltip("The box with the action key. The tutorial's key box is reused")]
    [SerializeField] private GameObject keysBox;
    [SerializeField] private Text keysText;

    [Tooltip("What is written before the action, with the key")]
    [SerializeField] private string keyLabel = "E   ";

    private void OnEnable()
    {
        days.DayStarted += ShowTitle;
        days.Thought += ShowThought;
        days.HopeChangedBecause += ShowReason;
        days.ActionOffered += ShowAction;
    }

    private void OnDisable()
    {
        days.DayStarted -= ShowTitle;
        days.Thought -= ShowThought;
        days.HopeChangedBecause -= ShowReason;
        days.ActionOffered -= ShowAction;
    }

    private void ShowTitle(FrozenDay day)
    {
        title.text = day.title;
        subtitle.text = day.subtitle;
        StopAllCoroutines();
        StartCoroutine(ShowTitleSlowly());
    }

    private IEnumerator ShowTitleSlowly()
    {
        yield return Fade(1f);
        yield return new WaitForSeconds(titleSeconds);
        yield return Fade(0f);
    }

    /// <summary>Fades the black and the title together to an alpha.</summary>
    private IEnumerator Fade(float alpha)
    {
        float start = black.color.a;
        for (float passed = 0f; passed < fadeSeconds; passed += Time.deltaTime)
        {
            SetAlpha(Mathf.Lerp(start, alpha, passed / fadeSeconds));
            yield return null;
        }
        SetAlpha(alpha);
    }

    private void SetAlpha(float alpha)
    {
        foreach (Graphic graphic in new Graphic[] { black, title, subtitle })
        {
            Color color = graphic.color;
            color.a = alpha;
            graphic.color = color;
        }
    }

    private void ShowThought(string thought)
    {
        if (thought != "")
        {
            thoughts.Show(thought, thoughtSeconds);
        }
    }

    private void ShowReason(string text)
    {
        reason.Show(text, reasonSeconds);
    }

    private void ShowAction(string action)
    {
        keysBox.SetActive(action != "");
        keysText.text = keyLabel + action;
    }
}
