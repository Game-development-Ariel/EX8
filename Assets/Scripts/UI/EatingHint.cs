using UnityEngine;
using UnityEngine.UI;

/// <summary>The words under the hunger bar that say what the eating key does now. They are shown only when he has something to eat or drink.</summary>
public class EatingHint : MonoBehaviour
{
    [SerializeField] private Eating eating;
    [SerializeField] private Text label;

    [Tooltip("Written before the words of the food")]
    [SerializeField] private string key = "R   ";

    private Meal shown;

    private void Start()
    {
        label.text = "";
    }

    private void Update()
    {
        Meal next = eating.Next;
        // The text is set only when it changed, so it is not drawn again every frame.
        if (next != shown)
        {
            shown = next;
            label.text = next == null ? "" : key + next.Prompt;
        }
    }
}
