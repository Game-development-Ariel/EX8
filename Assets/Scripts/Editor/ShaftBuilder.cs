using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Builds the hidden way of a level: the stones in the wall of the cell with the blanket over them, crawling in the shaft behind it,
/// the box of food in the cell, and the first task of the day. The tasks after it are in WayTasksBuilder. The shapes are in ShaftPropBuilder.
/// Nothing here is built in a level whose map has no stones ('j').
/// </summary>
public static class ShaftBuilder
{
    private const string WindTitle = "Check the stones in the wall of the cell";

    // Seconds of holding the action key.
    private const float FeelSeconds = 1f;
    private const float OpenSeconds = 12f;

    // How far, in meters, the things at the wall are reached from, in the cell and in the shaft. One distance for all of them:
    // wherever he moves the stones from, he can also hang the blanket. The blanket's key works whatever way he faces.
    private const float WallReach = 1.35f;
    private const float EveryDirection = 180f;

    // The things he uses at the wall are a little in front of it, and at this height, in meters.
    private const float InFrontOfWall = 0.25f;
    private const float ThingHeight = 0.6f;

    private static readonly Vector2Int NoTile = new Vector2Int(-1, -1);

    /// <summary>The box in the cell, and the stash in it.</summary>
    public static Stash FoodBox(LevelLayout layout, Transform things, Carrier carrier, LevelGame built)
    {
        Transform anchor = LevelPropBuilder.Anchor(things, "Food Box", layout, layout.FindAll(LevelLayout.FoodBox)[0]);
        ShaftPropBuilder.FoodBox(anchor);
        SetupTools.MakeUsable(anchor.gameObject, "", 0f, false);
        FoodBox box = anchor.gameObject.AddComponent<FoodBox>();
        Stash stash = anchor.gameObject.AddComponent<Stash>();
        SetupTools.SetField(stash, "carrier", carrier);
        SetupTools.SetFlag(stash, "fillsByItself", false);
        SetupTools.SetField(box, "hero", carrier.transform);
        SetupTools.SetField(box, "carrier", carrier);
        SetupTools.SetField(box, "stash", stash);
        built.Thinkers.Add(box);
        return stash;
    }

    /// <summary>
    /// The way itself, crawling, the cell, and the second pair of hands for the blanket's key.
    /// Returns the place where he feels the wind between the stones, or null on the days after he opened the way.
    /// </summary>
    public static Interactable BuildWay(LevelSettings level, Transform things, GameObject hero, Transform head, LevelGame built)
    {
        LevelLayout layout = level.layout;
        Vector2Int stonesTile = layout.FindAll(LevelLayout.Stones)[0];
        Vector2Int cellTile = NextCellTile(layout, stonesTile);
        Vector3 toCell = (layout.TileCenter(cellTile) - layout.TileCenter(stonesTile)).normalized;

        // It stands on the floor where the wall of the cell is, and faces the cell.
        GameObject wayObject = SetupTools.Child(things, "Hidden Way");
        wayObject.transform.SetPositionAndRotation(layout.TileCenter(stonesTile) + toCell * (layout.tileSize * Proportions.Half), Quaternion.LookRotation(toCell));
        Transform wall = wayObject.transform;

        bool wasOpenedBefore = level.laterDay != null;
        Interactable wind = wasOpenedBefore ? null : AtTheWall(wall, "Wind", WindTitle, FeelSeconds, true);
        Interactable stones = AtTheWall(wall, "Stones to Move", "", OpenSeconds, true);
        // He moves the stones from the same place where he felt the wind.
        if (wind != null)
        {
            StandPlaces.Set(wind, layout, cellTile, Vector2.zero, StandPlaces.TaskReach);
        }
        StandPlaces.Set(stones, layout, cellTile, Vector2.zero, StandPlaces.TaskReach);
        Interactable blanket = AtTheWall(wall, "Blanket to Move", "hide it with the blanket", 0f, false);

        HiddenWay way = wayObject.AddComponent<HiddenWay>();
        SetupTools.SetFlag(way, "startsOpen", wasOpenedBefore);
        SetupTools.SetField(way, "stonesToMove", stones);
        SetupTools.SetField(way, "blanketToMove", blanket);
        SetupTools.SetField(way, "stones", ShaftPropBuilder.Stones(wall, layout.tileSize, layout.HeightAt(stonesTile)));
        SetupTools.SetField(way, "firstGap", ShaftPropBuilder.Gap(wall));
        SetupTools.SetField(way, "blanket", ShaftPropBuilder.Blanket(wall, layout.tileSize));
        SetupTools.SetField(way, "blanketAside", ShaftPropBuilder.BlanketAside(wall, layout.tileSize));
        ShaftPropBuilder.Rope(wall, layout.tileSize);

        Crawling crawling = hero.AddComponent<Crawling>();
        SetupTools.SetField(crawling, "movement", hero.GetComponent<FirstPersonMovement>());
        SetupTools.SetField(crawling, "head", head.GetComponent<HeadBob>());
        SetupTools.SetField(crawling, "way", way);
        SetupTools.SetNumber(crawling, "tileSize", layout.tileSize);
        SetupTools.SetVectors(crawling, "lowTiles", LowTiles(layout));

        HomeCell cell = wayObject.AddComponent<HomeCell>();
        SetupTools.SetField(cell, "hero", hero.transform);
        SetupTools.SetField(cell, "layout", layout);
        SetupTools.SetField(cell, "crawling", crawling);
        SetupTools.SetField(cell, "way", way);

        built.Way = way;
        built.Cell = cell;
        built.Blanket = blanket;
        built.BlanketHands = hero.AddComponent<Interactor>();
        SetupTools.SetField(built.BlanketHands, "head", head);
        SetupTools.SetText(built.BlanketHands, "key", DefaultKeys.Blanket);
        SetupTools.SetText(built.BlanketHands, "padButton", DefaultKeys.PadBlanket);
        SetupTools.SetNumber(built.BlanketHands, "sideAngle", EveryDirection);
        SetupTools.SetArray(built.BlanketHands, "things", new Object[] { blanket });
        return wind;
    }

    /// <summary>The first task of day 23: to feel the wind between the stones.</summary>
    public static LevelTask WindTask(Transform taskParent, Interactable wind)
    {
        UseTask task = LevelGameBuilder.AddTask<UseTask>(taskParent, WindTitle,
            "There is a hollow behind the stones. It won't move with bare hands. I need a tool.", 0, "", false, wind.transform);
        SetupTools.SetText(task, "hint", "A wind blows from there. Where does it come from?");
        SetupTools.SetField(task, "thing", wind);
        return task;
    }

    private static Interactable AtTheWall(Transform wall, string name, string prompt, float seconds, bool worksOnce)
    {
        GameObject thing = SetupTools.Child(wall, name);
        thing.transform.localPosition = new Vector3(0f, ThingHeight, InFrontOfWall);
        Interactable usable = SetupTools.MakeUsable(thing, prompt, seconds, worksOnce);
        SetupTools.SetNumber(usable, "reach", WallReach);
        return usable;
    }

    /// <summary>The tile of the cell that the stones face.</summary>
    private static Vector2Int NextCellTile(LevelLayout layout, Vector2Int stones)
    {
        HashSet<Vector2Int> cell = layout.CellTiles();
        foreach (Vector2Int side in LevelLayout.FourSides)
        {
            if (cell.Contains(stones + side))
            {
                return stones + side;
            }
        }
        Debug.LogError("The stones of the map ('j') have to be in a wall of the cell.");
        return NoTile;
    }

    /// <summary>The tiles where he crawls: the shaft, the hole in the wall, and the tunnel he digs.</summary>
    private static Vector3[] LowTiles(LevelLayout layout)
    {
        List<Vector2Int> tiles = layout.FindAll(LevelLayout.ShaftFloor);
        tiles.AddRange(layout.FindAll(LevelLayout.Stones));
        tiles.AddRange(layout.FindAll(LevelLayout.Dug));
        tiles.AddRange(layout.FindAll(LevelLayout.Earth));
        tiles.AddRange(layout.FindAll(LevelLayout.Root));
        return tiles.ConvertAll(layout.TileCenter).ToArray();
    }
}
