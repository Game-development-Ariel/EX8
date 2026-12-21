using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Builds what carries the food in the box from one day to the next (KeptFood). The first day only writes. On a day that comes after
/// another one there are also spare breads and waters, which become the food that was kept. They need the same meal as the food of the day,
/// so this runs before MealBuilder, and adds them to the list of the day's things.
/// </summary>
public static class KeptFoodBuilder
{
    // The most of one kind that can be left: one from every day before the last night.
    private const int SparesOfOneKind = 2;

    /// <summary>Builds it for a level with a box and hunger. In the others nothing is kept, and null comes back.</summary>
    public static KeptFood Build(LevelSettings level, GameObject game, Transform things, Carrier carrier, Stash stash, List<Pickup> pickups)
    {
        if (level.foodAtStart <= 0f || !stash.TryGetComponent(out FoodBox _))
        {
            return null;
        }
        KeptFood kept = game.AddComponent<KeptFood>();
        SetupTools.SetField(kept, "stash", stash);
        SetupTools.SetField(kept, "levelWon", GameAssets.LevelWon);
        SetupTools.SetText(kept, "today", level.sceneName);
        SetupTools.SetText(kept, "nextDay", level.nextScene);
        if (System.Array.Exists(GameAssets.Levels, other => other.nextScene == level.sceneName))
        {
            var spares = new List<Pickup>();
            for (int i = 0; i < SparesOfOneKind; i++)
            {
                spares.Add(LevelGameBuilder.HiddenPickup(things, "Kept Bread", ItemKind.Food, carrier));
                spares.Add(LevelGameBuilder.HiddenPickup(things, "Kept Water", ItemKind.Water, carrier));
            }
            SetupTools.SetArray(kept, "spareMeals", spares.ToArray());
            pickups.AddRange(spares);
        }
        return kept;
    }
}
