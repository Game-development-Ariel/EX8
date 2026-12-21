using UnityEngine;

/// <summary>
/// The first words of the day, when he can move: what the day asks of him, and what is left in the box from the day before.
/// After a lost day they are the reason it was lost.
/// </summary>
public class OpeningThought : MonoBehaviour
{
    [SerializeField] private GameEvent heroAwake;
    [SerializeField] private ThoughtLine thoughts;

    [TextArea]
    [SerializeField] private string opening = "";

    [Tooltip("Knows what is left in the box. Empty in a level without one")]
    [SerializeField] private KeptFood keptFood;

    [Tooltip("Added when something is left in the box. {0} is what: bread, water, or both")]
    [SerializeField] private string wordsAboutFood = " There is still {0} in the box.";

    [Tooltip("Seconds the words stay on the screen")]
    [SerializeField] private float seconds = 9f;

    private void OnEnable()
    {
        heroAwake.Subscribe(Think);
    }

    private void OnDisable()
    {
        heroAwake.Unsubscribe(Think);
    }

    private void Think()
    {
        string why = DayNote.Take();
        thoughts.Show(why.Length > 0 ? why : opening + (keptFood != null ? keptFood.Describe(wordsAboutFood) : ""), seconds);
    }
}
