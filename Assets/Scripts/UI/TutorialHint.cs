using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Shows the current tutorial step on the HUD: the keys to use stay on the screen, with a small arrow that moves,
/// and the hero's thought appears for a few seconds.
/// </summary>
public class TutorialHint : MonoBehaviour
{
    [SerializeField] private TutorialDirector director;
    [SerializeField] private ThoughtLine thoughts;

    [Tooltip("The box with the keys. It is hidden when there is nothing to show")]
    [SerializeField] private GameObject keysBox;

    [SerializeField] private Text keysText;

    [Tooltip("The small arrow next to the keys. It moves sideways to catch the eye")]
    [SerializeField] private RectTransform movingArrow;

    [Tooltip("Seconds a thought stays on the screen")]
    [SerializeField] private float thoughtSeconds = 6f;

    [Tooltip("How far the small arrow moves, in pixels of the reference screen")]
    [SerializeField] private float arrowDistance = 10f;

    [Tooltip("How many times in a second the small arrow moves there and back")]
    [SerializeField] private float arrowMovesPerSecond = 1.5f;

    private Vector2 arrowHome;

    private void Awake()
    {
        arrowHome = movingArrow.anchoredPosition;
        keysBox.SetActive(false);
    }

    private void OnEnable()
    {
        director.StepStarted += Show;
        director.StepReturned += ShowKeys;
    }

    private void OnDisable()
    {
        director.StepStarted -= Show;
        director.StepReturned -= ShowKeys;
    }

    private void Show(TutorialStep step)
    {
        ShowKeys(step);
        if (step != null && step.Thought != "")
        {
            thoughts.Show(step.Thought, thoughtSeconds);
        }
    }

    /// <summary>Only the keys box. Used alone when the director goes back to a step, so the thought of what just happened stays.</summary>
    private void ShowKeys(TutorialStep step)
    {
        bool hasKeys = step != null && step.Keys != "";
        keysBox.SetActive(hasKeys);
        if (hasKeys)
        {
            keysText.text = step.Keys;
        }
    }

    private void Update()
    {
        float offset = Waves.Sine(Time.time * arrowMovesPerSecond) * arrowDistance;
        movingArrow.anchoredPosition = arrowHome + Vector2.right * offset;
    }
}
