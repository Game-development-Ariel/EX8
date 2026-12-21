using UnityEngine;
using UnityEngine.UI;

/// <summary>His food in the box of his body, and under it what the eating key does now, or where he can find something to eat.</summary>
public class FoodStatus : MonoBehaviour
{
    [SerializeField] private Hunger hunger;
    [SerializeField] private Eating eating;
    [SerializeField] private Stash stash;
    [SerializeField] private StatusBar bar;

    [Tooltip("The line of the eating key. It is hidden when it has nothing to say")]
    [SerializeField] private Text eatingLine;

    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color hungryColor = Color.red;

    [Header("The words")]
    [SerializeField] private string title = "Food";
    [SerializeField] private string wordsWhenHungry = "Hungry: hope falls fast";
    [SerializeField] private string eatingNow = "Eating\u2026";
    [SerializeField] private string drinkingNow = "Drinking\u2026";
    [SerializeField] private string key = "R ";
    [SerializeField] private string fromBox = " from the box";

    [Tooltip("Added when there is more than one of it in the box. {0} is how many")]
    [SerializeField] private string howMany = " ({0} there)";
    [SerializeField] private string foodIsInBox = "There is food in the box in the cell";
    [SerializeField] private string noFood = "No food. I need to find some";

    private void Update()
    {
        bar.Show(StatusWords.Line(title, hunger.IsHungry ? wordsWhenHungry : ""), hunger.Part, hunger.IsHungry ? hungryColor : normalColor);
        string words = WhatToEat();
        if (eatingLine.text != words)
        {
            eatingLine.text = words;
        }
        eatingLine.gameObject.SetActive(words.Length > 0);
    }

    private string WhatToEat()
    {
        Meal current = eating.Current;
        if (current != null)
        {
            return KindOf(current) == ItemKind.Water ? drinkingNow : eatingNow;
        }
        Meal next = eating.Next;
        if (next != null)
        {
            return key + next.Prompt + (eating.EatsFromStash ? FromBox(KindOf(next)) : "");
        }
        if (stash.HasFood)
        {
            return foodIsInBox;
        }
        return hunger.IsHungry ? noFood : "";
    }

    private string FromBox(ItemKind kind)
    {
        int count = stash.Count(kind);
        return count > 1 ? fromBox + string.Format(howMany, count) : fromBox;
    }

    private static ItemKind KindOf(Meal meal)
    {
        return meal.GetComponent<Pickup>().Kind;
    }
}
