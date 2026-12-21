using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Builds the eating and the drinking of a level with hunger: the key that eats, and the meal on every bread and water he can take.
/// The hand that brings them to his mouth is built by HandsBuilder.
/// </summary>
public static class MealBuilder
{
    // Three mouthfuls of bread and three of water fill 60 of 100: enough not to be hungry for the rest of the day.
    private const int MouthfulsOfOneThing = 3;
    private const float FoodInMouthful = 10f;

    /// <summary>Lets the hero eat and drink what he carries and what he hid. Nothing is built in a level without hunger.</summary>
    public static void Build(LevelGame built, GameObject hero, Stash stash, List<Pickup> pickups)
    {
        if (built.Hunger == null)
        {
            return;
        }
        MealInHand meals = hero.AddComponent<MealInHand>();
        SetupTools.SetField(meals, "hunger", built.Hunger);
        SetupTools.SetField(meals, "playerCaught", GameAssets.PlayerCaught);
        built.Eating = hero.AddComponent<Eating>();
        SetupTools.SetField(built.Eating, "carrier", built.Carrier);
        SetupTools.SetField(built.Eating, "stash", stash);
        SetupTools.SetField(built.Eating, "stashPlace", stash.GetComponent<HeroPlace>());
        SetupTools.SetField(built.Eating, "hand", meals);

        foreach (Pickup pickup in pickups)
        {
            if (pickup.Kind == ItemKind.Food)
            {
                AddMeal(pickup, "eat the bread", GameAssets.BiteTaken);
            }
            else if (pickup.Kind == ItemKind.Water)
            {
                AddMeal(pickup, "drink the water", GameAssets.GulpTaken);
            }
        }
    }

    private static void AddMeal(Pickup pickup, string prompt, GameEvent mouthfulTaken)
    {
        Meal meal = pickup.gameObject.AddComponent<Meal>();
        SetupTools.SetText(meal, "prompt", prompt);
        SetupTools.SetNumber(meal, "mouthfuls", MouthfulsOfOneThing);
        SetupTools.SetNumber(meal, "foodInMouthful", FoodInMouthful);
        SetupTools.SetField(meal, "mouthfulTaken", mouthfulTaken);
    }
}
