using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

/// <summary>
/// Builds the small things of a level that are taken or that move, from the model of the simulation (SmallThingsModel):
/// what lies in the tunnel, the hole in the wall with its stones and its blanket, the box in the cell, and the lever of the power.
/// Sizes are in meters.
/// </summary>
public static class SmallThingsBuilder
{
    // How far from the place of a thing he can use it.
    private const float Reach = 1.6f;

    // The box that stops him at the box of food, a little bigger than the box itself.
    private static readonly Vector3 FoodBoxBlock = new Vector3(0.68f, 0.32f, 0.48f);

    // The blanket hangs this far in front of the wall. In its own space the crate is behind it, because it is turned to the wall.
    private const float BlanketInFront = 0.18f;
    private const float BlanketMiddle = 0.67f;
    private static readonly Vector3 CratePlace = new Vector3(0f, 0.16f, -0.2f);
    private const float BlanketThickness = 0.05f;
    private const float HalfTurn = 180f;

    // ---- the lever
    private const float LeverSeconds = 0.9f;
    private const string LeverPrompt = "pull the power lever down";

    // ---------------------------------------------------------------- shapes only. Each stands at the place of its parent

    /// <summary>A long loaf of bread, lying.</summary>
    public static GameObject Bread(Transform parent)
    {
        return Shape(parent, "Lying Bread");
    }

    /// <summary>A bottle of water, standing.</summary>
    public static GameObject Bottle(Transform parent)
    {
        return Shape(parent, "Lying Water");
    }

    /// <summary>The folding spade, standing on its blade and leaning east (+X).</summary>
    public static GameObject Spade(Transform parent)
    {
        return Shape(parent, "Lying Spade");
    }

    /// <summary>A coil of red cable, lying.</summary>
    public static GameObject CableCoil(Transform parent)
    {
        return Shape(parent, "Lying Cable");
    }

    /// <summary>The bulb on its box. The parent is at the top of the box, 0.7 meters above the floor.</summary>
    public static GameObject BulbOnBox(Transform parent)
    {
        return Shape(parent, "Lying Bulb");
    }

    /// <summary>The note on its crate. The parent is at the top of the crate, half a meter above the floor.</summary>
    public static GameObject NoteOnCrate(Transform parent)
    {
        return Shape(parent, "Lying Note");
    }

    /// <summary>The white sack that leans on the others, with the word he wrote on its front or without it.</summary>
    public static GameObject WhiteSack(Transform parent, bool hasWord)
    {
        GameObject sack = Shape(parent, "White Sack");
        if (hasWord)
        {
            sack.transform.Find("Bag/Front").GetComponent<Renderer>().sharedMaterial = SmallThingsModel.WrittenSack;
        }
        return sack;
    }

    /// <summary>
    /// The switch of the electric room. The parent is on the wall, at the middle of the plate, and its forward (+Z) points into the room.
    /// It is pulled by holding the action key, and it has a PowerLever: what happens then listens to PulledDown.
    /// </summary>
    public static GameObject Lever(Transform parent)
    {
        GameObject lever = SetupTools.Child(parent, "Power Lever");
        // In the model the room is behind the lever.
        Transform shape = SmallThingsModel.Part(lever.transform, "Lever");
        shape.localRotation = Quaternion.Euler(0f, HalfTurn, 0f);

        Interactable pull = UsedFromItsPlace(SetupTools.MakeUsable(lever, LeverPrompt, LeverSeconds, false));
        SetupTools.SetNumber(pull, "handWork", (int)HandWork.Lever);
        PowerLever power = lever.AddComponent<PowerLever>();
        Transform bar = shape.Find("Bar");
        SetupTools.SetField(power, "bar", bar);
        SetupTools.SetField(power, "handle", bar.Find("Handle Place"));
        return lever;
    }

    private static GameObject Shape(Transform parent, string part)
    {
        return SmallThingsModel.Part(parent, part).gameObject;
    }

    // ---------------------------------------------------------------- things at their exact place

    /// <summary>A place on the map, in tiles, as a place in the world. Rows go down on the map, and north is +Z in the world.</summary>
    public static Vector3 PlaceAt(LevelLayout layout, Vector2 tiles, float height = 0f)
    {
        return new Vector3(tiles.x * layout.tileSize, height, -tiles.y * layout.tileSize);
    }

    /// <summary>
    /// A thing at its exact place, used from the place next to it. The object that is returned is where he stands, and the shape
    /// is what is hidden when the thing is taken.
    /// </summary>
    public static GameObject AtPlace(Transform things, LevelLayout layout, ThingPlace spot, string name, Func<Transform, GameObject> build, out GameObject shape)
    {
        GameObject thing = SetupTools.Child(things, name);
        thing.transform.position = PlaceAt(layout, spot.standAt);
        shape = build(thing.transform);
        shape.transform.position = PlaceAt(layout, spot.place, spot.height);
        return thing;
    }

    /// <summary>Makes a thing used from its place, whatever way he faces, like everything in the simulation.</summary>
    public static Interactable UsedFromItsPlace(Interactable thing)
    {
        SetupTools.SetNumber(thing, "reach", Reach);
        SetupTools.SetFlag(thing, "needsLooking", false);
        return thing;
    }

    // ---------------------------------------------------------------- the box in the cell

    /// <summary>The box with its lid. Its script is connected later, by ConnectFoodBox.</summary>
    public static GameObject FoodBox(Transform parent)
    {
        GameObject box = Shape(parent, "Food Box");
        BoxCollider block = box.AddComponent<BoxCollider>();
        block.size = FoodBoxBlock;
        block.center = Vector3.up * (FoodBoxBlock.y * Proportions.Half);
        return box;
    }

    /// <summary>Lets the lid open when he is near, and shows what is kept inside.</summary>
    public static void ConnectFoodBox(Stash stash, MealInHand meals)
    {
        Transform shape = stash.transform.Find("Food Box");
        FoodBoxView view = shape.gameObject.AddComponent<FoodBoxView>();
        SetupTools.SetField(view, "box", stash.GetComponent<FoodBox>());
        SetupTools.SetField(view, "stash", stash);
        SetupTools.SetField(view, "meals", meals);
        SetupTools.SetField(view, "lid", shape.Find("Lid"));
        SetupTools.SetField(view, "breadInside", shape.Find("Bread Inside"));
        SetupTools.SetField(view, "waterInside", shape.Find("Water Inside"));
    }

    // ---------------------------------------------------------------- the hole in the wall of the cell

    /// <summary>
    /// The stones that close the way with the earth behind them, and one box that stops the hero and the guards' eyes.
    /// The wall is an object on the floor, at the face of the wall, that looks into the cell.
    /// </summary>
    public static GameObject Stones(Transform wall, HiddenWay way, float tileSize, float height)
    {
        // It is the box that is turned off when the way opens. The stones themselves go one by one, so they are next to it.
        Transform hole = SetupTools.Child(wall, "Hole").transform;
        hole.localPosition = Vector3.back * (tileSize * Proportions.Half);
        GameObject block = SetupTools.Child(hole, "Block");
        Block(block, new Vector3(tileSize, height, tileSize));
        SmallThingsModel.Part(block.transform, "Earth Behind the Stones");

        Transform loose = SmallThingsModel.Part(hole, "Loose Stones");
        var all = new List<Object>();
        foreach (Transform stone in loose)
        {
            all.Add(stone.gameObject);
        }
        LooseStones view = loose.gameObject.AddComponent<LooseStones>();
        SetupTools.SetField(view, "way", way);
        SetupTools.SetArray(view, "stones", all.ToArray());
        return block;
    }

    /// <summary>The blanket with the crate at its foot. Returns the box that stops the hero and the guards' eyes while it hides the way.</summary>
    public static GameObject Blanket(Transform wall, HiddenWay way, float width, float height)
    {
        Transform cover = SetupTools.Child(wall, "Blanket").transform;
        cover.localPosition = Vector3.forward * BlanketInFront;
        cover.localRotation = Quaternion.Euler(0f, HalfTurn, 0f);
        Transform cloth = SmallThingsModel.Part(cover, "Blanket");
        cloth.localPosition = Vector3.up * BlanketMiddle;
        Transform crate = SmallThingsModel.Part(cover, "Foot Crate");
        crate.localPosition = CratePlace;
        SlidingBlanket view = cover.gameObject.AddComponent<SlidingBlanket>();
        SetupTools.SetField(view, "way", way);
        SetupTools.SetField(view, "cloth", cloth);
        SetupTools.SetField(view, "crate", crate);

        GameObject block = SetupTools.Child(cover, "Block");
        Block(block, new Vector3(width, height, BlanketThickness));
        return block;
    }

    private static void Block(GameObject thing, Vector3 size)
    {
        BoxCollider box = thing.AddComponent<BoxCollider>();
        box.size = size;
        box.center = Vector3.up * (size.y * Proportions.Half);
        thing.layer = LayerMask.NameToLayer(GameAssets.WallsLayer);
    }
}
