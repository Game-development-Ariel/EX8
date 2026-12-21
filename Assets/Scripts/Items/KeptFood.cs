using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The food that is left in the box when a day is won waits there on the next day, also when that day starts again.
/// It is written in the player's save, so it is also there when he comes back tomorrow.
/// </summary>
public class KeptFood : MonoBehaviour
{
    [SerializeField] private Stash stash;
    [SerializeField] private GameEvent levelWon;

    [Tooltip("The scene of this day, as it is written in the save")]
    [SerializeField] private string today = "";

    [Tooltip("The scene of the next day. What is left is kept for it")]
    [SerializeField] private string nextDay = "";

    [Tooltip("Bread and water that are not in the tunnel: they become the food that was kept. Empty on the first day")]
    [SerializeField] private Pickup[] spareMeals = new Pickup[0];

    [Header("The words for what is in the box")]
    [SerializeField] private string bread = "bread";
    [SerializeField] private string water = "water";
    [SerializeField] private string and = " and ";

    private void OnEnable()
    {
        levelWon.Subscribe(Keep);
    }

    private void OnDisable()
    {
        levelWon.Unsubscribe(Keep);
    }

    private void Start()
    {
        List<KeptMeal> kept = PlayerSession.Current.Save.FoodFor(today);
        foreach (Pickup spare in spareMeals)
        {
            spare.LeaveItsPlace();
            int found = kept.FindIndex(meal => meal.isWater == (spare.Kind == ItemKind.Water));
            if (found >= 0)
            {
                spare.GetComponent<Meal>().LeaveOnly(kept[found].mouthfulsLeft);
                stash.PutIn(new[] { spare });
                kept.RemoveAt(found);
            }
        }
    }

    /// <summary>Puts what is in the box now into the words, instead of {0}: "bread and water". Empty when the box has no food.</summary>
    public string Describe(string words)
    {
        if (!stash.HasFood)
        {
            return "";
        }
        bool hasBread = Has(ItemKind.Food);
        bool hasWater = Has(ItemKind.Water);
        return string.Format(words, (hasBread ? bread : "") + (hasBread && hasWater ? and : "") + (hasWater ? water : ""));
    }

    private bool Has(ItemKind kind)
    {
        foreach (Pickup thing in stash.Things)
        {
            if (thing.Kind == kind && thing.HasFood)
            {
                return true;
            }
        }
        return false;
    }

    private void Keep()
    {
        var kept = new List<KeptMeal>();
        foreach (Pickup thing in stash.Things)
        {
            if (thing.HasFood)
            {
                kept.Add(new KeptMeal { isWater = thing.Kind == ItemKind.Water, mouthfulsLeft = thing.GetComponent<Meal>().MouthfulsLeft });
            }
        }
        PlayerSession.Current.Save.KeepFoodFor(nextDay, kept);
        _ = PlayerSession.Current.SaveProgress();
    }
}
