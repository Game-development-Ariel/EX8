using UnityEngine;
using UnityEngine.UI;

/// <summary>The dark screen after a day was won: what he found, what is kept in the box for the next day, and the way to go on.</summary>
public class EndOfDay : MonoBehaviour
{
    [SerializeField] private GameEvent levelWon;

    [Tooltip("The whole screen. It is hidden until the day ends")]
    [SerializeField] private GameObject screen;

    [SerializeField] private Text words;

    [TextArea]
    [SerializeField] private string endThought = "";

    [Tooltip("Knows what is left in the box. Empty in a level without one")]
    [SerializeField] private KeptFood keptFood;

    [Tooltip("Added when something is left in the box. {0} is what")]
    [SerializeField] private string wordsAboutFood = "\nKept in the box for the next day: {0}.";

    private void Awake()
    {
        screen.SetActive(false);
    }

    private void OnEnable()
    {
        levelWon.Subscribe(Show);
    }

    private void OnDisable()
    {
        levelWon.Unsubscribe(Show);
    }

    private void Show()
    {
        words.text = endThought + (keptFood != null ? keptFood.Describe(wordsAboutFood) : "");
        screen.SetActive(true);
    }
}
