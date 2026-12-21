using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// What the game of a level needs from the HUD, and what the HUD needs from the game. The level's builder passes it
/// from LevelGameBuilder to HudBuilder, so the two builders don't have to know each other's objects.
/// </summary>
public class LevelGame
{
    public Hope Hope;
    public Interactor Hands;
    public Carrier Carrier;
    public Lamp Lamp;
    public LevelTasks Tasks;
    public LevelRound Round;
    public Transform Hero;
    public Transform Mattress;
    public Transform[] Guards;

    /// <summary>The hero's hunger. Null in a level without hunger.</summary>
    public Hunger Hunger;

    /// <summary>The eating key, or null in a level without hunger.</summary>
    public Eating Eating;

    /// <summary>The digging of the level. All three are null in a level with nothing to dig.</summary>
    public Interactable Spoon;
    public DigTunnel Tunnel;
    public GuardHearing Hearing;

    /// <summary>The hidden way out of the cell and what belongs to it. All null in a level without a shaft.</summary>
    public HiddenWay Way;
    public HomeCell Cell;
    public Interactor BlanketHands;
    public Interactable Blanket;

    /// <summary>Shows a verse inside the world.</summary>
    public VerseSight Verses;

    /// <summary>What the hero has hidden at home: under the mattress or in his box.</summary>
    public Stash Stash;

    /// <summary>The scripts that show the hero's thoughts. The HUD gives each of them its thought line (the field "thoughts").</summary>
    public readonly List<Object> Thinkers = new List<Object>();
}

/// <summary>
/// Builds the game of a level on top of its map: the things the hero takes (food, water, cables, the bulb), the sandbags
/// (the earth he digs is built by DigBuilder), the quiet places, the tasks, and the rules (hope that runs down, the prayer, the lamp,
/// the bombings, the cell check, the breaking point). Which of them a level has is written in its LevelSettings asset
/// and in its map. The words of the tasks are here, and after the build they are fields in the scene.
/// Everything the hero uses is built under "Things" and not under the tunnel, because the tunnel is drawn as one still piece.
/// </summary>
public static class LevelGameBuilder
{
    // ---- how the hero uses things: seconds of holding the action key. 0 is one press.
    private const float LookSeconds = 1f;
    private const float TouchSandbagsSeconds = 1.5f;
    private const float MoveSandbagsSeconds = 3f;
    private const float TakeBulbSeconds = 2f;
    private const float WriteSeconds = 4f;

    // ---- the hope the tasks give (the design's table "what raises hope")
    private const int HopeFromMarks = 10;
    private const int HopeFromSandbags = 5;
    private const int HopeFromFood = 10;
    private const int HopeFromLamp = 25;
    private const int HopeFromWriting = 30;

    // ---- the hero's lamp: a weak warm light. It shines from just behind his left shoulder and not from the bulb in his hand:
    // a light that close to his hands and to the earth would burn them white.
    private static readonly Color LampColor = new Color(1f, 0.82f, 0.55f);
    private const float LampRange = 7f;
    private const float LampIntensity = 2.1f;
    private static readonly Vector3 LampPlace = new Vector3(-0.3f, 0.05f, -0.15f);

    // The things the hero uses stand at this height above the floor, so the marker of a task floats at a good height.
    private const float ThingHeight = 0.5f;

    // He prays standing in the quiet place itself, and not from next to it.
    private const float QuietPlaceReach = 1f;
    private const string PromptWhenNotQuiet = "someone is too close to pray";

    // The cell check: the stops on a route are counted from 1 in the level's asset, and from 0 in the game.
    private const int FirstStopNumber = 1;

    // The thoughts while digging: after how many meters each one comes.
    // In the last level the root comes one meter before the end.
    private const int MetersBeforeTheFirstThought = 1;
    private const int MetersBeforeThePage = 4;
    private const int MetersLeftAtTheRoot = 1;

    /// <summary>
    /// Builds the game of the level. The hero, the mattress and the guards are already built. digLayers is the earth layer of
    /// every tile of the tunnel he digs, verses shows the verse of a prayer, and guards are the eyes of the guards, in the order of the level's list.
    /// </summary>
    public static LevelGame Build(LevelSettings level, LevelDressing dressing, Dictionary<Vector2Int, int> digLayers,
        GameObject game, GameObject hero, Transform head, GameObject mattressObject, GuardVision[] guards, VerseSight verses)
    {
        LevelLayout layout = level.layout;
        var built = new LevelGame { Hero = hero.transform, Mattress = mattressObject.transform, Hope = hero.GetComponent<Hope>(), Verses = verses };
        built.Hands = hero.GetComponent<Interactor>();
        built.Guards = new Transform[guards.Length];
        for (int i = 0; i < guards.Length; i++)
        {
            built.Guards[i] = guards[i].transform;
        }

        Carrier carrier = AddToHero(level, hero, head, built);
        built.Carrier = carrier;
        Mattress mattress = mattressObject.GetComponent<Mattress>();
        Transform things = new GameObject("Things").transform;
        bool hasShaft = layout.FindAll(LevelLayout.Stones).Count > 0;
        Stash stash = hasShaft ? ShaftBuilder.FoodBox(level, things, carrier) : MattressStash(mattressObject, carrier);
        built.Stash = stash;
        Transform taskParent = SetupTools.Child(game.transform, "Tasks").transform;
        var tasks = new List<Object>();

        if (hasShaft)
        {
            tasks.Add(ShaftBuilder.BuildWay(level, things, taskParent, hero, head, built));
        }
        if (level.findTheMarks)
        {
            tasks.Add(MarksTask(level, things, taskParent, hero.GetComponent<Prayer>(), verses));
        }
        DigSite digSite = BuildDigging(level, dressing, digLayers, things, game, hero, head, built, out int metersToDig);
        List<Pickup> pickups = BuildPickups(level, layout, things, carrier);
        // The lamp comes before the sandbags, in the list and in the game: without light there is no digging.
        if (level.buildTheLamp)
        {
            tasks.Add(LampTask(taskParent, stash, carrier, pickups));
        }
        if (hasShaft)
        {
            // Here the food comes before the wall: he can't open it on an empty stomach, and what he brings is safe in the box.
            tasks.Add(FoodTask(level, taskParent, stash, carrier, pickups));
            tasks.AddRange(ShaftBuilder.BuildOpening(taskParent, game, carrier, built, pickups));
        }
        BuildSandbags(level, things, taskParent, digSite, built.Tunnel, tasks);
        if (digSite != null)
        {
            tasks.Add(SpoonTask(level, taskParent, built.Spoon));
            tasks.Add(DigTask(level, taskParent, digSite, metersToDig));
        }
        if (level.bringFood && !hasShaft)
        {
            tasks.Add(FoodTask(level, taskParent, stash, carrier, pickups));
        }
        BuildQuietPlaces(level, things, hero.GetComponent<Prayer>());
        DiscoveryBuilder.BuildMemories(level, things, built);
        DiscoveryBuilder.LetGuardsFeel(level, game, guards);

        built.Tasks = game.AddComponent<LevelTasks>();
        SetupTools.SetArray(built.Tasks, "tasks", tasks.ToArray());
        SetupTools.SetField(built.Tasks, "hope", built.Hope);
        SetupTools.SetField(built.Tasks, "taskDone", GameAssets.TaskDone);
        built.Thinkers.Add(built.Tasks);

        built.Hunger = BuildHunger(level, game);
        MealBuilder.Build(built, hero, stash, pickups);
        if (hasShaft)
        {
            SmallThingsBuilder.ConnectFoodBox(stash, hero.GetComponent<MealInHand>());
            HandsBuilder.Build(built, hero, head);
        }
        BuildRules(level, game, mattress, built);
        if (level.hasBreakingPoint)
        {
            BuildBreakingPoint(game, mattress, pickups, built);
        }
        if (level.guardWhoChecksTheCell >= FirstStopNumber && level.guardWhoChecksTheCell <= guards.Length)
        {
            BuildCellCheck(level, guards[level.guardWhoChecksTheCell - FirstStopNumber].gameObject, mattress);
        }
        return built;
    }

    private static Stash MattressStash(GameObject mattress, Carrier carrier)
    {
        Stash stash = mattress.AddComponent<Stash>();
        SetupTools.SetField(stash, "carrier", carrier);
        return stash;
    }

    // ---------------------------------------------------------------- the hero

    /// <summary>What the hero has only in a level: the level's hope, slower legs with less hope, hands that carry, the prayer and the lamp.</summary>
    private static Carrier AddToHero(LevelSettings level, GameObject hero, Transform head, LevelGame built)
    {
        SetupTools.SetNumber(built.Hope, "atStart", level.hopeAtStart);
        SetupTools.SetNumber(built.Hope, "ceiling", level.hopeCeiling);

        FirstPersonMovement movement = hero.GetComponent<FirstPersonMovement>();
        HopeSpeed hopeSpeed = hero.AddComponent<HopeSpeed>();
        SetupTools.SetField(hopeSpeed, "hope", built.Hope);
        SetupTools.SetField(hopeSpeed, "movement", movement);

        Carrier carrier = hero.AddComponent<Carrier>();
        SetupTools.SetField(carrier, "playerCaught", GameAssets.PlayerCaught);
        SetupTools.SetField(carrier, "itemTaken", GameAssets.ItemTaken);

        Prayer prayer = hero.AddComponent<Prayer>();
        SetupTools.SetField(prayer, "hope", built.Hope);
        SetupTools.SetArray(prayer, "guards", built.Guards);
        SetupTools.SetField(prayer, "verses", built.Verses);
        SetupTools.SetNumber(prayer, "secondsBetweenPrayers", level.secondsBetweenPrayers);
        SetupTools.SetField(prayer, "prayed", GameAssets.Prayed);
        built.Thinkers.Add(prayer);

        // The lamp's light has no shadows, like the weak light around him: it never draws his own shadow on the wall.
        Light lampLight = SetupTools.Child(head, "Lamp Light").AddComponent<Light>();
        lampLight.transform.localPosition = LampPlace;
        lampLight.type = LightType.Point;
        lampLight.color = LampColor;
        lampLight.range = LampRange;
        lampLight.intensity = LampIntensity;
        built.Lamp = hero.AddComponent<Lamp>();
        SetupTools.SetField(built.Lamp, "lampLight", lampLight);
        // In a level with a shaft the bulb is one of the things in his hands (HandsBuilder).
        if (level.layout.FindAll(LevelLayout.Stones).Count == 0)
        {
            SetupTools.SetField(built.Lamp, "bulbInHand", DigPropBuilder.BulbInHand(head));
        }
        SetupTools.SetField(built.Lamp, "playerCaught", GameAssets.PlayerCaught);
        SetupTools.SetField(built.Lamp, "lampSwitched", GameAssets.LampSwitched);
        SetupTools.SetFlag(built.Lamp, "isBuilt", level.startsWithLamp);
        SetupTools.SetNumber(built.Lamp, "batterySeconds", level.lampBatterySeconds);
        SetupTools.SetField(built.Lamp, "buildWhenRaised", GameAssets.LampBuilt);

        SetupTools.SetField(head.gameObject.AddComponent<Tremor>(), "shakeWhenRaised", GameAssets.PowerOut);
        return carrier;
    }

    // ---------------------------------------------------------------- the things he takes

    /// <summary>Food, water, the cables and the bulb of the broken lamp, wherever the map marks them.</summary>
    private static List<Pickup> BuildPickups(LevelSettings level, LevelLayout layout, Transform things, Carrier carrier)
    {
        var pickups = new List<Pickup>();
        AddAtPlaces(pickups, level, things, carrier, LevelLayout.Food, ItemKind.Food, "take the bread", SmallThingsBuilder.Bread);
        AddAtPlaces(pickups, level, things, carrier, LevelLayout.Water, ItemKind.Water, "take the water", SmallThingsBuilder.Bottle);
        AddAtPlaces(pickups, level, things, carrier, LevelLayout.Spade, ItemKind.Spade, "take the folding spade", SmallThingsBuilder.Spade);
        foreach (Vector2Int tile in TilesOf(level, LevelLayout.Food))
        {
            Transform crate = LevelPropBuilder.Anchor(things, "Food", layout, tile);
            GameObject bread = LevelPropBuilder.Food(crate);
            pickups.Add(MakePickup(crate.gameObject, bread, ItemKind.Food, "take the bread", 0f, carrier));
        }
        foreach (Vector2Int tile in TilesOf(level, LevelLayout.Water))
        {
            GameObject crates = PropBuilder.WaterOnCrates(layout.TileCenter(tile), out GameObject bottle);
            crates.transform.SetParent(things, true);
            pickups.Add(MakePickup(crates, bottle, ItemKind.Water, "take the water", 0f, carrier));
        }
        foreach (Vector2Int tile in layout.FindAll(LevelLayout.Cable))
        {
            // The coil is hidden when it is taken, so the thing he uses is an object of its own at the same place.
            GameObject coil = LevelPropBuilder.CableCoil(things, layout, tile);
            // On a day with no lamp to build the coil only lies there.
            if (!level.buildTheLamp)
            {
                continue;
            }
            GameObject place = SetupTools.Child(things, "Cable to Take");
            place.transform.position = layout.TileCenter(tile);
            pickups.Add(MakePickup(place, coil, ItemKind.Cable, "take the cable", 0f, carrier));
        }
        foreach (Vector2Int tile in layout.FindAll(LevelLayout.BrokenLamp))
        {
            // The bulb was taken on day 140. On other days the broken lamp has none.
            if (!level.buildTheLamp)
            {
                continue;
            }
            GameObject place = SetupTools.Child(things, "Bulb to Take");
            place.transform.position = layout.TileCenter(tile);
            Vector3 underTheShade = layout.TileCenter(tile) + Vector3.up * (layout.HeightAt(tile) - LevelPropBuilder.LampDropFromCeiling);
            GameObject bulb = LevelPropBuilder.LooseBulb(things, underTheShade);
            pickups.Add(MakePickup(place, bulb, ItemKind.Bulb, "take the bulb from the broken lamp", TakeBulbSeconds, carrier));
        }
        return pickups;
    }

    /// <summary>The things of one kind that have an exact place in the level. He takes them from the place next to them.</summary>
    private static void AddAtPlaces(List<Pickup> pickups, LevelSettings level, Transform things, Carrier carrier,
        char letter, ItemKind kind, string prompt, System.Func<Transform, GameObject> build)
    {
        foreach (ThingPlace spot in level.PlacesOf(letter))
        {
            GameObject thing = SmallThingsBuilder.AtPlace(things, level.layout, spot, $"{kind} to Take", build, out GameObject shape);
            pickups.Add(MakePickup(thing, shape, kind, prompt, 0f, carrier));
            SmallThingsBuilder.UsedFromItsPlace(thing.GetComponent<Interactable>());
        }
    }

    /// <summary>The tiles of the things with this letter, or none when the level has their exact places.</summary>
    private static List<Vector2Int> TilesOf(LevelSettings level, char letter)
    {
        return level.PlacesOf(letter).Count > 0 ? new List<Vector2Int>() : level.layout.FindAll(letter);
    }

    private static Pickup MakePickup(GameObject thing, GameObject shape, ItemKind kind, string prompt, float holdSeconds, Carrier carrier)
    {
        SetupTools.MakeUsable(thing, prompt, holdSeconds, true);
        Pickup pickup = thing.AddComponent<Pickup>();
        SetupTools.SetNumber(pickup, "kind", (int)kind);
        SetupTools.SetField(pickup, "shape", shape);
        SetupTools.SetField(pickup, "carrier", carrier);
        return pickup;
    }

    /// <summary>The first thing of a kind, as the place a task points at. Null when the map has none.</summary>
    public static Transform PlaceOf(List<Pickup> pickups, ItemKind kind)
    {
        foreach (Pickup pickup in pickups)
        {
            if (pickup.Kind == kind)
            {
                return pickup.transform;
            }
        }
        return null;
    }

    // ---------------------------------------------------------------- the tasks

    /// <summary>Stage 2 of the design: the tally marks of those who were here before, scratched in the wall by the turn.</summary>
    private static LevelTask MarksTask(LevelSettings level, Transform things, Transform taskParent, Prayer prayer, VerseSight verses)
    {
        LevelLayout layout = level.layout;
        Vector2Int wallTile = layout.FindAll(LevelLayout.TallyMarks)[0];
        // The marks are on a wall tile. He looks at them from the floor tile in front of it.
        GameObject place = SetupTools.Child(things, "Marks to Look At");
        place.transform.position = layout.TileCenter(wallTile + layout.FirstOpenSide(wallTile)) + Vector3.up * ThingHeight;
        Interactable marks = SetupTools.MakeUsable(place, "look at the marks on the wall", LookSeconds, true);
        DiscoveryBuilder.AddVerse(level, place, prayer, verses);

        UseTask task = AddTask<UseTask>(taskParent, "Find the marks of those before me",
            "Lines in the wall, and blood.\nSomeone counted the days here.",
            HopeFromMarks, "I am not the first", false, place.transform);
        SetupTools.SetText(task, "hint", "hold E at the lines on the wall");
        SetupTools.SetField(task, "thing", marks);
        return task;
    }

    /// <summary>
    /// The sandbags by the turn. On day 23 he only touches them and learns the sand is soft. On day 140 he pulls them aside
    /// and finds the hole behind them. On the last night they are already aside, and he can write on a white bag.
    /// Where there is a tunnel, a sack cloth hangs over its mouth from the moment the bags are aside.
    /// </summary>
    private static void BuildSandbags(LevelSettings level, Transform things, Transform taskParent, DigSite digSite, DigTunnel tunnel, List<Object> tasks)
    {
        LevelLayout layout = level.layout;
        foreach (Vector2Int tile in layout.FindAll(LevelLayout.Sandbags))
        {
            GameObject place = SetupTools.Child(things, "Sandbags to Use");
            place.transform.position = layout.TileCenter(tile) + Vector3.up * ThingHeight;
            bool alreadyAside = IsNextTo(layout, tile, LevelLayout.Dug);

            if (digSite == null)
            {
                LevelPropBuilder.Sandbags(things, layout, tile, false);
                Interactable touch = SetupTools.MakeUsable(place, "touch the sandbags", TouchSandbagsSeconds, true);
                UseTask task = AddTask<UseTask>(taskParent, "The soft wall",
                    "\"The sandbags by the turn. The sand there is soft.\"\nThere is a place to dig. But not in the dark.",
                    HopeFromSandbags, "a place to dig", false, place.transform);
                SetupTools.SetText(task, "hint", "hold E at the sandbags by the turn");
                SetupTools.SetField(task, "thing", touch);
                tasks.Add(task);
            }
            else if (!alreadyAside)
            {
                GameObject fullWall = LevelPropBuilder.Sandbags(things, layout, tile, false);
                GameObject aside = LevelPropBuilder.Sandbags(things, layout, tile, true);
                DigBuilder.HangCloth(tunnel, aside.transform, layout);
                Interactable move = SetupTools.MakeUsable(place, "pull the sandbags aside", MoveSandbagsSeconds, true);
                if (level.buildTheLamp)
                {
                    // Until the lamp is built the bags can't be moved: the thing is locked and says why, and LampBuilt unlocks it.
                    SetupTools.SetFlag(move, "isLocked", true);
                    SetupTools.SetText(move, "promptWhileLocked", "too dark to dig. First I need a lamp: 2 cables and a bulb");
                    SetupTools.SetField(place.AddComponent<UsableAfterEvent>(), "gameEvent", GameAssets.LampBuilt);
                }
                SandbagWall wall = place.AddComponent<SandbagWall>();
                SetupTools.SetField(wall, "fullWall", fullWall);
                SetupTools.SetArray(wall, "bags", LevelPropBuilder.BagsOf(fullWall.transform));
                SetupTools.SetField(wall, "fullWallBlock", fullWall.GetComponentInChildren<BoxCollider>());
                SetupTools.SetNumber(wall, "pilePlace", LevelPropBuilder.SandbagSize.z * Proportions.Half);
                SetupTools.SetField(wall, "pulledAside", aside);
                SetupTools.SetField(wall, "digSite", digSite);
                UseTask task = AddTask<UseTask>(taskParent, "Pull the sandbags aside",
                    "Behind the bags, a small hole.\nSomeone started to dig here before me.", 0, "", false, place.transform);
                SetupTools.SetText(task, "hint", "hold E at the sandbags by the turn");
                SetupTools.SetField(task, "thing", move);
                tasks.Add(task);
            }
            else
            {
                GameObject aside = LevelPropBuilder.Sandbags(things, layout, tile, true);
                if (tunnel != null)
                {
                    DigBuilder.HangCloth(tunnel, aside.transform, layout);
                }
                if (level.canWriteOnSandbag)
                {
                    GameObject whiteBag = LevelPropBuilder.WhiteSandbag(aside.transform);
                    Interactable write = SetupTools.MakeUsable(place, "write \"hostage\" on the white sandbag", WriteSeconds, true);
                    UseTask task = AddTask<UseTask>(taskParent, "Let them know I am here",
                        "One word, on the white bag.\nIf someone finds this place, they will know.",
                        HopeFromWriting, "they will know I am here", true, place.transform);
                    SetupTools.SetField(task, "thing", write);
                    tasks.Add(task);
                    // The white bag is seen only after he wrote on it.
                    whiteBag.SetActive(false);
                    SetupTools.SetField(place.AddComponent<ShownWhenUsed>(), "shown", whiteBag);
                }
            }
        }
    }

    private static bool IsNextTo(LevelLayout layout, Vector2Int tile, char symbol)
    {
        foreach (Vector2Int side in LevelLayout.FourSides)
        {
            if (layout.SymbolAt(tile + side) == symbol)
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>Stage 3 of the design, "we need light": two cables and a bulb, brought home. When they are home the lamp is built.</summary>
    private static LevelTask LampTask(Transform taskParent, Stash stash, Carrier carrier, List<Pickup> pickups)
    {
        int cables = 0;
        foreach (Pickup pickup in pickups)
        {
            cables += pickup.Kind == ItemKind.Cable ? 1 : 0;
        }
        StashTask task = AddTask<StashTask>(taskParent, "We need light: the cables and a bulb",
            "Two cables and a bulb. My hands remember how.\nA light. The first light here that is mine.",
            HopeFromLamp, "my own light", false, PlaceOf(pickups, ItemKind.Cable));
        SetupTools.SetField(task, "stash", stash);
        SetupTools.SetField(task, "carrier", carrier);
        SetupTools.SetField(task, "raisedWhenDone", GameAssets.LampBuilt);
        SetupTools.SetText(task, "hint", "take them with E, and bring them to the mattress. One at a time is safer");
        SetNeeds(task, pickups, (ItemKind.Cable, cables), (ItemKind.Bulb, 1));
        return task;
    }

    /// <summary>Food and water from the storeroom. On day 23 no tray comes, so it is a must. Later it only gives hope.</summary>
    private static LevelTask FoodTask(LevelSettings level, Transform taskParent, Stash stash, Carrier carrier, List<Pickup> pickups)
    {
        StashTask task = AddTask<StashTask>(taskParent, "Food and water from the storeroom",
            "Bread, and water that is not salty.\nI eat slowly. It has to last.",
            HopeFromFood, "food and water", level.foodIsOptional, PlaceOf(pickups, ItemKind.Food));
        SetupTools.SetField(task, "stash", stash);
        SetupTools.SetField(task, "carrier", carrier);
        SetupTools.SetText(task, "hint", "take the bread and the water with E, and bring them to the mattress");
        if (stash.TryGetComponent(out FoodBox box))
        {
            // With a box the marker leads to it once both were taken, and what he ate on the way counts as his.
            SetupTools.SetField(task, "place", box.transform);
            SetupTools.SetFlag(task, "eatenCounts", true);
            SetupTools.SetText(task, "noteWhileCarrying", " in my hands: into the box in the cell");
            SetupTools.SetText(task, "hint", "R eats it now, or keep it for the box");
        }
        SetNeeds(task, pickups, (ItemKind.Food, 1), (ItemKind.Water, 1));
        return task;
    }

    /// <summary>
    /// The spoon. On day 140 he finds it in the hole, left by those who dug before him. On the last night it waits where he left it.
    /// Without it the earth can't be dug.
    /// </summary>
    private static LevelTask SpoonTask(LevelSettings level, Transform taskParent, Interactable spoon)
    {
        string title = level.isLastLevel ? "Take the spoon from the tunnel" : "Find something to dig with";
        string thought = level.isLastLevel
            ? "The spoon, where I left it.\nThe cloth hides me. Not my noise. Not my light."
            : "A spoon, bent, its edge worn down.\nSomeone dug here with it. Now it is mine.";
        UseTask task = AddTask<UseTask>(taskParent, title, thought, 0, "", false, spoon.transform);
        SetupTools.SetText(task, "hint", "behind the sandbags. Take it with E");
        SetupTools.SetField(task, "thing", spoon);
        return task;
    }

    private static LevelTask DigTask(LevelSettings level, Transform taskParent, DigSite digSite, int meters)
    {
        string title = level.isLastLevel ? "Dig to the root, and through it" : "Dig behind the sandbags";
        string thought = level.isLastLevel ? "" : "Three meters. The light holds.\nEnough for today.";
        DigTask task = AddTask<DigTask>(taskParent, title, thought, 0, "", false, digSite.transform);
        SetupTools.SetText(task, "hint", level.isLastLevel
            ? "F lights the lamp, hold E to dig. When the chair scrapes, run back to the mattress"
            : "F lights the lamp, hold E to dig. When steps come close: stop, and lamp off");
        SetupTools.SetField(task, "digSite", digSite);
        SetupTools.SetNumber(task, "meters", meters);
        return task;
    }

    public static T AddTask<T>(Transform taskParent, string title, string thought, int hope, string hopeReason, bool isOptional, Transform place)
        where T : LevelTask
    {
        T task = SetupTools.Child(taskParent, title).AddComponent<T>();
        SetupTools.SetText(task, "title", title);
        SetupTools.SetText(task, "thoughtWhenDone", thought);
        SetupTools.SetNumber(task, "hopeWhenDone", hope);
        SetupTools.SetText(task, "hopeReason", hopeReason);
        SetupTools.SetFlag(task, "isOptional", isOptional);
        SetupTools.SetField(task, "place", place);
        return task;
    }

    /// <summary>What a task of bringing things home needs, and the things on the map that fit it.</summary>
    private static void SetNeeds(StashTask task, List<Pickup> pickups, params (ItemKind Kind, int Count)[] needs)
    {
        var things = new List<Object>();
        foreach (Pickup pickup in pickups)
        {
            if (System.Array.Exists(needs, need => need.Kind == pickup.Kind))
            {
                things.Add(pickup);
            }
        }
        SetupTools.SetArray(task, "things", things.ToArray());

        var fields = new UnityEditor.SerializedObject(task);
        UnityEditor.SerializedProperty list = fields.FindProperty("needs");
        list.arraySize = needs.Length;
        for (int i = 0; i < needs.Length; i++)
        {
            list.GetArrayElementAtIndex(i).FindPropertyRelative("kind").enumValueIndex = (int)needs[i].Kind;
            list.GetArrayElementAtIndex(i).FindPropertyRelative("count").intValue = needs[i].Count;
        }
        fields.ApplyModifiedPropertiesWithoutUndo();
    }

    // ---------------------------------------------------------------- digging

    /// <summary>
    /// The tunnel he digs: a block of earth on every tile that is not dug yet, in the order of the way from the sandbags
    /// (a breadth-first search over the dig tiles). DigBuilder builds the blocks and all that belongs to the digging.
    /// Returns null when the map has nothing to dig.
    /// </summary>
    private static DigSite BuildDigging(LevelSettings level, LevelDressing dressing, Dictionary<Vector2Int, int> digLayers,
        Transform things, GameObject game, GameObject hero, Transform head, LevelGame built, out int metersToDig)
    {
        metersToDig = 0;
        LevelLayout layout = level.layout;
        List<Vector2Int> sandbags = layout.FindAll(LevelLayout.Sandbags);
        if (sandbags.Count == 0)
        {
            return null;
        }
        // Every dig tile with its number of steps from the sandbags. The tiles to dig are sorted by it: the closest first.
        Dictionary<Vector2Int, int> steps = layout.StepsFrom(sandbags[0], layout.IsDigTile);
        var toDig = new List<Vector2Int>();
        foreach (Vector2Int tile in steps.Keys)
        {
            char symbol = layout.SymbolAt(tile);
            if (symbol == LevelLayout.Earth || symbol == LevelLayout.Root)
            {
                toDig.Add(tile);
            }
        }
        if (toDig.Count == 0)
        {
            return null;
        }
        toDig.Sort((first, second) => steps[first].CompareTo(steps[second]));
        metersToDig = toDig.Count;

        DigSite digSite = DigBuilder.Build(level, dressing, digLayers, steps, toDig, things, hero, head, built);
        SetupTools.SetFlag(digSite, "isOpen", IsNextTo(layout, sandbags[0], LevelLayout.Dug));

        DigThoughts thoughts = game.AddComponent<DigThoughts>();
        SetupTools.SetField(thoughts, "digSite", digSite);
        SetupTools.SetField(thoughts, "meterDug", GameAssets.MeterDug);
        // The verse after the first meter is Psalms 126:5, in Hebrew: "Those who sow in tears will reap with songs of joy."
        SetDigThoughts(thoughts, level.isLastLevel
            ? new[]
            {
                (MetersBeforeThePage, "A page, pressed into the earth by those before me:\n\"If you are reading this, keep digging from where I stopped.\""),
                (toDig.Count - MetersLeftAtTheRoot, "A root. The root of a tree.\nThere is a tree above me."),
            }
            : new[] { (MetersBeforeTheFirstThought, "The first meter.\n\"הזרעים בדמעה ברנה יקצרו\"") });
        built.Thinkers.Add(thoughts);
        return digSite;
    }

    private static void SetDigThoughts(DigThoughts thoughts, (int Meters, string Thought)[] entries)
    {
        var fields = new UnityEditor.SerializedObject(thoughts);
        UnityEditor.SerializedProperty list = fields.FindProperty("list");
        list.arraySize = entries.Length;
        for (int i = 0; i < entries.Length; i++)
        {
            list.GetArrayElementAtIndex(i).FindPropertyRelative("meters").intValue = entries[i].Meters;
            list.GetArrayElementAtIndex(i).FindPropertyRelative("thought").stringValue = entries[i].Thought;
        }
        fields.ApplyModifiedPropertiesWithoutUndo();
    }

    // ---------------------------------------------------------------- quiet places, rules, and the story

    /// <summary>The places where he can pray: his mattress, and the hiding places in most levels.</summary>
    private static void BuildQuietPlaces(LevelSettings level, Transform things, Prayer prayer)
    {
        foreach (Vector2Int tile in level.PrayerTiles())
        {
            GameObject place = SetupTools.Child(things, "Quiet Place");
            place.transform.position = level.layout.TileCenter(tile);
            Interactable pray = SetupTools.MakeUsable(place, "pray", level.prayerSeconds, false);
            SetupTools.SetNumber(pray, "reach", QuietPlaceReach);
            SetupTools.SetText(pray, "promptWhileLocked", PromptWhenNotQuiet);
            SetupTools.SetField(place.AddComponent<QuietPlace>(), "prayer", prayer);
        }
    }

    /// <summary>The hero's hunger, or null in a level without it.</summary>
    private static Hunger BuildHunger(LevelSettings level, GameObject game)
    {
        if (level.foodAtStart <= 0f)
        {
            return null;
        }
        Hunger hunger = game.AddComponent<Hunger>();
        SetupTools.SetNumber(hunger, "atStart", level.foodAtStart);
        SetupTools.SetNumber(hunger, "lostPerMinute", level.foodLostPerMinute);
        SetupTools.SetField(hunger, "heroAwake", GameAssets.HeroAwake);
        SetupTools.SetField(hunger, "levelWon", GameAssets.LevelWon);
        SetupTools.SetField(hunger, "dayLost", GameAssets.DayLost);
        return hunger;
    }

    /// <summary>The rules of the level: winning, the price of a catch, the hope that runs down, the last prayer, the lost day and the bombings.</summary>
    private static void BuildRules(LevelSettings level, GameObject game, Mattress mattress, LevelGame built)
    {
        built.Round = game.AddComponent<LevelRound>();
        SetupTools.SetField(built.Round, "hope", built.Hope);
        SetupTools.SetField(built.Round, "tasks", built.Tasks);
        SetupTools.SetField(built.Round, "mattress", mattress);
        SetupTools.SetField(built.Round, "playerCaught", GameAssets.PlayerCaught);
        SetupTools.SetField(built.Round, "levelWon", GameAssets.LevelWon);
        SetupTools.SetNumber(built.Round, "hopeLostWhenCaught", level.hopeLostWhenCaught);
        SetupTools.SetFlag(built.Round, "endsOnMattress", !level.isLastLevel && !level.endsAtTheLastTask);
        SetupTools.SetField(built.Round, "dayLost", GameAssets.DayLost);
        SetupTools.SetNumber(built.Round, "catchesThatLoseTheDay", level.catchesThatLoseTheDay);

        HopeDrain drain = game.AddComponent<HopeDrain>();
        SetupTools.SetField(drain, "hope", built.Hope);
        SetupTools.SetNumber(drain, "hopeLostPerMinute", level.hopeLostPerMinute);
        SetupTools.SetField(drain, "heroAwake", GameAssets.HeroAwake);
        SetupTools.SetField(drain, "levelWon", GameAssets.LevelWon);
        SetupTools.SetField(drain, "dayLost", GameAssets.DayLost);
        SetupTools.SetField(drain, "hunger", built.Hunger);

        LastPrayer lastPrayer = game.AddComponent<LastPrayer>();
        SetupTools.SetField(lastPrayer, "hope", built.Hope);
        SetupTools.SetField(lastPrayer, "dayLost", GameAssets.DayLost);
        SetupTools.SetField(lastPrayer, "verses", built.Verses);

        DayEnd dayEnd = game.AddComponent<DayEnd>();
        SetupTools.SetField(dayEnd, "dayLost", GameAssets.DayLost);
        built.Thinkers.Add(dayEnd);

        if (level.secondsBetweenBombings > 0f)
        {
            Bombing bombing = game.AddComponent<Bombing>();
            SetupTools.SetField(bombing, "heroAwake", GameAssets.HeroAwake);
            SetupTools.SetField(bombing, "powerOut", GameAssets.PowerOut);
            SetupTools.SetField(bombing, "powerBack", GameAssets.PowerBack);
            SetupTools.SetNumber(bombing, "secondsBetween", level.secondsBetweenBombings);
            SetupTools.SetNumber(bombing, "secondsOfDarkness", level.secondsWithoutPower);
        }
    }

    /// <summary>The breaking point of day 140. It starts when he takes the bulb in the guards' room.</summary>
    private static void BuildBreakingPoint(GameObject game, Mattress mattress, List<Pickup> pickups, LevelGame built)
    {
        Transform bulb = PlaceOf(pickups, ItemKind.Bulb);
        if (bulb == null)
        {
            Debug.LogError("The breaking point starts at the bulb of the broken lamp, and the map has no broken lamp ('M').");
            return;
        }
        BreakingPoint breaking = game.AddComponent<BreakingPoint>();
        SetupTools.SetField(breaking, "startsWhenUsed", bulb.GetComponent<Interactable>());
        SetupTools.SetField(breaking, "hope", built.Hope);
        SetupTools.SetField(breaking, "mattress", mattress);
        built.Thinkers.Add(breaking);
    }

    /// <summary>The cell check of the last night, on the guard the level names.</summary>
    private static void BuildCellCheck(LevelSettings level, GameObject guard, Mattress mattress)
    {
        CellCheck check = guard.AddComponent<CellCheck>();
        SetupTools.SetField(check, "mattress", mattress);
        SetupTools.SetNumber(check, "doorPoint", level.cellDoorStop - FirstStopNumber);
        SetupTools.SetField(check, "heroAwake", GameAssets.HeroAwake);
        SetupTools.SetField(check, "playerCaught", GameAssets.PlayerCaught);
        SetupTools.SetField(check, "cellCheckComing", GameAssets.CellCheckComing);
    }
}
