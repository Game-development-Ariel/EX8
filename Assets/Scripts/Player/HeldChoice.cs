using System.Collections.Generic;

/// <summary>
/// Decides what the hero holds now. The order: what he eats, the handle or the spade he works with, the food he carries,
/// the last thing he took, and his lamp. Without any of them his hands are empty.
/// </summary>
public static class HeldChoice
{
    /// <summary>work is what his hands do on the thing in front of him, or null when he doesn't work. isLow: he crawls.</summary>
    public static HeldThing Of(Meal meal, HandWork? work, IReadOnlyList<Pickup> carried, bool hasLampInHand, bool isLow)
    {
        if (meal != null)
        {
            return ShapeOf(meal.GetComponent<Pickup>().Kind);
        }
        if (work == HandWork.Lever)
        {
            return HeldThing.Lever;
        }
        if (work == HandWork.Spade)
        {
            return HeldThing.Spade;
        }
        Pickup shown = Last(carried, true) ?? Last(carried, false);
        if (shown != null)
        {
            return ShapeOf(shown.Kind);
        }
        if (hasLampInHand)
        {
            return HeldThing.Bulb;
        }
        return isLow ? HeldThing.Flat : HeldThing.Empty;
    }

    /// <summary>The last food he took and didn't finish, or the last of the other things. Null when there is none.</summary>
    public static Pickup Last(IReadOnlyList<Pickup> carried, bool isFood)
    {
        for (int i = carried.Count - 1; i >= 0; i--)
        {
            bool isThisFood = carried[i].Kind == ItemKind.Food || carried[i].Kind == ItemKind.Water;
            if (isThisFood == isFood && !carried[i].IsEaten)
            {
                return carried[i];
            }
        }
        return null;
    }

    private static HeldThing ShapeOf(ItemKind kind)
    {
        return kind switch
        {
            ItemKind.Food => HeldThing.Bread,
            ItemKind.Water => HeldThing.Water,
            ItemKind.Cable => HeldThing.Cable,
            ItemKind.Bulb => HeldThing.Bulb,
            _ => HeldThing.Spade,
        };
    }
}
