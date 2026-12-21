using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Builds the eating and the drinking of a level with hunger: the bread and the bottle in the hero's hand, the key
/// that eats, and the meal on every bread and water he can take. The movement itself is in MealInHand.
/// </summary>
public static class MealBuilder
{
    // Three mouthfuls of bread and three of water fill 60 of 100: enough not to be hungry for the rest of the day.
    private const int MouthfulsOfOneThing = 3;
    private const float FoodInMouthful = 10f;

    // The bread is held in front of the mouth. The bottle is held from its bottom, with its cap at the mouth.
    private static readonly Vector3 BreadAtMouth = new Vector3(0.05f, -0.17f, 0.34f);
    private static readonly Vector3 BreadTurn = new Vector3(-15f, 0f, 0f);
    private static readonly Vector3 BottleAtMouth = new Vector3(0.07f, -0.08f, 0.52f);
    private static readonly Vector3 BottleTurn = new Vector3(-105f, 0f, 0f);

    // The weak light around the head is very close to the hand, so these colors are much darker than the things on the floor.
    private static readonly Color BreadInHandColor = new Color(0.13f, 0.065f, 0.025f);
    private static readonly Color WaterInHandColor = new Color(0.06f, 0.12f, 0.2f);
    private static readonly Color CapInHandColor = new Color(0.2f, 0.18f, 0.14f);

    // The fist, as seen from the thing it holds.
    private static readonly Vector3 FistOnBread = new Vector3(0.07f, -0.05f, 0.01f);
    private static readonly Vector3 FistOnBottle = new Vector3(0.03f, 0.08f, 0f);

    /// <summary>Lets the hero eat and drink what he carries and what he hid. Nothing is built in a level without hunger.</summary>
    public static void Build(LevelGame built, GameObject hero, Transform head, Stash stash, List<Pickup> pickups)
    {
        if (built.Hunger == null)
        {
            return;
        }
        MealInHand hand = hero.AddComponent<MealInHand>();
        SetupTools.SetField(hand, "hunger", built.Hunger);
        SetupTools.SetField(hand, "playerCaught", GameAssets.PlayerCaught);
        built.Eating = hero.AddComponent<Eating>();
        SetupTools.SetField(built.Eating, "carrier", built.Carrier);
        SetupTools.SetField(built.Eating, "stash", stash);
        SetupTools.SetField(built.Eating, "stashPlace", stash.GetComponent<HeroPlace>());
        SetupTools.SetField(built.Eating, "hand", hand);

        Transform bread = InHand(head, "Bread in Hand", FistOnBread);
        Transform loaf = SetupTools.Child(bread, "Loaf").transform;
        LevelPropBuilder.Loaf(loaf, Vector3.zero, GameAssets.Plain("BreadInHand", BreadInHandColor));
        Finish(bread);
        Transform bottle = InHand(head, "Bottle in Hand", FistOnBottle);
        PropBuilder.BottleShapes(bottle, GameAssets.Plain("WaterInHand", WaterInHandColor), GameAssets.Plain("CapInHand", CapInHandColor));
        Finish(bottle);

        foreach (Pickup pickup in pickups)
        {
            if (pickup.Kind == ItemKind.Food)
            {
                AddMeal(pickup, "eat the bread", bread, loaf, BreadTurn, BreadAtMouth, GameAssets.BiteTaken);
            }
            else if (pickup.Kind == ItemKind.Water)
            {
                AddMeal(pickup, "drink the water", bottle, null, BottleTurn, BottleAtMouth, GameAssets.GulpTaken);
            }
        }
    }

    private static void AddMeal(Pickup pickup, string prompt, Transform shape, Transform shrinks, Vector3 turn, Vector3 place, GameEvent mouthfulTaken)
    {
        Meal meal = pickup.gameObject.AddComponent<Meal>();
        SetupTools.SetText(meal, "prompt", prompt);
        SetupTools.SetField(meal, "shapeInHand", shape);
        SetupTools.SetField(meal, "shrinks", shrinks);
        SetupTools.SetVector(meal, "turnAtMouth", turn);
        SetupTools.SetVector(meal, "placeAtMouth", place);
        SetupTools.SetNumber(meal, "mouthfuls", MouthfulsOfOneThing);
        SetupTools.SetNumber(meal, "foodInMouthful", FoodInMouthful);
        SetupTools.SetField(meal, "mouthfulTaken", mouthfulTaken);
    }

    private static Transform InHand(Transform head, string name, Vector3 fist)
    {
        Transform thing = SetupTools.Child(head, name).transform;
        DigPropBuilder.Fist(thing, fist);
        return thing;
    }

    private static void Finish(Transform thing)
    {
        DigPropBuilder.NoShadows(thing);
        // It is seen only while he eats.
        thing.gameObject.SetActive(false);
    }
}
