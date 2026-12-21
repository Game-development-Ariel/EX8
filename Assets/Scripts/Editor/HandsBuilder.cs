using System;
using UnityEngine;
using Object = UnityEngine.Object;

/// <summary>Builds the hero's two hands under his head, with every thing they can hold, and connects them to what he does (HeroHands).</summary>
public static class HandsBuilder
{
    // In the model, everything the right hand can hold has this before its name, and the thing without the hand has this name.
    private const string HeldPrefix = "Held ";
    private const string ThingName = "Thing";
    private const string GlassPath = ThingName + "/Glass";

    /// <summary>Call it when everything the hero uses is built. The level must have hunger and a hidden way: the hands follow both.</summary>
    public static void Build(LevelGame built, GameObject hero, Transform head)
    {
        Transform rig = SetupTools.Child(head, "Hero Hands").transform;
        var kinds = (HeldThing[])Enum.GetValues(typeof(HeldThing));
        var held = new Object[kinds.Length];
        var things = new Object[kinds.Length];
        for (int i = 0; i < kinds.Length; i++)
        {
            Transform hand = SmallThingsModel.Part(rig, HeldPrefix + kinds[i]);
            held[i] = hand;
            things[i] = hand.Find(ThingName);
        }

        HeroHands hands = rig.gameObject.AddComponent<HeroHands>();
        SetupTools.SetArray(hands, "workers", new Object[] { built.Hands, built.BlanketHands });
        SetupTools.SetField(hands, "carrier", built.Carrier);
        SetupTools.SetField(hands, "meals", hero.GetComponent<MealInHand>());
        SetupTools.SetField(hands, "lamp", built.Lamp);
        SetupTools.SetField(hands, "head", head.GetComponent<HeadBob>());
        SetupTools.SetField(hands, "verses", built.Verses);
        SetupTools.SetField(hands, "levelWon", GameAssets.LevelWon);
        SetupTools.SetArray(hands, "held", held);
        SetupTools.SetArray(hands, "things", things);
        SetupTools.SetField(hands, "leftOpen", SmallThingsModel.Part(rig, "Left Open"));
        SetupTools.SetField(hands, "leftFlat", SmallThingsModel.Part(rig, "Left Flat"));
        var bulb = (Transform)held[(int)HeldThing.Bulb];
        SetupTools.SetField(hands, "glass", bulb.Find(GlassPath).GetComponent<Renderer>());
    }
}
