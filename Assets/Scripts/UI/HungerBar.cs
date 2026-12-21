using UnityEngine;
using UnityEngine.UI;

/// <summary>Shows the food the hero has in him, under the hope bar. When he is hungry the bar turns red and the words say what it costs.</summary>
public class HungerBar : MonoBehaviour
{
    [SerializeField] private Hunger hunger;

    [Tooltip("An Image of type Filled. Its fill amount is the food that is left")]
    [SerializeField] private Image fill;

    [Tooltip("The words next to the bar")]
    [SerializeField] private Text label;

    [Tooltip("The color of the bar while the hero is not hungry")]
    [SerializeField] private Color normalColor = new Color(0.62f, 0.72f, 0.45f);

    [Tooltip("The color of the bar when the hero is hungry")]
    [SerializeField] private Color hungryColor = new Color(0.8f, 0.25f, 0.18f);

    [SerializeField] private string wordsWhenFed = "food and water";
    [SerializeField] private string wordsWhenHungry = "hungry: my hope falls twice as fast";

    private void Update()
    {
        fill.fillAmount = hunger.Part;
        fill.color = hunger.IsHungry ? hungryColor : normalColor;
        // The text is set only when it changed, so it is not drawn again every frame.
        string words = hunger.IsHungry ? wordsWhenHungry : wordsWhenFed;
        if (label.text != words)
        {
            label.text = words;
        }
    }
}
